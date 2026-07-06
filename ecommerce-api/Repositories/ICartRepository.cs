using ecommerce_api.Models;

namespace ecommerce_api.Repositories;

public interface ICartRepository
{
    Task<IEnumerable<CartItem>> GetCartItemsAsync(int userId);
    Task<CartItem?> GetCartItemAsync(int userId, string productId);
    Task<CartItem> AddCartItemAsync(CartItem item);
    Task<CartItem> UpdateCartItemAsync(CartItem item);
    Task<bool> RemoveCartItemAsync(int userId, string productId);
    Task<int> ClearCartAsync(int userId);
    Task<int> GetCartItemCountAsync(int userId);
}
