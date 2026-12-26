using Carter;
using ECommerce.Application.RRModels.Product;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.Product;

using EcommerceBusinessHub.Application.RRModels.SubCategory;
using EcommerceBusinessHub.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceBusinessHub.API.EndPoints
{
    public class Products : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder appBuilder)
        {
            var app = appBuilder.MapGroup("api/products").WithTags("products");

        
            app.MapGet("cat/{subCatId:guid}", async (Guid subCatId ,IProductService productService) =>
            {
                return await productService.GetProductsByCategoryId(subCatId);
            });
       
            app.MapPost("", async ([FromForm]ProductRequest model, IProductService productService) =>
            {
                return await productService.AddProduct(model);
            }).DisableAntiforgery();

            app.MapPut("", async (UpdateProductRequest model, IProductService productService) =>
            {
                return await productService.UpdateProduct(model);
            });
            app.MapDelete("delete/{id:guid}", async (Guid id, IProductService productService) =>
            {
                return await productService.DeleteProduct(id);
            });
         
        }
    }
}
