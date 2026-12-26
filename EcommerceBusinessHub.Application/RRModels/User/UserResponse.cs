using EcommerceBusinessHub.Domain;
using EcommerceBusinessHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.RRModels.User
{
    public class UserResponse:BaseEntity
    {
        public string Email { get; set; }
        public string Password { get; set; } = string.Empty;
        public string ConfirmationCode { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public string PhoneNo { get; set; }
        public Gender Gender { get; set; }
        public UseRole UserRole { get; set; }
        public UserStatus UserStatus { get; set; }
    }
}
