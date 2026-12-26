using EcommerceBusinessHub.Application.RRModels.Cart;
using EcommerceBusinessHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IRepository
{
    public interface ICartRepository : IBaseRepository<Cart>
    {
        //Task<CartFullResponse> GetAllCartItemsAsync(Guid cartId);
        Task<IEnumerable<CartResponse>> GetCartWithItems(Guid userId);
    }
}
