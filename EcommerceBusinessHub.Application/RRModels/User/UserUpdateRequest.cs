using EcommerceBusinessHub.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.RRModels.User
{
    public class UserUpdateRequest
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmationCode { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public UseRole UserRole { get; set; }
        public UserStatus UserStatus { get; set; }
    }
}
