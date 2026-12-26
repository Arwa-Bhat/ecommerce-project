using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.RRModels.CartItems
{
    public class CartItemResponse
    {
        public Guid CartId { get; set; }

        public int Quantity { get; set; }
    }
}
