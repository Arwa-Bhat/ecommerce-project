using EcommerceBusinessHub.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.RRModels.ProductDetails
{
    public class ProductRequestRequest
    {
        public decimal PurchasePrice { get; set; }
        public decimal SellPrice { get; set; }
        public int Discount { get; set; }
        public int Quantity { get; set; }
        public Size Size { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public Guid ProductId { get; set; }
    }
}
