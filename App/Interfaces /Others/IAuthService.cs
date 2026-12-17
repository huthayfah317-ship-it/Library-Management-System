using System; 
using App.DTOs.Auth;
namespace App.Interfaces.Others; 

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

    Task<AuthResponseDto> LoginAsync(LoginDto dto);

    Task<AuthResponseDto> RefreshAsync(
        RefreshTokenDto dto);

    Task LogoutAsync(RefreshTokenDto dto);
}