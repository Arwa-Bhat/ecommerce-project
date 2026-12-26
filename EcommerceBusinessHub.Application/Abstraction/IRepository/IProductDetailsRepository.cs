using EcommerceBusinessHub.Application.RRModels.ProductDetails;
using EcommerceBusinessHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IRepository
{
    public interface IProductDetailsRepository : IBaseRepository<ProductDetails>
    {
        Task<ProductDetailsWithFilesResponse> GetProductFullDetailsById(Guid id);

    }
}
