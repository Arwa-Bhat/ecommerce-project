using System;
using System.Collections.Generic;
using System.Text;
using EcommerceBusinessHub.Domain;
using Microsoft.AspNetCore.Http;

namespace EcommerceBusinessHub.Application.RRModels.Product
{
    public class ProductRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Units Units { get; set; }
        public Guid SubCategoryId { get; set; }

        public decimal PurchasePrice { get; set; }
        public decimal SellPrice { get; set; }
        public int Discount { get; set; }
        public int Quantity { get; set; }
        public Size Size { get; set; }
        public IFormFile  File{ get; set; }
    }
}
