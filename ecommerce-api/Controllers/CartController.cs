using ecommerce_api.DTOs;
using ecommerce_api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ecommerce_api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly ILogger<CartController> _logger;

    public CartController(ICartService cartService, ILogger<CartController> logger)
    {
        _cartService = cartService;
        _logger = logger;
    }

    // ─── Helper ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Extracts the authenticated user's integer ID from the JWT claim.
    /// Throws UnauthorizedAccessException if the claim is missing or invalid.
    /// </summary>
    private int GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(value) || !int.TryParse(value, out var userId))
            throw new UnauthorizedAccessException("Invalid or missing user identity in token.");
        return userId;
    }

    // ─── POST /api/cart/add ──────────────────────────────────────────────────

    [HttpPost("add")]
    public async Task<IActionResult> AddToCart([FromBody] AddCartItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ProductId))
            return BadRequest(new { message = "ProductId is required." });
        if (request.Quantity < 1)
            return BadRequest(new { message = "Quantity must be at least 1." });
        if (request.ProductPrice < 0)
            return BadRequest(new { message = "ProductPrice cannot be negative." });

        try
        {
            var userId = GetUserId();
            _logger.LogInformation("POST api/cart/add | UserId={UserId} | ProductId={ProductId}", userId, request.ProductId);
            var item = await _cartService.AddToCartAsync(userId, request);
            return Ok(item);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding product to cart");
            return StatusCode(500, new { message = "An error occurred while adding the product to the cart." });
        }
    }

    // ─── GET /api/cart ───────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        try
        {
            var userId = GetUserId();
            _logger.LogInformation("GET api/cart | UserId={UserId}", userId);
            var cart = await _cartService.GetCartAsync(userId);
            return Ok(cart);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving cart");
            return StatusCode(500, new { message = "An error occurred while retrieving the cart." });
        }
    }

    // ─── PUT /api/cart/update-quantity ───────────────────────────────────────

    [HttpPut("update-quantity")]
    public async Task<IActionResult> UpdateQuantity([FromBody] UpdateQuantityRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ProductId))
            return BadRequest(new { message = "ProductId is required." });
        if (request.Quantity < 1)
            return BadRequest(new { message = "Quantity must be at least 1." });

        try
        {
            var userId = GetUserId();
            _logger.LogInformation("PUT api/cart/update-quantity | UserId={UserId} | ProductId={ProductId} | Qty={Quantity}",
                userId, request.ProductId, request.Quantity);
            var updated = await _cartService.UpdateQuantityAsync(userId, request);
            if (updated is null)
                return NotFound(new { message = "Cart item not found." });
            return Ok(updated);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating cart quantity");
            return StatusCode(500, new { message = "An error occurred while updating the cart." });
        }
    }

    // ─── DELETE /api/cart/remove/{productId} ─────────────────────────────────

    [HttpDelete("remove/{productId}")]
    public async Task<IActionResult> RemoveFromCart(string productId)
    {
        if (string.IsNullOrWhiteSpace(productId))
            return BadRequest(new { message = "ProductId is required." });

        try
        {
            var userId = GetUserId();
            _logger.LogInformation("DELETE api/cart/remove/{ProductId} | UserId={UserId}", productId, userId);
            var removed = await _cartService.RemoveFromCartAsync(userId, productId);
            if (!removed)
                return NotFound(new { message = "Cart item not found." });
            return Ok(new { message = "Product removed from cart." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing product from cart");
            return StatusCode(500, new { message = "An error occurred while removing the product from the cart." });
        }
    }

    // ─── DELETE /api/cart/clear ──────────────────────────────────────────────

    [HttpDelete("clear")]
    public async Task<IActionResult> ClearCart()
    {
        try
        {
            var userId = GetUserId();
            _logger.LogInformation("DELETE api/cart/clear | UserId={UserId}", userId);
            var count = await _cartService.ClearCartAsync(userId);
            return Ok(new { message = $"Cart cleared. {count} item(s) removed." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing cart");
            return StatusCode(500, new { message = "An error occurred while clearing the cart." });
        }
    }

    // ─── GET /api/cart/count ─────────────────────────────────────────────────

    [HttpGet("count")]
    public async Task<IActionResult> GetCartCount()
    {
        try
        {
            var userId = GetUserId();
            _logger.LogInformation("GET api/cart/count | UserId={UserId}", userId);
            var count = await _cartService.GetCartCountAsync(userId);
            return Ok(new { count });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cart count");
            return StatusCode(500, new { message = "An error occurred while getting the cart count." });
        }
    }
}
