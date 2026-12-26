using EcommerceBusinessHub.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.RRModels.ProductDetails
{
    public class UpdateProductDetailsRequest
    {
        public Guid Id { get; set; }
        public decimal PurschsePrice { get; set; }
        public decimal SellPrice { get; set; }
        public int Discount { get; set; }
        public int Quantity { get; set; }
        public Size Size { get; set; }
   
        public Guid ProductId { get; set; }
    }

}
