using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Text;

namespace EcommerceBusinessHub.Domain.Entities
{
    public class ProductDetails:BaseEntity
    {
        public decimal PurchasePrice { get; set; }

        public decimal SellPrice { get; set; }

        public int Discount { get; set; } = 0;

        public int Quantity { get; set; }
        public Size Size { get; set; }

        public string Description { get; set; }

        public string FilePath { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;
        public Guid ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; } = null!;
        public ICollection<Cart> Cart { get; set; }


    }
}
