using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Domain.Entities;
using EcommerceBusinessHub.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Persistence.Repository
{
    public class CartItemsRepository(EcommerceBusinessHubContext context) : BaseRepository<CartItem>(context), ICartItemsRepository
    {
        public async  Task<List<CartItem>> GetCartItems(Guid cartId)
        {
            return await context.CartItems
               .Where(x => x.CartId == cartId)
               .ToListAsync();
        
        }
    }
}
