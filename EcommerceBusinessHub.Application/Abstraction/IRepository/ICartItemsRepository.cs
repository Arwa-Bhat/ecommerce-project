using EcommerceBusinessHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IRepository
{
    public interface ICartItemsRepository:IBaseRepository<CartItem>
    {
        Task<List<CartItem>> GetCartItems(Guid cartId);
    }
}
