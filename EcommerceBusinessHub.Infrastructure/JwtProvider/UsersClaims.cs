using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Infrastructure.JwtProvider
{
    public struct UsersClaims
    {
        public const string UserId = nameof(UserId);
        public const string Email = nameof(Email);
        public const string PhoneNo=nameof(PhoneNo);
        public const string Gender=nameof(Gender);
        public const string UserRole=nameof(UserRole);
        public const string UserStatus=nameof(UserStatus);
    }
}
