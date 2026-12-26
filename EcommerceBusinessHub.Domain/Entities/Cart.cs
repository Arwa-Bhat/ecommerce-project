using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EcommerceBusinessHub.Domain.Entities
{
    public class Cart : BaseEntity
    {
        public Guid UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public ICollection<CartItem> CartItems { get;set;}

        [ForeignKey(nameof(UserId))]
        public Users User { get; set; }
       
    }
}
