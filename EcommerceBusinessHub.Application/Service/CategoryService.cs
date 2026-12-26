using AutoMapper;
using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.Abstraction.IStorageService;
using EcommerceBusinessHub.Application.RRModels.Category;
using EcommerceBusinessHub.Application.Utils.Result;
using EcommerceBusinessHub.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Service
{
    public class CategoryService(ICategoryRepository categoryRepository, IStorageService storageService,IMapper mapper) : ICategoryService
    {
        public async Task<Result<CategoryResponse>> AddCategory(CategoryRequest model)
        {
            (string filepath, string filename) = await storageService.SaveFileAsync(model.File);
            Category category = new Category
            {
                Id = Guid.CreateVersion7(),
                CreatedOn = DateTimeOffset.Now,
                Name = model.Name,
                Description = model.Description,
                FilePath = filepath,
                FileName = filename

            };
            var res = await categoryRepository.AddAsync(category);
         
            CategoryResponse categoryResponse = new CategoryResponse
            {
                Id = category.Id,
                CreatedOn = category.CreatedOn,
                Name = category.Name,
                Description = category.Description,
                FilePath = category.FilePath
            };

            return Result<CategoryResponse>.Success(categoryResponse,"Category Added Succeesfully",StatusCodes.Status200OK);
        }

        public async Task<Result<CategoryResponse>> DeleteCategory(Guid id)
        {
            var cat = await categoryRepository.GetByIdAsync(id);
            if(cat is null)
            {
                return Result<CategoryResponse>.Failure("Category not founded", StatusCodes.Status400BadRequest);
            }
            var categorydel = await categoryRepository.DeleteAsync(cat);
            CategoryResponse categoryResponse = new CategoryResponse
            {
                Id = cat.Id,
                Name = cat.Name,
                Description = cat.Description,
                CreatedOn = cat.CreatedOn,
                FilePath = cat.FilePath,
                isActive = cat.IsActive
            };
            return Result<CategoryResponse>.Success(categoryResponse,"Category deleted successfully",StatusCodes.Status200OK);
        }

        public async Task<Result<IEnumerable<CategoryResponse>>> GetActiveCategories(bool isActive)
        {
            var activeCat = await categoryRepository.FindByAsync(x => x.IsActive == isActive);
            if (activeCat is null)
            {
                return Result<IEnumerable<CategoryResponse>>.Failure("ActiveCategories with this name not founded", StatusCodes.Status400BadRequest);
            }
            var category = activeCat.Select(x => new CategoryResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                CreatedOn = x.CreatedOn,
                FilePath = x.FilePath,
                isActive = isActive
            }).ToList();
            return Result<IEnumerable<CategoryResponse>>.Success(category);
        }

        public async Task<Result<IEnumerable<CategoryResponse>>> GetAllCategories()
        {
            var category = await categoryRepository.GetAll();
            if (category is null)
            {
                return Result<IEnumerable<CategoryResponse>>.Failure("Category not founded", StatusCodes.Status400BadRequest);
            }
            var catlist = category.Select(x => new CategoryResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                FilePath = x.FilePath,
                isActive = x.IsActive
            }).ToList();
            return Result<IEnumerable<CategoryResponse>>.Success(catlist);
        }

        public async Task<Result<IEnumerable<CategoryResponse>>> GetCategoriesByName(string catName)
        {
            var cat = await categoryRepository.FindByAsync(x => x.Name == catName);
            if (cat is null)
            {
                return Result<IEnumerable<CategoryResponse>>.Failure("Category with this name not founded", StatusCodes.Status400BadRequest);
            }
            var category = cat.Select(x => new CategoryResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                CreatedOn = x.CreatedOn,
                FilePath = x.FilePath,
                isActive = x.IsActive
            }).ToList();
            return Result<IEnumerable<CategoryResponse>>.Success(category); ;
        }

        public async Task<Result<CategoryResponse>> GetCategoryById(Guid id)
        {
            var category = await categoryRepository.GetByIdAsync(id);
            if (category is null)
            {
                return Result<CategoryResponse>.Failure("Category with this id not founded", StatusCodes.Status400BadRequest);
            }
            CategoryResponse categoryResponse = new CategoryResponse
            {
                Id = category.Id,
                Description = category.Description,
                Name = category.Name,
                CreatedOn = category.CreatedOn,
                FilePath = category.FilePath,
                isActive = category.IsActive
            };
            return Result<CategoryResponse>.Success(categoryResponse); ;
        }


        public async Task<Result<CategoryResponse>> UpdateCategory(CategoryUpdateRequest model)
        {
            var category = await categoryRepository.GetByIdAsync(model.Id);
            if (category is null)
            {
                return Result<CategoryResponse>.Failure("Category not founded", StatusCodes.Status400BadRequest);
            }

            string filePath = category.FilePath;
            string fileName = category.FileName;
            (filePath, fileName) = await storageService.UpdateFileAsync(model.File, fileName);
            category.Name = model.Name;
            category.Description = model.Description;
            category.FilePath = filePath;
            category.FileName = fileName;

            var res = await categoryRepository.UpdateAsync(category);
            CategoryResponse categoryResponse = new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                CreatedOn = category.CreatedOn,
                FilePath = category.FilePath,
                isActive = category.IsActive
            };
            return Result<CategoryResponse>.Success(categoryResponse) ;




        }
    }
}
