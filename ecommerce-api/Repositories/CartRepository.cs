using ecommerce_api.Data;
using ecommerce_api.Models;
using Microsoft.EntityFrameworkCore;

namespace ecommerce_api.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _db;
    private readonly ILogger<CartRepository> _logger;

    public CartRepository(AppDbContext db, ILogger<CartRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IEnumerable<CartItem>> GetCartItemsAsync(int userId)
        => await _db.CartItems
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.AddedAt)
            .ToListAsync();

    public async Task<CartItem?> GetCartItemAsync(int userId, string productId)
        => await _db.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

    public async Task<CartItem> AddCartItemAsync(CartItem item)
    {
        _db.CartItems.Add(item);
        await _db.SaveChangesAsync();
        _logger.LogDebug("Added CartItem Id={Id} for UserId={UserId}", item.Id, item.UserId);
        return item;
    }

    public async Task<CartItem> UpdateCartItemAsync(CartItem item)
    {
        _db.CartItems.Update(item);
        await _db.SaveChangesAsync();
        _logger.LogDebug("Updated CartItem Id={Id} for UserId={UserId}", item.Id, item.UserId);
        return item;
    }

    public async Task<bool> RemoveCartItemAsync(int userId, string productId)
    {
        var item = await GetCartItemAsync(userId, productId);
        if (item is null) return false;

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        _logger.LogDebug("Removed CartItem ProductId={ProductId} for UserId={UserId}", productId, userId);
        return true;
    }

    public async Task<int> ClearCartAsync(int userId)
    {
        var items = await _db.CartItems
            .Where(c => c.UserId == userId)
            .ToListAsync();

        if (items.Count == 0) return 0;

        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync();
        _logger.LogDebug("Cleared {Count} cart items for UserId={UserId}", items.Count, userId);
        return items.Count;
    }

    public async Task<int> GetCartItemCountAsync(int userId)
        => await _db.CartItems
            .Where(c => c.UserId == userId)
            .SumAsync(c => (int?)c.Quantity) ?? 0;
}
