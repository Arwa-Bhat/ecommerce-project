using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Domain.Entities;
using EcommerceBusinessHub.Persistence.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Persistence.Repository
{
    public class AddressRepository(EcommerceBusinessHubContext context):BaseRepository<Address>(context),IAddressRepository
    {
    }
}
