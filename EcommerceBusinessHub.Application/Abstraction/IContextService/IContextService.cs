using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IContextService
{
    public interface IContextService
    {
        Guid GetUserId();
        string GetUserEmail();
        string GetUserPhoneNo();
        string GetUserRole();
        string GetUserStatus();
        string GetCurrentURI();
        string GetClientURI();
    }
}
