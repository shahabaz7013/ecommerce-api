using ecommerce_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ecommerce_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IShoppingService _shoppingService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IShoppingService shoppingService, ILogger<ProductsController> logger)
    {
        _shoppingService = shoppingService;
        _logger = logger;
    }

    [HttpGet("category/{category}")]
    public async Task<IActionResult> GetByCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return BadRequest("Category parameter is required.");
        }

        try
        {
            _logger.LogInformation("GET api/products/category/{Category} endpoint called", category);
            var products = await _shoppingService.GetProductsByCategoryAsync(category);
            return Ok(products);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Configuration error while fetching products for category {Category}", category);
            return StatusCode(500, new { message = "Service is misconfigured. Please check the API keys." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching products for category {Category}", category);
            return StatusCode(500, new { message = "An error occurred while fetching products from Google Shopping." });
        }
    }

    [HttpGet("search/{query}")]
    public async Task<IActionResult> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest("Query parameter is required.");
        }

        try
        {
            _logger.LogInformation("GET api/products/search/{Query} endpoint called", query);
            var products = await _shoppingService.SearchProductsAsync(query);
            return Ok(products);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Configuration error while searching products for query '{Query}'", query);
            return StatusCode(500, new { message = "Service is misconfigured. Please check the API keys." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching products for query '{Query}'", query);
            return StatusCode(500, new { message = "An error occurred while fetching products from Google Shopping." });
        }
    }
}
