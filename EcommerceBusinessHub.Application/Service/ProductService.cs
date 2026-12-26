
using ECommerce.Application.RRModels.Product;
using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.Abstraction.IStorageService;
using EcommerceBusinessHub.Application.RRModels.Product;
using EcommerceBusinessHub.Application.Utils.Result;
using EcommerceBusinessHub.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace EcommerceBusinessHub.Application.Service
{
    public class ProductService(IProductRepository productRepository, IProductDetailsRepository productDetailsRepository,
                              IStorageService storageService) : IProductService
    {
        public async Task<Result<ProductResponseWithDetails>> AddProduct(ProductRequest model)
        {
            var product = new Product()
            {
                Title = model.Title,
                Brand = model.Brand,
                Description = model.Description,
                Units = model.Units,
                SubCategoryId = model.SubCategoryId
            };

            var productDetails = new ProductDetails
            {
                PurchasePrice = model.PurchasePrice,
                Description = model.Description,
                Quantity=model.Quantity,
                Size=model.Size,
                Discount = model.Discount,
                ProductId = product.Id,
            };
          
            // productDetails.Product = product;
            await productRepository.AddAsync(product);


            (string filePath, string fileName) = await storageService.SaveFileAsync(model.File);
            productDetails.FilePath = filePath;
            productDetails.FileName = fileName;

            var returnValue = await productDetailsRepository.AddAsync(productDetails);

            if (returnValue > 0)
            {

                var productResponse = new ProductResponseWithDetails()
                {
                    Id = product.Id,
                    Title = product.Title,
                    Description = product.Description,
                    Brand = product.Brand,
                    Units = product.Units,
                    SubCategoryId = product.SubCategoryId,
                    Discount = productDetails.Discount,
                    PurchasePrice = productDetails.PurchasePrice,
                    ProductDetailId = productDetails.Id,
                    FilePath = filePath,
                    FileName = fileName
                };
                return Result<ProductResponseWithDetails>.Success(productResponse);
            }
         

            return Result<ProductResponseWithDetails>.Failure("Something went Wrong", StatusCodes.Status500InternalServerError);
        }

        public async Task<Result<IEnumerable<ProductResponseWithDetails>>> GetProductsByCategoryId(Guid catId)
        {

            var products = await productRepository.GetProductsByCategoryId(catId);

            if (products is null)
            {
                return Result<IEnumerable<ProductResponseWithDetails>>.Failure("No Products found", StatusCodes.Status404NotFound);
            }
            return Result<IEnumerable<ProductResponseWithDetails>>.Success(products);




        }

        public async Task<Result<ProductResponse>> GetProductById(Guid id)
        {
            var product = await productRepository.GetByIdAsync(id);
            if (product is null)
            {
                return Result<ProductResponse>.Failure("No Corresponding Product found", StatusCodes.Status404NotFound);
            }
            var productResponse = new ProductResponse()
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Brand = product.Brand,
                Units = product.Units,
                SubCategoryId = product.SubCategoryId
            };
            return Result<ProductResponse>.Success(productResponse);
        }

        public async Task<Result<ProductResponse>> UpdateProduct(UpdateProductRequest model)
        {
            var product = await productRepository.GetByIdAsync(model.Id);
            if (product is null)
            {
                return Result<ProductResponse>.Failure("No Corresponding Product found", StatusCodes.Status404NotFound);
            }
            if (model.Brand != null || model.Brand != "")
            {
                product.Brand = model.Brand;
            }
            if (model.Title != null || model.Title != "")
            {
                product.Title = model.Title;
            }
            if (model.Description != null || model.Description != "")
            {
                product.Description = model.Description;
            }
            product.Units = model.Units;


            var returnValue = await productRepository.UpdateAsync(product);
           
            if (returnValue > 0)
            {
                var productResponse = new ProductResponse()
                {
                    Id = product.Id,
                    Title = product.Title!,
                    Description = product.Description!,
                    Brand = product.Brand!,
                    Units = product.Units,
                    SubCategoryId = product.SubCategoryId
                };
                return Result<ProductResponse>.Success(productResponse);
            }

            return Result<ProductResponse>.Failure("Something went Wrong", StatusCodes.Status500InternalServerError);

        }

        public Task<Result<string>> DeleteProduct(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<IEnumerable<ProductResponseWithJsonResult>>> GetProductsByCatId(Guid catId)
        {
            var products = await productRepository.GetProductsByCatId(catId);

            if (products is null)
            {
                return Result<IEnumerable<ProductResponseWithJsonResult>>.Failure("No Products found", StatusCodes.Status404NotFound);
            }
            return Result<IEnumerable<ProductResponseWithJsonResult>>.Success(products);
        }
    }
  
}

