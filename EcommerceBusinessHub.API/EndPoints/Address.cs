using Carter;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.Address;
using EcommerceBusinessHub.Application.RRModels.User;
using EcommerceBusinessHub.Persistence.Repository;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceBusinessHub.API.EndPoints
{
    public class Address : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder appBuilder)
        {
            var app = appBuilder.MapGroup("api/address").WithTags("address");

            app.MapGet("{id:guid}", async (Guid id,IAddressService addressService) =>
            {

                return await addressService.GetAddressById(id);
            });

            app.MapGet("", async ( IAddressService addressService) =>
            {

                return await addressService.GetAddressByUserId();
            });

            app.MapPost("", async (AddressRequest model, IAddressService addressService) =>
            {
                return await addressService.AddAddress(model);
            });

            app.MapDelete("delete/{id:guid}", async (Guid id, IAddressService addressService) =>
            {
                return await addressService.DeleteById(id);
            });

            app.MapPut("", async (AddressUpdateRequest model, IAddressService addressService) =>
            {
                return await addressService.UpdateAddress(model);
            });
        }
    }
}
