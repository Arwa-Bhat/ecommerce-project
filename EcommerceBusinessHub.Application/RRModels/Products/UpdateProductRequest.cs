using EcommerceBusinessHub.Domain;
using System;
using System.Collections.Generic;
using System.Text;


namespace ECommerce.Application.RRModels.Product
{
    public class UpdateProductRequest
    {
        public Guid Id { get; set; }
        public string? Title { get; set; } = string.Empty;
        public string? Brand { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public Units Units { get; set; }
    }
}
