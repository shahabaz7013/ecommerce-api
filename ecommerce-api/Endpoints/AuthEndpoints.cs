using ecommerce_api.Data;
using ecommerce_api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ecommerce_api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/google", async (
            LoginRequest request,
            AppDbContext db,
            IConfiguration config) =>
        {
            var user = await db.Users
                .FirstOrDefaultAsync(x => x.Email == request.Email);

            if (user == null)
            {
                user = new User
                {
                    Name = request.Name,
                    Email = request.Email,
                    GoogleId = request.GoogleId,
                    Picture = request.Picture
                };

                db.Users.Add(user);
                await db.SaveChangesAsync();
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Name,user.Name)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return Results.Ok(new
            {
                token = new JwtSecurityTokenHandler()
                    .WriteToken(token),
                user
            });
        });
    }
}