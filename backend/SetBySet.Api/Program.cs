using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SetBySet.Api.Data;
using SetBySet.Api.Dtos;
using SetBySet.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapPost("/auth/register", async (RegisterRequest req, AppDbContext db, IPasswordHasher<User> hasher) =>
{
    var email = req.Email?.Trim().ToLowerInvariant();

    if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        return Results.BadRequest(new { error = "Gecerli bir e-posta girin." });

    if (string.IsNullOrEmpty(req.Password) || req.Password.Length < 8)
        return Results.BadRequest(new { error = "Sifre en az 8 karakter olmali." });

    if (await db.Users.AnyAsync(u => u.Email == email))
        return Results.Conflict(new { error = "Bu e-posta zaten kayitli." });

    var user = new User { Email = email };
    user.PasswordHash = hasher.HashPassword(user, req.Password);

    db.Users.Add(user);
    await db.SaveChangesAsync();

    return Results.Created($"/users/{user.Id}", new { user.Id, user.Email });
});

app.Run();
