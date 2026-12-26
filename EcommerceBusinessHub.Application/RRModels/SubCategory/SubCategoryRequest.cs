using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.RRModels.SubCategory
{
    public class SubCategoryRequest
    {
        public string SubcategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Guid CategoryId { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
