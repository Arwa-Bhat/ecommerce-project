using EcommerceBusinessHub.Application.Abstraction.IAppEncryption;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Infrastructure.AppEncryption
{
    public class AppEncryption : IAppEncryption
    {
        public string GenerateSalt()
        {
            return BCrypt.Net.BCrypt.GenerateSalt();
        }

        public string HashedPassword(string password, string salt)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, salt);
        }
    }
}
