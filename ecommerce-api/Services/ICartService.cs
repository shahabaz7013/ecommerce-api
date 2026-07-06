using ecommerce_api.DTOs;

namespace ecommerce_api.Services;

public interface ICartService
{
    Task<CartItemResponse> AddToCartAsync(int userId, AddCartItemRequest request);
    Task<CartResponse> GetCartAsync(int userId);
    Task<CartItemResponse?> UpdateQuantityAsync(int userId, UpdateQuantityRequest request);
    Task<bool> RemoveFromCartAsync(int userId, string productId);
    Task<int> ClearCartAsync(int userId);
    Task<int> GetCartCountAsync(int userId);
}
