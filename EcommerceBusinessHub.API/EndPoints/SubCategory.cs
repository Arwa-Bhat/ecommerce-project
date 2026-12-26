using Carter;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.Category;
using EcommerceBusinessHub.Application.RRModels.SubCategory;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceBusinessHub.API.EndPoints
{
    public class SubCategory:ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder appBuilder)
        {
            var app = appBuilder.MapGroup("api/subcategory").WithTags("subcategory");

            app.MapGet("", async (ISubCategoryService subCategoryService) =>
            {

                return await subCategoryService.GetSubCategory();
            });
            app.MapGet("cat/{id:guid}", async (Guid id,ISubCategoryService subCategoryService) =>
            {

                return await subCategoryService.GetSubCategoryById(id);
            });

            app.MapPost("", async ([FromForm]SubCategoryRequest model, ISubCategoryService subCategoryService) =>
            {
                return await subCategoryService.AddSubCategory(model);
            }).DisableAntiforgery();

            app.MapPut("", async (SubCategoryUpdateRequest model, ISubCategoryService subCategoryService) =>
            {
                return await subCategoryService.UpdateSubCategory(model);
            });
            app.MapDelete("delete/{id:guid}", async (Guid id, ISubCategoryService subCategoryService) =>
            {
                return await subCategoryService.DeleteubCategory(id);
            });
        }
    }
}
