using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace EcommerceBusinessHub.Domain.Entities
{
    public class Users:BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmationCode{ get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public UseRole UserRole { get; set; }
        public UserStatus UserStatus { get; set; }
    }
}
