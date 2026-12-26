
using ECommerce.Application.RRModels.ProductDetails;
using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.Abstraction.IStorageService;
using EcommerceBusinessHub.Application.RRModels.Files;
using EcommerceBusinessHub.Application.RRModels.ProductDetails;
using EcommerceBusinessHub.Application.Utils.Result;
using EcommerceBusinessHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Service
{
    public class ProductDetailsService(IProductDetailsRepository productDetailsRepository,
                                        IStorageService storageService, IAppFileRepository appFileRepository) : IProductDetailsService
    {
        public async Task<Result<ProductDetailsResponse>> GetProductDetailsByProductDetailsId(Guid id)
        {
            var productDetails = await productDetailsRepository.GetByIdAsync(id);
            if (productDetails == null)
            {
                return Result<ProductDetailsResponse>.Failure("Product details not found");
            }

            var response = new ProductDetailsResponse
            {
                Id = productDetails.Id,
                PurschsePrice = productDetails.PurchasePrice,
                SellPrice = productDetails.SellPrice,
                Quantity = productDetails.Quantity,
                Size = productDetails.Size,
                Discount = productDetails.Discount,
                FilePath = productDetails.FilePath,
                FileName = productDetails.FileName,
                ProductId = productDetails.ProductId,
                CreatedOn = productDetails.CreatedOn
            };

            return Result<ProductDetailsResponse>.Success(response);
        }
        public Task<Result<ProductDetailsResponse>> AddProductDetails(ProductRequestRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<Result<ProductDetailsResponse>> DeleteProductDetailsByProductDetailsId(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<Result<IEnumerable<ProductDetailsResponse>>> DeleteProductDetailsByProductId(Guid id)
        {
            throw new NotImplementedException();
        }


        public Task<Result<IEnumerable<ProductDetailsResponse>>> GetProductDetailsByProductId(Guid id)
        {
            throw new NotImplementedException();
        }


        public async Task<Result<ProductDetailsWithFilesResponse>> GetProductFullDetailsById(Guid id)
        {
            var productDetails = await productDetailsRepository.GetProductFullDetailsById(id);
            if (productDetails is null)
            {
                return Result<ProductDetailsWithFilesResponse>.Failure("Product details not found");
            }
            return Result<ProductDetailsWithFilesResponse>.Success(productDetails);

        }

        public Task<Result<ProductDetailsResponse>> UpdateProductDetails(UpdateProductDetailsRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<Result<IEnumerable<FileResponse>>> UploadProductDetailsImages(UpdateProductImageRequest model)
        {
            throw new NotImplementedException();
        }

    
    }
    }
   

