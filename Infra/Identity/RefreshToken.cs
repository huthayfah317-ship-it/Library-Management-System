using System ;
namespace Infra.Identity;

public class RefreshToken
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime? RevokedAt { get; set; }

    public int? ReplacedByTokenId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public bool IsActive =>
        RevokedAt == null &&
        DateTime.UtcNow < ExpiresAt;
}