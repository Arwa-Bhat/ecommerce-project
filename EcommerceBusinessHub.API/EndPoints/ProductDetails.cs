using Carter;
using ECommerce.Application.RRModels.ProductDetails;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.Category;
using EcommerceBusinessHub.Application.RRModels.ProductDetails;
using EcommerceBusinessHub.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceBusinessHub.API.EndPoints
{
    public class ProductDetails : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder appBuilder)
        {
            var app = appBuilder.MapGroup("api/productdetails").WithTags("productdetails");

            app.MapGet("{pdid:guid}", async (Guid pdid, IProductDetailsService productDetailsService) =>
            {

                return await productDetailsService.GetProductDetailsByProductDetailsId(pdid);
            });


        }
    }
}
                     