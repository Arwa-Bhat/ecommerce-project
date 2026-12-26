using EcommerceBusinessHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.RRModels.Category
{
    public class CategoryResponse:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? FilePath { get; set; }
        public bool isActive { get; set; } = true;
    }
}
