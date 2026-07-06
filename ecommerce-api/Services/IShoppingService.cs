using ecommerce_api.DTOs;

namespace ecommerce_api.Services;

public interface IShoppingService
{
    Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category);
    Task<IEnumerable<ProductDto>> SearchProductsAsync(string query);
}
