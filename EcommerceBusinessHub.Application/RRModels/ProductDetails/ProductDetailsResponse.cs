
using EcommerceBusinessHub.Application.RRModels.Files;
using EcommerceBusinessHub.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json;

namespace EcommerceBusinessHub.Application.RRModels.ProductDetails
{
    public class ProductDetailsResponse
    {
        public Guid Id { get; set; }
        public decimal PurschsePrice { get; set; }
        public decimal SellPrice { get; set; }
        public int Discount { get; set; }
        public int Quantity { get; set; }
        public Size Size { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public Guid ProductId { get; set; } 
        public DateTimeOffset CreatedOn { get; set; } 
    }




    public class ProductFullDetailsWithFilesResponse  
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Units Units { get; set; }
        public Guid SubCategoryId { get; set; }

        public DateTimeOffset CreatedOn { get; set; }

        public string? ProductDetailsJson { get; set; }
        public string? AppFilesJson { get; set; }


        [NotMapped]
        public List<ProductDetailsResponse> ProductDetails =>
            string.IsNullOrEmpty(ProductDetailsJson) ? null : JsonSerializer.Deserialize<List<ProductDetailsResponse>>(ProductDetailsJson);

     
        [NotMapped]
        public List<FileResponse> AppFiles =>
          string.IsNullOrEmpty(AppFilesJson) ? null : JsonSerializer.Deserialize<List<FileResponse>>(AppFilesJson);
    }
}
