
using EcommerceBusinessHub.Application.RRModels.Product;
using EcommerceBusinessHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IRepository
{
    public interface IProductRepository:IBaseRepository<Product>
    {
        //Task<IEnumerable<ProductJsonResponse>> GetProductsJsonByCatId(Guid categoryId);
        //Task<IEnumerable<ProductResponse>> GetProductsBySubCatId(Guid subCatId);
        ////Task<IEnumerable<ProductResponseWithJsonResult>> GetProductsByCatId(Guid id);
        //Task<IEnumerable<ProductResponse>> GetProductsByCategoryId(Guid categoryId);
        //Task<int> InsertProductWithDetails(ProductWithDetails model);
        Task<IEnumerable<ProductResponseWithDetails>> GetProductsByCategoryId(Guid id);
        Task<IEnumerable<ProductResponseWithJsonResult>> GetProductsByCatId(Guid id);
    }
}
