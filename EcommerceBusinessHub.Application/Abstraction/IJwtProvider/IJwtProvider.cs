using EcommerceBusinessHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IJwtProvider
{
    public interface IJwtProvider
    {
        public string GenerateToken(Users user);
    }
}
