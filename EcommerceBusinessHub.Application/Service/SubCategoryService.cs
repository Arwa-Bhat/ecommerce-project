using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.SubCategory;
using EcommerceBusinessHub.Application.Utils.Result;
using EcommerceBusinessHub.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Service
{
    public class SubCategoryService(ISubCategoryRepository subCategoryRepository) : ISubCategoryService
    {
        public async Task<Result<SubCategoryResponse>> AddSubCategory(SubCategoryRequest model)
        {
            Subcategory subcategory = new Subcategory
            {
                SubcategoryName = model.SubcategoryName,
                Description = model.Description,
                CategoryId = model.CategoryId,
            };
            await subCategoryRepository.AddAsync(subcategory);
            SubCategoryResponse subCategoryResponse = new SubCategoryResponse
            {
                SubcategoryName=subcategory.SubcategoryName,
                Description=subcategory.Description,
                CategoryId=subcategory.CategoryId,
            };
            return Result<SubCategoryResponse>.Success(subCategoryResponse,"Subcategory Added Successfully ");
        }

        public async Task<Result<SubCategoryResponse>> DeleteubCategory(Guid id)
        {
            var subCat=await subCategoryRepository.GetByIdAsync(id);
            if(subCat is null)
            {
                Result<SubCategoryResponse>.Failure( "Subcategory Not Found",StatusCodes.Status400BadRequest);
            }
           
            await subCategoryRepository.DeleteAsync(subCat);

            SubCategoryResponse subCategoryResponse = new SubCategoryResponse
            {
                SubcategoryName = subCat.SubcategoryName,
                Description = subCat.Description,
                CategoryId = subCat.CategoryId,
            };
            return Result<SubCategoryResponse>.Success(subCategoryResponse, "Subcategory Deleted Successfully ");
        }

        public async Task<Result<IEnumerable<SubCategoryResponse>>> GetSubCategory()
        {
            var subCat = await subCategoryRepository.GetAll();
            if (subCat is null)
            {
                Result<SubCategoryResponse>.Failure("Subcategory Not Found", StatusCodes.Status400BadRequest);
            }
            var category = subCat.Select(x => new SubCategoryResponse
            {
                Id= x.Id,
                CreatedOn= x.CreatedOn,
                SubcategoryName = x.SubcategoryName,
                Description = x.Description,
                CategoryId=x.CategoryId,
            }).ToList();
            return Result < IEnumerable<SubCategoryResponse>>.Success(category); ;
        }

        public async Task<Result<IEnumerable<SubCategoryResponse>>> GetSubCategoryById(Guid id)
        {
            var subCat=await subCategoryRepository.FindByAsync(x=>x.CategoryId==id);
            if (subCat is null)
            {
                Result<SubCategoryResponse>.Failure("Subcategory with such id Not Found", StatusCodes.Status400BadRequest);
            }
            var subCategoryResponse = subCat.Select(x => new SubCategoryResponse
            {
                Id = x.Id,
                CreatedOn = x.CreatedOn,
                SubcategoryName = x.SubcategoryName,
                Description = x.Description,
                CategoryId = x.CategoryId,
            }).ToList();
        
            return Result<IEnumerable<SubCategoryResponse>>.Success(subCategoryResponse); 
        }

        public async Task<Result<SubCategoryResponse>> UpdateSubCategory(SubCategoryUpdateRequest model)
        {
            var subCat=await subCategoryRepository.GetByIdAsync(model.Id);
            if (subCat is null)
            {
                Result<SubCategoryResponse>.Failure("Subcategory with such id Not Found", StatusCodes.Status400BadRequest);
            }
            subCat.SubcategoryName = model.SubcategoryName;
            subCat.Description = model.Description;
            subCat.CategoryId= model.CategoryId;
            await subCategoryRepository.UpdateAsync(subCat);
            SubCategoryResponse subCategoryResponse = new SubCategoryResponse
            {
             SubcategoryName=subCat.SubcategoryName,
             Description=subCat.Description,
             CategoryId=subCat.CategoryId,
            };
            return Result < SubCategoryResponse >.Success(subCategoryResponse);
        }
    }
}
