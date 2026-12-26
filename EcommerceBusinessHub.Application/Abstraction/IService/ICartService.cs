using EcommerceBusinessHub.Application.RRModels.Cart;
using EcommerceBusinessHub.Application.Utils.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Application.Abstraction.IService
{
    public interface ICartService
    {
        Task<Result<CartResponse>> AddToCart(CartRequest model);

        Task<Result<CartResponse>> UpdateCartItem(CartUpdateRequest model);

        Task<Result<string>> DeleteCartItem(Guid cartId);

        //Task<Result<IEnumerable<CartItemResponse>>> GetCartItemsByCartId();

        Task<Result<IEnumerable<CartResponse>>> GetCartWithItems();
        //Task<Result<CartResponse>> AddToCart(CartRequest model);

        //Task<Result<CartResponse>> UpdateCartItem(CartUpdateRequest model);

        //Task<Result<string>> DeleteCartItem(Guid cartId);

        ////Task<Result<IEnumerable<CartResponse>>> GetCartItemsByUserId();
        //Task<Result<IEnumerable<CartResponse>>> GetCartItemsByUserId();
        //Task<CartResponse> GetCartsById();
        //Task<Result<CartResponse>> AddToCart(CartRequest model);

        //Task<Result<CartResponse>> UpdateCartItem(CartUpdateRequest model);

        //Task<Result<string>> DeleteCartItem(Guid cartId);

        //Task<Result<IEnumerable<CartResponse>>> GetCartItemsByUserId(Guid userId);

        //Task<CartResponse> GetCartsById();
        //Task<Result<CartResponse>> AddToCartAsync(CartRequest model);
        //Task<Result<CartFinalResponse>> GetAllCartItemsAsync();

        //Task<Result<CartResponse>> ClearCartAsync();
    }
}
