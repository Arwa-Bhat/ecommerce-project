using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Domain.Entities
{
    public class Category:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
