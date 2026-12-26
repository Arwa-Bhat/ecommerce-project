
using EcommerceBusinessHub.Application.RRModels.Address;
using EcommerceBusinessHub.Application.Utils.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IService
{
    public interface IAddressService
    {
        Task<Result<AddressResponse>> AddAddress(AddressRequest model);
        Task<Result<AddressResponse>> UpdateAddress(AddressUpdateRequest model);
        Task<Result<AddressResponse>> GetAddressById(Guid id);
        Task<Result<IEnumerable<AddressResponse>>> GetAddressByUserId();
        Task<Result<AddressResponse>> DeleteById(Guid id);
        //Task<Result<int>> DeleteAddresses(IEnumerable<Guid> ids);
        //Task<Result<int>> DeleteAllAddresses();




    }
}
