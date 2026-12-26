using EcommerceBusinessHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.RRModels.Address
{
    public class AddressResponse:BaseEntity
    {
       
        public string AddressLine { get; set; }
        public string Landmark { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int Pincode { get; set; }
        public string? ContactNo { get; set; }
        public Guid UserId { get; set; }
    }
}
