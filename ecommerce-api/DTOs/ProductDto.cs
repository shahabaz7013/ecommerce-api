namespace ecommerce_api.DTOs;

public class ProductDto
{
    public string ProductId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public double Rating { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public string ProductUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
}
