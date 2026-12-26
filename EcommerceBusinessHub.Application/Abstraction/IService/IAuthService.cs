using EcommerceBusinessHub.Application.RRModels.Auth;
using EcommerceBusinessHub.Application.Utils.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IService
{
    public interface IAuthService
    {
        Task<Result<string>> SignUp(SignUpRequest model);
        Task<Result<string>> LogIn(LogInRequest model);
    }
}
