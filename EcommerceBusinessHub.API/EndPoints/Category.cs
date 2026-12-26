using Carter;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.Category;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceBusinessHub.API.EndPoints
{
    public class Category : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder appBuilder)
        {
            var app = appBuilder.MapGroup("api/category").WithTags("category");

            app.MapGet("", async (ICategoryService categoryService) =>
            {

                return await categoryService.GetAllCategories();
            });

            app.MapGet("active/{isActive}", async (bool isActive, ICategoryService categoryService) =>
            {

                return await categoryService.GetActiveCategories(isActive);
            });
            app.MapGet("catName/{catName}", async (string catName, ICategoryService categoryService) =>
            {

                return await categoryService.GetCategoriesByName(catName);
            });


            app.MapPost("", async ([FromForm]CategoryRequest model, ICategoryService categoryService) =>
            {
                return await categoryService.AddCategory(model);
            }).DisableAntiforgery();

            app.MapPut("", async (CategoryUpdateRequest model, ICategoryService categoryService) =>
            {
                return await categoryService.UpdateCategory(model);
            });
            app.MapDelete("delete/{id:guid}", async (Guid id, ICategoryService categoryService) =>
            {
                return await categoryService.DeleteCategory(id);
            });
        }
    }
}
