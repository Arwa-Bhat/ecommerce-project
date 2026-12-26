using EcommerceBusinessHub.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EcommerceBusinessHub.Application.RRModels.Auth
{
    public class SignUpRequest
    {
        [Required(ErrorMessage = "Email is requird")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;
        public string ConfirmationCode { get; set; } = string.Empty;
        public string PhoneNo { get; set; }
        public Gender Gender { get; set; }
        public UseRole UserRole { get; set; }
        public UserStatus UserStatus { get; set; }
    }
}
