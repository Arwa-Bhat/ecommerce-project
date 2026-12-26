using EcommerceBusinessHub.Application.RRModels.SubCategory;
using EcommerceBusinessHub.Application.Utils.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IService
{
    public interface ISubCategoryService
    {
        Task<Result<IEnumerable<SubCategoryResponse>>> GetSubCategory();
        Task<Result<IEnumerable<SubCategoryResponse>>> GetSubCategoryById(Guid id);
        Task<Result<SubCategoryResponse>> AddSubCategory(SubCategoryRequest model);
        Task<Result<SubCategoryResponse>> UpdateSubCategory(SubCategoryUpdateRequest model);
        Task<Result<SubCategoryResponse>> DeleteubCategory(Guid id);
    }
}
