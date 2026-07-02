using SmartStock.Domain.Entities.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Domain.spec
{
    public class ActiveRefreshTokensForUserSpecification : Specification<RefreshToken>
    {
        public ActiveRefreshTokensForUserSpecification(string userId)
        {
            Criteria = x =>
                x.UserId == userId &&
                x.RevokedAtUtc == null &&
                x.ExpiresAtUtc > DateTime.UtcNow;
        }
    }
}
