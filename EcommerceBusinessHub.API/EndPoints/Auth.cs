using Carter;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.Auth;
using EcommerceBusinessHub.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceBusinessHub.API.EndPoints
{
    public class Auth : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            var app = endpointRouteBuilder.MapGroup("api/auth").WithTags("auth");


            app.MapPost("login", async (LogInRequest model, IAuthService authService) =>
                {
                 
                    return await authService.LogIn(model);
                });

            app.MapPost("signup", async (SignUpRequest model, IAuthService authService) =>
            {
             
                return await authService.SignUp(model);
            });
        }
     
    }
}
