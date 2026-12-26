using ECommerce.Application.RRModels.Product;
using EcommerceBusinessHub.Application.RRModels.Product;
using EcommerceBusinessHub.Application.Utils.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IService
{
    public interface IProductService
    {
        Task<Result<ProductResponseWithDetails>> AddProduct(ProductRequest model);
        Task<Result<IEnumerable<ProductResponseWithDetails>>> GetProductsByCategoryId(Guid catId); 
        Task<Result<IEnumerable<ProductResponseWithJsonResult>>> GetProductsByCatId(Guid catId); 
        Task<Result<ProductResponse>> GetProductById(Guid id);
        Task<Result<ProductResponse>> UpdateProduct(UpdateProductRequest model);
        Task<Result<string>> DeleteProduct(Guid id);
    }
}
