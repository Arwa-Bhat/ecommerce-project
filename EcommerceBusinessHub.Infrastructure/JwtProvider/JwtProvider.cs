using EcommerceBusinessHub.Application.Abstraction.IJwtProvider;
using EcommerceBusinessHub.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EcommerceBusinessHub.Infrastructure.JwtProvider
{
    public class JwtProvider(IConfiguration configuration) : IJwtProvider
    {
        public string GenerateToken(Users user)
        {
            var descriptor = new SecurityTokenDescriptor()
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new List<Claim>{
                    new Claim(UsersClaims.UserId,user.Id.ToString()),
                    new Claim(UsersClaims.Email,user.Email),
                    new Claim(UsersClaims.PhoneNo,user.PhoneNo.ToString()),
                    new Claim(UsersClaims.Gender,user.Gender.ToString()),
                    new Claim(UsersClaims.UserRole,user.UserRole.ToString()),
                    new Claim(UsersClaims.UserStatus,user.UserStatus.ToString()),

                }),
                Expires = DateTime.UtcNow.AddHours(5),
                IssuedAt = DateTime.UtcNow,
                Issuer = configuration["Jwt:Issuer"],
                Audience = configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"])), SecurityAlgorithms.HmacSha256)
            };
            var tokenhandler = new JwtSecurityTokenHandler();
            var token = tokenhandler.CreateToken(descriptor);
            return tokenhandler.WriteToken(token);
        }
    }
}
