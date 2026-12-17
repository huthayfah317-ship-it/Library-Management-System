using System; 
namespace App.DTOs.Auth;
public class RefreshTokenDto
{
    public string RefreshToken { get; set; } = string.Empty;
}