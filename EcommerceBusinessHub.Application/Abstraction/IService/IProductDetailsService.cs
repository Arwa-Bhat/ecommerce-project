
using ECommerce.Application.RRModels.ProductDetails;
using EcommerceBusinessHub.Application.RRModels.Files;
using EcommerceBusinessHub.Application.RRModels.ProductDetails;
using EcommerceBusinessHub.Application.Utils.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IService
{
    public interface IProductDetailsService
    {
        Task<Result<ProductDetailsResponse>> AddProductDetails(ProductRequestRequest model);
        Task<Result<ProductDetailsResponse>> UpdateProductDetails(UpdateProductDetailsRequest model);
        Task<Result<IEnumerable<FileResponse>>> UploadProductDetailsImages(UpdateProductImageRequest model);
        Task<Result<ProductDetailsResponse>> DeleteProductDetailsByProductDetailsId(Guid id);
        Task<Result<IEnumerable<ProductDetailsResponse>>> DeleteProductDetailsByProductId(Guid id);
        Task<Result<ProductDetailsResponse>> GetProductDetailsByProductDetailsId(Guid id);
        Task<Result<ProductDetailsWithFilesResponse>> GetProductFullDetailsById(Guid id);
        Task<Result<IEnumerable<ProductDetailsResponse>>> GetProductDetailsByProductId(Guid id);
      

    }
}
