using EcommerceBusinessHub.Application.Abstraction.IContextService;
using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.Address;
using EcommerceBusinessHub.Application.Utils.Result;
using EcommerceBusinessHub.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Service
{
    public class AddressService(IAddressRepository addressRepository,IContextService contextService) : IAddressService
    {
        public async Task<Result<AddressResponse>> AddAddress(AddressRequest model)
        {
            var userId = contextService.GetUserId();
            if (userId == Guid.Empty)
            {
                return Result<AddressResponse>.Failure("unauthorized user please login again", StatusCodes.Status401Unauthorized);
            }

            var addresses = await addressRepository.FindByAsync(x => x.UserId == userId);
       
            var address = new Address
            {
                AddressLine = model.AddressLine,
                Landmark = model.Landmark,
                State = model.State,
                City = model.City,
                Pincode = model.Pincode,
                ContactNo = model.ContactNo,
                UserId = userId,
            };
           var returnValue= await addressRepository.AddAsync(address);
       
            if (returnValue > 0)
            {
                return Result<AddressResponse>.Success(value: new AddressResponse
                {
                    Id = address.Id,
                    AddressLine = address.AddressLine,
                    Landmark = address.Landmark,
                    City = address.City,
                    State = address.State,
                    Pincode = address.Pincode,
                    ContactNo = address.ContactNo,
                    UserId = address.UserId
                }, message: "Address added successfully", statusCode: StatusCodes.Status201Created);
            }
            return Result<AddressResponse>.Failure("Failed to add", StatusCodes.Status500InternalServerError);
        }

        public async Task<Result<AddressResponse>> DeleteById(Guid id)
        {
            var address=await addressRepository.GetByIdAsync(id);
            if(address is null)
            {
                return Result<AddressResponse>.Failure("No address found", StatusCodes.Status400BadRequest);
            }
            var response=await addressRepository.DeleteByIdAsync(id);
            if (response > 0)
            {
                return Result<AddressResponse>.Success(value:new AddressResponse
                {
                    Id=address.Id,
                    CreatedOn=address.CreatedOn,    
                    AddressLine=address.AddressLine,
                    Landmark=address.Landmark,
                    State=address.State,    
                    City=address.City,
                    Pincode=address.Pincode,
                    ContactNo=address.ContactNo,
                    UserId = address.UserId

                },message:"Address deleted successfully", StatusCodes.Status200OK);
            }
            return Result<AddressResponse>.Failure("Something Went wrong", StatusCodes.Status500InternalServerError);

        }

        public async Task<Result<AddressResponse>> GetAddressById(Guid id)
        {
            var address=await addressRepository.GetByIdAsync(id);
            if(address is null)
            {
                return Result<AddressResponse>.Failure("Address not found", StatusCodes.Status400BadRequest);
            }
            AddressResponse addressResponse = new AddressResponse()
            {
                AddressLine=address.AddressLine,
                Landmark= address.Landmark,
                City= address.City,
                State= address.State,
                Pincode= address.Pincode,
                ContactNo= address.ContactNo,
                CreatedOn= address.CreatedOn,
                Id= address.Id,
                UserId= address.UserId,
            };
            return Result<AddressResponse>.Success(addressResponse);
        }

        public async Task<Result<IEnumerable<AddressResponse>>> GetAddressByUserId()
        {
             var userId = contextService.GetUserId();
            if (userId == Guid.Empty)
            {
                return Result<IEnumerable<AddressResponse>>.Failure("No Corresponding users address found", StatusCodes.Status401Unauthorized);
            }
            var addresses = await addressRepository.FindByAsync(x => x.UserId == userId);
            if (addresses is not null)
            {
                var allAddresses = addresses.Select(x => new AddressResponse
                {
                    Id = x.Id,
                    AddressLine = x.AddressLine,
                    Landmark = x.Landmark,
                    City = x.City,
                    State = x.State,
                    Pincode = x.Pincode,
                    ContactNo = x.ContactNo,
                    UserId = userId
                });
                return Result<IEnumerable<AddressResponse>>.Success(value: allAddresses, message: "Addresses Fetched successfully", statusCode: StatusCodes.Status200OK);
            }

            return Result<IEnumerable<AddressResponse>>.Failure("Something went wrong", StatusCodes.Status500InternalServerError);
        }

        public async Task<Result<AddressResponse>> UpdateAddress(AddressUpdateRequest model)
        {
            var address = await addressRepository.GetByIdAsync(model.Id);
            if (address is null)
            {
                return Result<AddressResponse>.Failure("No Address found matching with this id", StatusCodes.Status401Unauthorized);
            }

            address.Landmark = model.Landmark;
            address.City = model.City;
            address.AddressLine = model.AddressLine;
            address.ContactNo = model.ContactNo;
            address.State = model.State;
            address.Pincode = model.Pincode;

            var returnValue=await addressRepository.UpdateAsync(address);
           

            if (returnValue > 0)
            {
                var addressResponse = new AddressResponse()
                {
                    Landmark = address.Landmark,
                    City = address.City,
                    AddressLine = address.AddressLine,
                    ContactNo = address.ContactNo,
                    State = address.State,
                    Pincode = address.Pincode,
                    Id = address.Id,
                    UserId = address.UserId
                };
                return Result<AddressResponse>.Success(value: addressResponse, message: "Address updated Successfully");
            }

            return Result<AddressResponse>.Failure("Something went wrong", StatusCodes.Status500InternalServerError);
        }
    }
}
