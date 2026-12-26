using Carter;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.User;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.PortableExecutable;

namespace EcommerceBusinessHub.API.EndPoints
{
    public class Users : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder appBuilder)
        {
            var app = appBuilder.MapGroup("api/users").WithTags("users");

            app.MapGet("", async (IUserService userService) =>
            {

                return await userService.GetAllUsers();
            });
            app.MapGet("{id:guid}", async (Guid id,IUserService userService) =>
            {

                return await userService.GetUserById(id);
            });
            app.MapGet("email/{email}", async (string email,IUserService userService) =>
            {

                return await userService.GetUsersByEmail(email);
            });
            app.MapGet("role/{role}", async (string role,IUserService userService) =>
            {

                return await userService.GetUsersByRole(role);
            });

            app.MapPost("", async (UserRequest model, IUserService userService) =>
            {
                return await userService.AddUser(model);
            });

            app.MapDelete("delete/{id:guid}", async (Guid id, IUserService userService) =>
            {
                return await userService.DeleteUser(id);
            });

            app.MapPut("", async (UserUpdateRequest model, IUserService userService) =>
            {
                return await userService.UpdateUser(model);
            });
        }
    }
}
