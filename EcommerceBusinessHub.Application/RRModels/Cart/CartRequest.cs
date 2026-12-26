using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.RRModels.Cart
{
    public class CartRequest
    {
        public Guid ProductDetailId { get; set; }

        public int Quantity { get; set; }
    }


}
