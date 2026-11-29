using Microsoft.EntityFrameworkCore;
using SetBySet.Api.Models;

namespace SetBySet.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>() //aynı e-posta iki kez kaydedilemez" kuralı
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
