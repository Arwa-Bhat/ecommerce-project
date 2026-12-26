using EcommerceBusinessHub.Application.RRModels.Category;
using EcommerceBusinessHub.Application.Utils.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IService
{
    public interface ICategoryService
    {
        Task<Result<IEnumerable<CategoryResponse>>> GetAllCategories();
        Task<Result<CategoryResponse>> GetCategoryById(Guid id);
       Task<Result<IEnumerable<CategoryResponse>>> GetActiveCategories(bool isActive);
        Task<Result<IEnumerable<CategoryResponse>>> GetCategoriesByName(string catName);

         Task<Result<CategoryResponse>> AddCategory(CategoryRequest model);
         Task<Result<CategoryResponse>> UpdateCategory(CategoryUpdateRequest model);
        Task<Result<CategoryResponse>> DeleteCategory(Guid id);
    }
}
