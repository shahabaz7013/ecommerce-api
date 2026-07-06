using ecommerce_api.Data;
using Microsoft.EntityFrameworkCore;

namespace ecommerce_api.Endpoints;

  public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        var categories = app.MapGroup("/categories");

        categories.MapGet("/", async (AppDbContext db) =>
            await db.Categories.ToListAsync());
    }
}
