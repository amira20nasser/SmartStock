using SmartStock.Domain.Entities.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Domain.spec
{
    public class RefreshTokenByHashSpecification : Specification<RefreshToken>
    {
        public RefreshTokenByHashSpecification(string hash)
        {
            Criteria = x => x.TokenHash == hash;
        }
    }
}
