using System;
using System.Collections.Generic;
using System.Text;
using EcommerceBusinessHub.Application.Abstraction.IContextService;
using EcommerceBusinessHub.Infrastructure.JwtProvider;
using Microsoft.AspNetCore.Http;

namespace EcommerceBusinessHub.Infrastructure.ContextService
{
    public class ContextService(IHttpContextAccessor context) : IContextService
    {
        public string GetClientURI()
        {
            var res = context.HttpContext.Request.Headers;
            var referer = context.HttpContext.Request.Headers["Referer"]!;
            return referer;
        }

        public string GetCurrentURI()
        {
            return context.HttpContext.Request.Path.ToString();
        }

        public string GetUserEmail()
        {
            return context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == UsersClaims.Email)!.Value;
        }

        public string GetUserPhoneNo()
        {
            return context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == UsersClaims.PhoneNo)!.Value;
        }

        public Guid GetUserId()
        {

            var claim = context.HttpContext?.User?.Claims
                       .FirstOrDefault(x => x.Type == UsersClaims.UserId);

            if (claim == null)
                throw new UnauthorizedAccessException("User Id claim not found.");

            return Guid.Parse(claim.Value);

        }

        public string GetUserRole()
        {
            return context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == UsersClaims.UserRole)!.Value;
        }


        public string GetUserStatus()
        {
            return context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == UsersClaims.UserStatus)!.Value;
        }

     
    }
}
