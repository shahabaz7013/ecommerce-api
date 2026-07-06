using ecommerce_api.Data;
using ecommerce_api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace ecommerce_api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var productsApi = app.MapGroup("/products");

        productsApi.MapGet("/", async (AppDbContext db) =>
            await db.Products.ToListAsync())
            .WithName("GetProducts");

        productsApi.MapGet("/{id}", async Task<Results<Ok<Product>, NotFound>> (int id, AppDbContext db) =>
            await db.Products.FindAsync(id) is { } product
                ? TypedResults.Ok(product)
                : TypedResults.NotFound())
            .WithName("GetProductById");

        productsApi.MapPost("/", async (Product product, AppDbContext db) =>
        {
            db.Products.Add(product);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/products/{product.Id}", product);
        }).WithName("CreateProduct");

        productsApi.MapPut("/{id}", async Task<Results<NoContent, NotFound>> (int id, Product inputProduct, AppDbContext db) =>
        {
            var product = await db.Products.FindAsync(id);
            if (product is null) return TypedResults.NotFound();

            product.Name = inputProduct.Name;
            product.Description = inputProduct.Description;
            product.Price = inputProduct.Price;
            product.CreatedAt = inputProduct.CreatedAt;

            await db.SaveChangesAsync();
            return TypedResults.NoContent();
        }).WithName("UpdateProduct");

        productsApi.MapDelete("/{id}", async Task<Results<NoContent, NotFound>> (int id, AppDbContext db) =>
        {
            if (await db.Products.FindAsync(id) is { } product)
            {
                db.Products.Remove(product);
                await db.SaveChangesAsync();
                return TypedResults.NoContent();
            }
            return TypedResults.NotFound();
        }).WithName("DeleteProduct");
    }
}
