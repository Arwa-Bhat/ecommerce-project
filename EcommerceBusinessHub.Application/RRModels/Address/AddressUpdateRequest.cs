using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.RRModels.Address
{
    public class AddressUpdateRequest:AddressRequest
    {
        public Guid Id { get; set; }
    }
}
