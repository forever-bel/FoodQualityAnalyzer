using Microsoft.EntityFrameworkCore;
using FoodQualityAnalyzer.Models.Core;
using FoodQualityAnalyzer.Models.ViewModels;

namespace FoodQualityAnalyzer.Models.Data;

public class ProductService
{
    private readonly FoodQualityDbContext _context;

    public ProductService(FoodQualityDbContext context)
    {
        _context = context;
    }

    // Загрузка начальных данных
    public async Task SeedInitialProductsAsync()
    {
        if (await _context.FoodProducts.AnyAsync())
            return;

        var products = CreateProducts();
        await _context.FoodProducts.AddRangeAsync(products);
        await _context.SaveChangesAsync();
    }

    private List<FoodProduct> CreateProducts()
    {
        return new List<FoodProduct>
        {
            new Vegetable("Морковь", 40, 90, false, true),
            new Vegetable("Огурец", 25, 30, false, false),
            new Vegetable("Картофель", 297, 300, true, true),
            new Vegetable("Лук", 35, 100, true, true),
            new Vegetable("Томат", 10, 20, false, false),
            new Vegetable("Тыква", 68, 90, true, true),
            new Vegetable("Кабачок", 12, 35, true, true),
            new Vegetable("Батат", 40, 200, true, true),
            new Vegetable("Сладкий перец", 18, 20, false, false),

            new Fruit("Яблоко", 40, 50, true, false),
            new Fruit("Груша", 4, 30, true, false),
            new Fruit("Клубника", 9, 10, true, false),
            new Fruit("Банан", 3, 10, true, false),
            new Fruit("Драконий фрукт", 7, 10, false, true),
            new Fruit("Манго", 1, 10, true, true),
            new Fruit("Ананас", 15, 15, false, true),
            new Fruit("Виноград", 3, 10, true, false),
            new Fruit("Арбуз", 13, 15, false, false),
            new Fruit("Персик", 4, 10, true, false),
            new Fruit("Джекфрут", 3, 5, false, true),

            new Meat("Курица", 7, 15, false, false),
            new Meat("Говядина", 2, 15, true, true),
            new Meat("Свинина", 3, 15, true, true),
            new Meat("Конина", 4, 15, true, true),
            new Meat("Оленина", 7, 15, true, true),
            new Meat("Крольчатина", 11, 15, false, true),
            new Meat("Медвежатина", 15, 15, true, false),
            new Meat("Индейка", 14, 15, false, false),
            new Meat("Баранина", 8, 15, true, true),

            new Backery("Черный хлеб", 7, 7, false, true),
            new Backery("Белый хлеб", 6, 7, false, true),
            new Backery("Батон", 5, 7, false, true),
            new Backery("Багет", 3, 7, false, true),
            new Backery("Кекс", 13, 30, true, false),
            new Backery("Пончик", 7, 7, true, false),
            new Backery("Печенье", 28, 30, true, false),
            new Backery("Синабонн", 1, 2, true, false),
            new Backery("Рулет с клубникой", 2, 7, true, false)
        };
    }

    // CRUD операции
    public async Task<FoodProduct> AddProductAsync(FoodProduct product)
    {
        _context.FoodProducts.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task UpdateProductAsync(FoodProduct product)
    {
        _context.Entry(product).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task<bool> RemoveProductAsync(int id)
    {
        var product = await _context.FoodProducts.FindAsync(id);
        if (product == null) return false;

        product.Deactivate();
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<FoodProduct> GetProductByIdAsync(int id)
    {
        return await _context.FoodProducts
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
    }

    public async Task<IEnumerable<FoodProduct>> GetAllProductsAsync()
    {
        return await _context.FoodProducts
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<FoodProduct>> GetProductsByTypeAsync(string productType)
    {
        return await _context.FoodProducts
            .Where(p => p.IsActive && p.ProductType == productType)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<FoodProduct>> GetExpiringProductsAsync(int daysThreshold = 3)
    {
        return await _context.FoodProducts
            .Where(p => p.IsActive && p.DaysUntilBad <= daysThreshold)
            .OrderBy(p => p.DaysUntilBad)
            .ToListAsync();
    }
}