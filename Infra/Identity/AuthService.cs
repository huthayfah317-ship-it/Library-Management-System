using System; 
using Infra.Data; 
using App.DTOs.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using App.Exceptions;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using App.Interfaces.Others; 
using System.ComponentModel.DataAnnotations; 
 
namespace Infra.Identity; 
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly AppDbContext _context;
    private readonly JwtSettings _jwt;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        AppDbContext context,
        IOptions<JwtSettings> jwt)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
        _jwt = jwt.Value;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);

        if (existingUser != null)
            throw new ConflictException("Email already exists.");

        var user = new ApplicationUser
        {
            FullName = dto.FullName,
            UserName = dto.Email,
            Email = dto.Email
        };

        var result = await _userManager.CreateAsync(
            user, dto.Password);

        if (!result.Succeeded)
        {
            throw new ValidationException(
                string.Join("; ", result.Errors.Select(x => x.Description)));
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user, "Reader");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            throw new InvalidOperationException(
                "Could not assign the default role.");
        }

        return await CreateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        if (user == null)
            throw new UnauthorizedAccessException("Invalid email or password.");

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            dto.Password,
            lockoutOnFailure: true);

        if (!result.Succeeded)
            throw new UnauthorizedAccessException("Invalid email or password.");

        return await CreateAuthResponseAsync(user);
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(
        ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var accessToken = GenerateAccessToken(user, roles);

        var refreshToken = GenerateRefreshToken();

        var tokenEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(refreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(
                _jwt.RefreshTokenExpirationDays)
        };

        await _context.RefreshTokens.AddAsync(tokenEntity);

        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(
                _jwt.AccessTokenExpirationMinutes),
            Email = user.Email!,
            FullName = user.FullName,
            Roles = roles
        };
    }

    private string GenerateAccessToken(
        ApplicationUser user,
        IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.Name, user.FullName)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwt.SecretKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                _jwt.AccessTokenExpirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(bytes);
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToBase64String(bytes);
    }

    // RefreshAsync and LogoutAsync will be added below.
    
    public async Task<AuthResponseDto> RefreshAsync(
    RefreshTokenDto dto)
{
    var hash = HashToken(dto.RefreshToken);

    var oldToken = await _context.RefreshTokens
        .Include(x => x.User)
        .FirstOrDefaultAsync(x => x.TokenHash == hash);

    if (oldToken == null || !oldToken.IsActive)
        throw new UnauthorizedAccessException(
            "Invalid or expired refresh token.");

    await using var transaction =
        await _context.Database.BeginTransactionAsync();

    oldToken.RevokedAt = DateTime.UtcNow;

    var response = await CreateAuthResponseAsync(oldToken.User);

    var newTokenHash = HashToken(response.RefreshToken);

    var newToken = await _context.RefreshTokens
        .FirstAsync(x => x.TokenHash == newTokenHash);

    oldToken.ReplacedByTokenId = newToken.Id;

    await _context.SaveChangesAsync();

    await transaction.CommitAsync();

    return response;
}

public async Task LogoutAsync(RefreshTokenDto dto)
{
    var hash = HashToken(dto.RefreshToken);

    var token = await _context.RefreshTokens
        .FirstOrDefaultAsync(x => x.TokenHash == hash);

    if (token == null || !token.IsActive)
        return;

    token.RevokedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();
}
}