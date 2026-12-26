using EcommerceBusinessHub.Application.Abstraction.IAppEncryption;
using EcommerceBusinessHub.Application.Abstraction.IJwtProvider;
using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.Auth;
using EcommerceBusinessHub.Application.Utils.Result;
using EcommerceBusinessHub.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace EcommerceBusinessHub.Application.Service
{
    public class AuthService(IAppEncryption appEncryption,IAuthRepository authRepository,IJwtProvider jwtProvider) : IAuthService
    {
        public async Task<Result<string>> LogIn(LogInRequest model)
        {
            var user = await authRepository.FirstOrDefaultAsync(x => x.Email == model.Email);
            if (user is null)
            {
                return Result<string>.Failure("User not found", StatusCodes.Status400BadRequest);
            }
            var hashpassword = appEncryption.HashedPassword(model.Password, user.Salt);
            if (!hashpassword.Equals(user.Password))
            {
                return Result<string>.Failure("Invalid Credentials", StatusCodes.Status400BadRequest);
            }
            var token= jwtProvider.GenerateToken(user);
            return Result<string>.Success(token);
        }

        public async Task<Result<string>> SignUp(SignUpRequest model)
        {
            var salt = appEncryption.GenerateSalt();
            var hashpassword = appEncryption.HashedPassword(model.Password, salt);
            Users user = new Users()
            {
                Id = Guid.CreateVersion7(),
                CreatedOn = DateTimeOffset.Now,
                Email = model.Email,
                Password = hashpassword,
                ConfirmationCode = model.ConfirmationCode,
                Salt = salt,
                Gender = model.Gender,
                PhoneNo = model.PhoneNo,
                UserRole = model.UserRole,
                UserStatus = model.UserStatus

            };
            await authRepository.AddAsync(user);
            return Result<string>.Success("User added successfully");
        }
    }
}
