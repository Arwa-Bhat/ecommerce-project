using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Domain
{
    public enum Gender
    {
        Male = 1,
        Female = 2

    }
    public enum UseRole
    {
        Admin = 1,
        Merchant = 2,
        Customer = 3
    }
    public enum UserStatus
    {
        Active = 1,
        Inactive = 2,
        Blocked = 3,
        Pending = 4
    }
    public enum AppModule
    {
        None = 0,
        User = 1,
        Category = 2,
        Product = 3,
    }

    public enum FileType
    {
        None = 0,
        Image = 1,
        Video = 2,
        Document = 3,
        Audio = 4,
        PDF = 5,
    }
    public enum Units
    {
        Pieces = 1,
        Gram = 2,
        KG = 3,
        Litre = 4,
        Dozen = 5,
        Meter = 6,
        Pair = 7
    }
    public enum Size
    { 
        M=1,
        SM=2,
        L=3,
        XL=4,
        XXL=5
    }

}
