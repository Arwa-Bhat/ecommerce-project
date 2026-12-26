using Carter;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.Cart;
using EcommerceBusinessHub.Application.Service;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceBusinessHub.API.EndPoints
{
    public class Cart : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder appBuilder)
        {
            var app = appBuilder.MapGroup("api/cart").WithTags("cart");

            app.MapGet("", async (ICartService cartService) =>
            {

                return await cartService.GetCartWithItems();
            });

            app.MapPost("", async (CartRequest model, ICartService cartService) =>
            {

                return await cartService.AddToCart(model);
            });

        }
    }
}
