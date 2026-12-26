using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Domain.Entities
{
    public class Coupon:BaseEntity
    {
        public string CouponCode { get; set; } = string.Empty;

        public string CouponName { get; set; } = string.Empty;

        public string CouponDescription { get; set; } = string.Empty;

        public int Discount { get; set; }

        public DateTimeOffset Expiry { get; set; }

        public bool IsActive { get; set; }
    }
}
