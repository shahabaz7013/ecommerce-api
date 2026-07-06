namespace ecommerce_api.DTOs;

// ─── Request DTOs ───────────────────────────────────────────────────────────

public class AddCartItemRequest
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductTitle { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
    public int Quantity { get; set; } = 1;
}

public class UpdateQuantityRequest
{
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

// ─── Response DTOs ──────────────────────────────────────────────────────────

public class CartItemResponse
{
    public int Id { get; set; }
    public string ProductId { get; set; } = string.Empty;
    public string ProductTitle { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
    public int Quantity { get; set; }
    public decimal ItemTotal { get; set; }
    public DateTime AddedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CartResponse
{
    public IEnumerable<CartItemResponse> Items { get; set; } = [];
    public decimal CartTotal { get; set; }
    public int TotalItems { get; set; }
}
