using SmartStock.Domain.Entities.Auth;

namespace SmartStock.Domain.Entities.Auth
{
    public class RefreshToken : BaseEntity<Guid>
    {
        public string UserId { get; set; } = default!;

        public string TokenHash { get; set; } = default!;

        public DateTime ExpiresAtUtc { get; set; }

        public DateTime? RevokedAtUtc { get; set; }

        public bool IsRevoked => RevokedAtUtc != null;

        public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;

        public ApplicationUser User { get; set; } = default!;
    }
}
