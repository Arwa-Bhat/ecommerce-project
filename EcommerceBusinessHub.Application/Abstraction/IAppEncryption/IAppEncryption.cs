using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IAppEncryption
{
    public interface IAppEncryption
    {
        public string GenerateSalt();
        public string HashedPassword(string password, string salt);
    }
}
