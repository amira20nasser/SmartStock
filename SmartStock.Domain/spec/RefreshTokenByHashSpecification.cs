using SmartStock.Domain.Entities.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Domain.spec
{
    public class RefreshTokenByHashAndUserIdSpecification : Specification<RefreshToken>
    {
        public RefreshTokenByHashAndUserIdSpecification(string userId , string hash)
        {
            Criteria = x => x.TokenHash == hash && x.UserId == userId;
        }
    }

    public class RefreshTokenByHashSpecification : Specification<RefreshToken>
    {
        public RefreshTokenByHashSpecification(string hash)
        {
            Criteria = x => x.TokenHash == hash;
        }
    }
}
