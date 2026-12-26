using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.RRModels.CartItems
{
    public class CartItemFullResponse
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Guid ProductDetailId { get; set; }
        public int SoldQuantity { get; set; }
        public int TotalQuantity { get; set; }

        public string Description { get; set; }
        public string Brand { get; set; }
        //public decimal Price { get; set; }
        public int SellPrice { get; set; }
        public int Discount { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public int Quantity { get; set; }

    }

}
