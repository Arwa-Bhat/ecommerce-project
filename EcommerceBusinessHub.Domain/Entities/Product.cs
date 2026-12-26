
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EcommerceBusinessHub.Domain.Entities
{
    public class Product:BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Brand { get; set; } 
        public string Description { get; set; } = string.Empty;
        public Units Units { get; set; }
        public Guid SubCategoryId { get; set; }


        [ForeignKey(nameof(SubCategoryId))]
        public Subcategory Subcategory { get; set; } = null!;
        public ICollection<ProductDetails> ProductDetails { get; set; }



    }
}
