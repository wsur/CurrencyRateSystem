using Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Common.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Currency> Currencies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Настройка many-to-many связи между User и Currency
        modelBuilder.Entity<User>()
            .HasMany(u => u.Favorites)
            .WithMany(c => c.Users)
            .UsingEntity(j => j.ToTable("UserFavorites"));

        // Индексы для оптимизации
        modelBuilder.Entity<Currency>()
            .HasIndex(c => c.Name)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Name)
            .IsUnique();
    }
} 