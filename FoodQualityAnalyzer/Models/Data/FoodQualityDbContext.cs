using Microsoft.EntityFrameworkCore;
using FoodQualityAnalyzer.Models.Core;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace FoodQualityAnalyzer.Models.Data;

public class FoodQualityDbContext : DbContext
{
    public DbSet<FoodProduct> FoodProducts { get; set; }
    public DbSet<Backery> Bakeries { get; set; }
    public DbSet<Fruit> Fruits { get; set; }
    public DbSet<Meat> Meats { get; set; }
    public DbSet<Vegetable> Vegetables { get; set; }
    public DbSet<Report> Reports { get; set; }

    public FoodQualityDbContext(DbContextOptions<FoodQualityDbContext> options)
    : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Используем TPT (Table Per Type) стратегию
        modelBuilder.Entity<FoodProduct>().ToTable("FoodProducts");
        modelBuilder.Entity<Backery>().ToTable("Bakeries");
        modelBuilder.Entity<Fruit>().ToTable("Fruits");
        modelBuilder.Entity<Meat>().ToTable("Meats");
        modelBuilder.Entity<Vegetable>().ToTable("Vegetables");

        // Конфигурация FoodProduct
        modelBuilder.Entity<FoodProduct>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).ValueGeneratedOnAdd();

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.ProductType)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(p => p.DaysUntilBad)
                .IsRequired()
                .HasColumnName("DaysUntilBad");

            entity.Property(p => p.MaxLifeDays)
                .IsRequired()
                .HasColumnName("MaxLifeDaysValue");

            entity.Property(p => p.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(p => p.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }

    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is FoodProduct &&
                       (e.State == EntityState.Added || e.State == EntityState.Modified));

        var now = DateTime.UtcNow;

        foreach (var entityEntry in entries)
        {
            var entity = (FoodProduct)entityEntry.Entity;

            if (entityEntry.State == EntityState.Added)
            {
                entity.CreatedAt = now;
            }

            entity.UpdatedAt = now;
        }
    }
}