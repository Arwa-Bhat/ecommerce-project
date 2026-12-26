using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.RRModels.SubCategory
{
    public class SubCategoryUpdateRequest
    {
        public Guid Id { get; set; }
        public string SubcategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Guid CategoryId { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
