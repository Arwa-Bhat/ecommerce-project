using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.RRModels.CartItems
{
    public class UpdateCartItemRequest
    {
        public Guid CartItemId { get; set; }
        public int Quantity { get; set; }
    }
}
