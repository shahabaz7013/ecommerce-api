using ecommerce_api.Configurations;
using ecommerce_api.DTOs;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace ecommerce_api.Services;

public class ShoppingService : IShoppingService
{
    private readonly HttpClient _httpClient;
    private readonly SerpApiOptions _options;
    private readonly ILogger<ShoppingService> _logger;

    public ShoppingService(
        HttpClient httpClient,
        IOptions<SerpApiOptions> options,
        ILogger<ShoppingService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            _logger.LogWarning("GetProductsByCategoryAsync called with empty category");
            return Enumerable.Empty<ProductDto>();
        }

        return await FetchProductsAsync(category, $"category '{category}'");
    }

    public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            _logger.LogWarning("SearchProductsAsync called with empty query");
            return Enumerable.Empty<ProductDto>();
        }

        return await FetchProductsAsync(query, $"query '{query}'");
    }

    // ---------------------------------------------------------------------------
    // Shared SerpAPI pipeline – both public methods delegate here to avoid
    // duplicating the HTTP / JSON / mapping logic.
    // ---------------------------------------------------------------------------
    private async Task<IEnumerable<ProductDto>> FetchProductsAsync(string searchTerm, string logContext)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            _logger.LogError("SerpApi API key is not configured in appsettings.json");
            throw new InvalidOperationException("SerpApi configuration is missing or incomplete.");
        }

        var url = $"search.json?engine=google_shopping&q={Uri.EscapeDataString(searchTerm)}&api_key={Uri.EscapeDataString(_options.ApiKey)}";

        try
        {
            _logger.LogInformation("Fetching products for {LogContext} from SerpApi", logContext);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var contentStream = await response.Content.ReadAsStreamAsync();
            var searchResponse = await JsonSerializer.DeserializeAsync<SerpApiSearchResponse>(contentStream);

            if (searchResponse?.ShoppingResults == null)
            {
                _logger.LogWarning("No shopping results returned from SerpApi for {LogContext}", logContext);
                return Enumerable.Empty<ProductDto>();
            }

            var products = searchResponse.ShoppingResults
                .Take(20)
                .Select(item => new ProductDto
                {
                    ProductId = item.ProductId ?? string.Empty,
                    Title = item.Title ?? string.Empty,
                    ImageUrl = item.Thumbnail ?? string.Empty,
                    Price = item.ExtractedPrice ?? ParsePrice(item.Price),
                    Rating = item.Rating ?? 0.0,
                    Brand = item.Brand ?? string.Empty,
                    StoreName = item.Source ?? string.Empty,
                    ProductUrl = item.Link ?? item.ProductLink ?? string.Empty,
                    ThumbnailUrl = item.Thumbnail ?? string.Empty
                })
                .ToList();

            _logger.LogInformation("Successfully retrieved {Count} products for {LogContext}", products.Count, logContext);
            return products;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error occurred while calling SerpApi for {LogContext}", logContext);
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON deserialization error occurred for {LogContext}", logContext);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred while fetching products for {LogContext}", logContext);
            throw;
        }
    }

    private static decimal ParsePrice(string? priceStr)
    {
        if (string.IsNullOrWhiteSpace(priceStr))
        {
            return 0.0m;
        }

        try
        {
            // Simple parsing to extract decimal from strings like "$1,299.99"
            var cleanPrice = new string(priceStr.Where(c => char.IsDigit(c) || c == '.').ToArray());
            if (decimal.TryParse(cleanPrice, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var result))
            {
                return result;
            }
        }
        catch
        {
            // Fallback to 0 if parsing fails
        }

        return 0.0m;
    }
}
