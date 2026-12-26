using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Application.RRModels.Cart;
using EcommerceBusinessHub.Domain.Entities;
using EcommerceBusinessHub.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace EcommerceBusinessHub.Persistence.Repository
{
    public class CartRepository(EcommerceBusinessHubContext context) : BaseRepository<Cart>(context), ICartRepository
    {
        public async Task<IEnumerable<CartResponse>> GetCartWithItems(Guid userId)
        {
            var cartItems = await context.Database.SqlQuery<CartResponse>($@"
    SELECT
                C.Id AS CartId,
                C.UserId,
                C.TotalAmount,
          (
            SELECT
            CI.Id AS CartItemId,
            CI.ProductDetailId,
            PD.ProductId,
            P.Title,
            P.Brand,
            PD.FilePath,
            CI.Price,
            CI.Discount,
            CI.FinalPrice,
            CI.Quantity
        FROM CartItems CI
        INNER JOIN ProductDetails PD
            ON PD.Id = CI.ProductDetailId
        INNER JOIN Products P
            ON P.Id = PD.ProductId
        WHERE CI.CartId = C.Id
        FOR JSON PATH
    ) AS CartItemResponse

FROM Carts C
WHERE C.UserId = {userId}
            


            ").ToListAsync();

            return cartItems;
        }
        //#region Get All Cart Items By Cart Id
        //public async Task<CartFullResponse> GetAllCartItemsAsync(Guid cartId)
        //{
        //    var cart = await context.Database.SqlQuery<CartFullResponse>($@"Select C.Id As CartId, UserId,
        //                                                                (     Select
        //                                                                      CI.Id,CI.ProductDetailId, CI.Quantity, PD.Price, PD.Discount,
        //                                                                       PD.ProductId, PD.FilePath, PD.FileName,PD.SoldQuantity,PD.TotalQuantity,P.Description, P.Brand
        //                                                                       From  CartItems CI
        //                                                                       Inner Join ProductDetails PD
        //                                                                       On CI.ProductDetailId= PD.Id

        //                                                                       INNER JOIN Products P
        //                                                                       ON PD.ProductId = P.Id
        //                                                                       Where CI.CartId= C.Id

        //                                                                       For JSON PATH
        //                                                                       ) AS CartItemsJson
        //                                                                       From Carts C
        //                                                                        Where  C.Id={cartId}").FirstOrDefaultAsync();

        //    return cart;
        //}
        //#endregion
    }
}

//SELECT
//                C.Id AS CartId,
//                C.UserId,
              
//          (
//            SELECT
//            CI.Id AS CartItemId,
//            CI.ProductDetailsId,
//            PD.ProductId,
//            P.Title,
//            P.Brand,
//            PD.FilePath,


//            CI.Quantity
//        FROM CartItems CI
//        INNER JOIN ProductDetails PD
//            ON PD.Id = CI.ProductDetailsId
//        INNER JOIN Products P
//            ON P.Id = PD.ProductId
//        WHERE CI.CartId = C.Id
//        FOR JSON PATH
//    ) AS CartItemResponse

//FROM Carts C
//WHERE C.UserId = '019F5AB3-4B87-7D00-83C2-3666CC0F9E02'