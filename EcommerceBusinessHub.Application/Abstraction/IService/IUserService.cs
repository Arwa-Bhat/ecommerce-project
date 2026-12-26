using EcommerceBusinessHub.Application.RRModels.User;
using EcommerceBusinessHub.Application.Utils.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IService
{
    public interface IUserService
    {
        Task<Result<IEnumerable<UserResponse>>> GetAllUsers();
        Task<Result<UserResponse>> GetUserById(Guid id);
        Task<Result<IEnumerable<UserResponse>>> GetUsersByEmail(string email);
        Task<Result<IEnumerable<UserResponse>>> GetUsersByRole(string userrole);

        Task<Result<UserResponse>> AddUser(UserRequest model);
        Task<Result<UserResponse>> DeleteUser(Guid id);
        Task<Result<UserResponse>> UpdateUser(UserUpdateRequest model);
    }
}
