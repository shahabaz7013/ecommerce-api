using System.Text.Json.Serialization;

namespace ecommerce_api.DTOs;

public class SerpApiSearchResponse
{
    [JsonPropertyName("shopping_results")]
    public List<SerpApiShoppingResult>? ShoppingResults { get; set; }
}

public class SerpApiShoppingResult
{
    [JsonPropertyName("product_id")]
    public string? ProductId { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("thumbnail")]
    public string? Thumbnail { get; set; }

    [JsonPropertyName("price")]
    public string? Price { get; set; }

    [JsonPropertyName("extracted_price")]
    public decimal? ExtractedPrice { get; set; }

    [JsonPropertyName("rating")]
    public double? Rating { get; set; }

    [JsonPropertyName("brand")]
    public string? Brand { get; set; }

    [JsonPropertyName("source")]
    public string? Source { get; set; }

    [JsonPropertyName("link")]
    public string? Link { get; set; }

    [JsonPropertyName("product_link")]
    public string? ProductLink { get; set; }
}
