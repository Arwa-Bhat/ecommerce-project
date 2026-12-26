
using EcommerceBusinessHub.Application.RRModels.Files;
using EcommerceBusinessHub.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json;

namespace EcommerceBusinessHub.Application.RRModels.ProductDetails
{
    public class ProductDetailsWithFilesResponse
    {
        public Guid Id { get; set; }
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
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public Guid ProductDetailId { get; set; }

        public DateTimeOffset CreatedOn { get; set; }

        public string? AppFilesJson { get; set; } // This will hold the JSON string of app files

        //public string ProductDetailsJson { get; set; } // This will hold the JSON string of product details
        //[NotMapped]
        //public List<ProductDetailsResponse> ProductDetails => string.IsNullOrEmpty(ProductDetailsJson) ? null : JsonSerializer.Deserialize<List<ProductDetailsResponse>>(ProductDetailsJson);


        [NotMapped]
        public List<FileResponse> AppFiles => string.IsNullOrEmpty(AppFilesJson) ? null : JsonSerializer.Deserialize<List<FileResponse>>(AppFilesJson);

    }
}


