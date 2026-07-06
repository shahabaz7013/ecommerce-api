using ecommerce_api.DTOs;
using ecommerce_api.Models;
using ecommerce_api.Repositories;

namespace ecommerce_api.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly ILogger<CartService> _logger;

    public CartService(ICartRepository cartRepository, ILogger<CartService> logger)
    {
        _cartRepository = cartRepository;
        _logger = logger;
    }

    public async Task<CartItemResponse> AddToCartAsync(int userId, AddCartItemRequest request)
    {
        var existing = await _cartRepository.GetCartItemAsync(userId, request.ProductId);

        if (existing is not null)
        {
            // Product already in cart — increment quantity instead of duplicating
            existing.Quantity += request.Quantity;
            existing.UpdatedAt = DateTime.UtcNow;
            var updated = await _cartRepository.UpdateCartItemAsync(existing);
            _logger.LogInformation(
                "Incremented quantity for ProductId={ProductId} (now {Quantity}) in cart for UserId={UserId}",
                request.ProductId, updated.Quantity, userId);
            return MapToResponse(updated);
        }

        var newItem = new CartItem
        {
            UserId = userId,
            ProductId = request.ProductId,
            ProductTitle = request.ProductTitle,
            ProductImage = request.ProductImage,
            ProductPrice = request.ProductPrice,
            Quantity = request.Quantity,
            AddedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var added = await _cartRepository.AddCartItemAsync(newItem);
        _logger.LogInformation(
            "Added ProductId={ProductId} to cart for UserId={UserId}", request.ProductId, userId);
        return MapToResponse(added);
    }

    public async Task<CartResponse> GetCartAsync(int userId)
    {
        var items = await _cartRepository.GetCartItemsAsync(userId);
        var responses = items.Select(MapToResponse).ToList();

        return new CartResponse
        {
            Items = responses,
            CartTotal = responses.Sum(i => i.ItemTotal),
            TotalItems = responses.Sum(i => i.Quantity)
        };
    }

    public async Task<CartItemResponse?> UpdateQuantityAsync(int userId, UpdateQuantityRequest request)
    {
        var existing = await _cartRepository.GetCartItemAsync(userId, request.ProductId);
        if (existing is null) return null;

        existing.Quantity = request.Quantity;
        existing.UpdatedAt = DateTime.UtcNow;
        var updated = await _cartRepository.UpdateCartItemAsync(existing);

        _logger.LogInformation(
            "Updated quantity for ProductId={ProductId} to {Quantity} for UserId={UserId}",
            request.ProductId, request.Quantity, userId);
        return MapToResponse(updated);
    }

    public async Task<bool> RemoveFromCartAsync(int userId, string productId)
    {
        var removed = await _cartRepository.RemoveCartItemAsync(userId, productId);
        if (removed)
            _logger.LogInformation("Removed ProductId={ProductId} from cart for UserId={UserId}", productId, userId);
        return removed;
    }

    public async Task<int> ClearCartAsync(int userId)
    {
        var count = await _cartRepository.ClearCartAsync(userId);
        _logger.LogInformation("Cleared {Count} item(s) from cart for UserId={UserId}", count, userId);
        return count;
    }

    public async Task<int> GetCartCountAsync(int userId)
        => await _cartRepository.GetCartItemCountAsync(userId);

    // ─── Mapping ─────────────────────────────────────────────────────────────

    private static CartItemResponse MapToResponse(CartItem item) => new()
    {
        Id = item.Id,
        ProductId = item.ProductId,
        ProductTitle = item.ProductTitle,
        ProductImage = item.ProductImage,
        ProductPrice = item.ProductPrice,
        Quantity = item.Quantity,
        ItemTotal = item.ProductPrice * item.Quantity,
        AddedAt = item.AddedAt,
        UpdatedAt = item.UpdatedAt
    };
}
