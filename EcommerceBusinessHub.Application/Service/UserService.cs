using EcommerceBusinessHub.Application.Abstraction.IAppEncryption;
using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.RRModels.User;
using EcommerceBusinessHub.Application.Utils.Result;
using EcommerceBusinessHub.Domain;
using EcommerceBusinessHub.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EcommerceBusinessHub.Application.Service
{
    public class UserService(IUserRepository userRepository,IAppEncryption appEncryption):IUserService
    {
        public async Task<Result<UserResponse>> AddUser(UserRequest model)
        {
            var salt = appEncryption.GenerateSalt();
            var hashpassword = appEncryption.HashedPassword(model.Password, salt);

            Users user = new Users()
            {
                Email = model.Email,
                Password = hashpassword,
                ConfirmationCode = model.ConfirmationCode,
                Salt=appEncryption.GenerateSalt(),
                Gender = model.Gender,
                PhoneNo = model.PhoneNo,
                UserRole = model.UserRole,
                UserStatus = model.UserStatus

            };
            var ress = await userRepository.AddAsync(user);

            UserResponse res = new UserResponse()
            {
                Email = user.Email,
                Password = user.Password,
                ConfirmationCode = user.ConfirmationCode,
                Salt=user.Salt,
                Gender = user.Gender,
                PhoneNo = user.PhoneNo,
                UserRole = user.UserRole,
                UserStatus = user.UserStatus
            };

            return Result<UserResponse>.Success(res,"User added successfully");

        }

        public async Task<Result<UserResponse>> DeleteUser(Guid id)
        {
            var user = await userRepository.GetByIdAsync(id);
            if(user is null)
            {
                return Result<UserResponse>.Failure("User Not Found", StatusCodes.Status400BadRequest);
            }
            var res = await userRepository.DeleteAsync(user);
            UserResponse userlist = new UserResponse()
            {
                Id = user.Id,
                CreatedOn = user.CreatedOn,
                Email = user.Email,
                Password = user.Password,
                ConfirmationCode = user.ConfirmationCode,
                Salt = user.Salt,
                PhoneNo = user.PhoneNo,
                Gender = user.Gender,
                UserRole = user.UserRole,
                UserStatus = user.UserStatus

            };
            return Result<UserResponse>.Success(userlist);

        }

        public async Task<Result<IEnumerable<UserResponse>>> GetAllUsers()
        {
            var users = await userRepository.GetAll();
            if(users is null)
            {
                return Result<IEnumerable<UserResponse>>.Failure("No user found", StatusCodes.Status400BadRequest);
            }
            var userlist = users.Select(x => new UserResponse
            {
                Id =x.Id,
                CreatedOn =x.CreatedOn,
                Email = x.Email,
                Password = x.Password,
                ConfirmationCode = x.ConfirmationCode,
                Salt = x.Salt,
                PhoneNo = x.PhoneNo,
                Gender = x.Gender,
                UserRole = x.UserRole,
                UserStatus = x.UserStatus
            }).ToList();
            return Result<IEnumerable<UserResponse>>.Success(userlist);
        }

        public async Task<Result<UserResponse>> GetUserById(Guid id)
        {
            var users = await userRepository.GetByIdAsync(id);
            if (users is null)
            {
                return Result<UserResponse>.Failure("No user found", StatusCodes.Status400BadRequest);
            }
            UserResponse userdetail = new UserResponse()
            {
                Id = users.Id,
                CreatedOn = users.CreatedOn,
                Email = users.Email,
                Password = users.Password,
                ConfirmationCode = users.ConfirmationCode,
                Salt = users.Salt,
                PhoneNo = users.PhoneNo,
                Gender = users.Gender,
                UserRole = users.UserRole,
                UserStatus = users.UserStatus

            };
            return Result < UserResponse >.Success(userdetail);
        }

        public async Task<Result<IEnumerable<UserResponse>>> GetUsersByEmail(string email)
        {
            var user = await userRepository.FindByAsync(x => x.Email == email);
            if (user is null)
            {
                return Result < IEnumerable<UserResponse>>.Failure("No user found with this email", StatusCodes.Status400BadRequest);
            }
            var userlist = user.Select(x => new UserResponse
            {
                Id = x.Id,
                CreatedOn = x.CreatedOn,
                Email = x.Email,
                Password = x.Password,
                ConfirmationCode = x.ConfirmationCode,
                Salt = x.Salt,
                PhoneNo = x.PhoneNo,
                Gender = x.Gender,
                UserRole = x.UserRole,
                UserStatus = x.UserStatus


            }).ToList();
            return Result<IEnumerable<UserResponse>>.Success(userlist);
        }

        public async Task<Result<IEnumerable<UserResponse>>> GetUsersByRole(string userrole)
        {
            UseRole role = Enum.Parse<UseRole>(userrole);
            var user = await userRepository.FindByAsync(x => x.UserRole == role);
            if (user is null)
            {
                return Result<IEnumerable<UserResponse>>.Failure("No user found with this role", StatusCodes.Status400BadRequest);
            }
            var userlist = user.Select(x => new UserResponse
            {
                Id = x.Id,
                CreatedOn = x.CreatedOn,
                Email = x.Email,
                Password = x.Password,
                ConfirmationCode = x.ConfirmationCode,
                Salt = x.Salt,
                PhoneNo = x.PhoneNo,
                Gender = x.Gender,
                UserRole = x.UserRole,
                UserStatus = x.UserStatus
            }).ToList();
            return Result<IEnumerable<UserResponse>>.Success(userlist);
        }

        public async Task<Result<UserResponse>> UpdateUser(UserUpdateRequest model)
        {
            var user = await userRepository.GetByIdAsync(model.Id);
            if (user is null)
            {
                return Result<UserResponse>.Failure("No user found with this email", StatusCodes.Status400BadRequest);
            }
            user.Email = model.Email;
            user.Password = model.Password;
            user.ConfirmationCode = model.ConfirmationCode;
            user.PhoneNo = model.PhoneNo;
            user.Gender = model.Gender;
            user.UserRole = model.UserRole;
            user.UserStatus = model.UserStatus;

            await userRepository.UpdateAsync(user);
            UserResponse res = new UserResponse()
            {
                Id = user.Id,
                CreatedOn = user.CreatedOn,
                Email = user.Email,
                Password = user.Password,
                ConfirmationCode = user.ConfirmationCode,
                PhoneNo = user.PhoneNo,
                Gender = user.Gender,
                UserRole = user.UserRole,
                UserStatus = user.UserStatus,
            };
            return Result<UserResponse>.Success(res);


        }
    }
}
