using FoodQualityAnalyzer.Models.Data;
using Microsoft.EntityFrameworkCore;
using FoodQualityAnalyzer.Models.Core;

namespace Model.Core;

public partial class FoodQualityService : ISpreadable, IShrinkable, IStatistic
{
    private readonly FoodQualityDbContext _context;

    public FoodQualityService(FoodQualityDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    #region ISpreadable Implementation

    public async Task AddAsync(FoodProduct product)
    {
        if (product == null) throw new ArgumentNullException(nameof(product));

        await _context.Set<FoodProduct>().AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<FoodProduct> products)
    {
        if (products == null) throw new ArgumentNullException(nameof(products));

        await _context.Set<FoodProduct>().AddRangeAsync(products);
        await _context.SaveChangesAsync();
    }

    // Для совместимости оставляем синхронные методы
    public void Add(FoodProduct product)
    {
        AddAsync(product).GetAwaiter().GetResult();
    }

    public void Add(IEnumerable<FoodProduct> products)
    {
        AddRangeAsync(products).GetAwaiter().GetResult();
    }

    #endregion

    #region IShrinkable Implementation

    public async Task RemoveAsync(FoodProduct product)
    {
        if (product == null) return;

        product.Deactivate();
        _context.Entry(product).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(int id)
    {
        var product = await _context.Set<FoodProduct>().FindAsync(id);
        if (product != null)
        {
            await RemoveAsync(product);
        }
    }

    public async Task RemoveLastAsync()
    {
        var lastProduct = await _context.Set<FoodProduct>()
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync();

        if (lastProduct != null)
        {
            await RemoveAsync(lastProduct);
        }
    }

    // Синхронные версии для интерфейсов
    public void Remove(FoodProduct product)
    {
        RemoveAsync(product).GetAwaiter().GetResult();
    }

    public void Remove(int id)
    {
        RemoveAsync(id).GetAwaiter().GetResult();
    }

    public void Remove()
    {
        RemoveLastAsync().GetAwaiter().GetResult();
    }

    #endregion

    #region IStatistic Implementation

    public double MaxQuality(IEnumerable<FoodProduct> products)
    {
        var activeProducts = GetActiveProducts(products);
        return activeProducts.Any() ? activeProducts.Select(p => p.GetQuality()).Max() : 0;
    }

    public double MinQuality(IEnumerable<FoodProduct> products)
    {
        var activeProducts = GetActiveProducts(products);
        return activeProducts.Any() ? activeProducts.Select(p => p.GetQuality()).Min() : 0;
    }

    public double AverageQuality(IEnumerable<FoodProduct> products)
    {
        var activeProducts = GetActiveProducts(products);
        return activeProducts.Any() ? activeProducts.Select(p => p.GetQuality()).Average() : 0;
    }

    public double MedianQuality(IEnumerable<FoodProduct> products)
    {
        var activeProducts = GetActiveProducts(products);
        if (!activeProducts.Any()) return 0;

        var sorted = activeProducts.Select(p => p.GetQuality()).OrderBy(q => q).ToList();
        var count = sorted.Count;

        if (count % 2 == 1) return sorted[count / 2];
        return (sorted[count / 2 - 1] + sorted[count / 2]) / 2.0;
    }

    private IEnumerable<FoodProduct> GetActiveProducts(IEnumerable<FoodProduct> products)
    {
        return products?.Where(p => p != null && p.IsActive) ?? Enumerable.Empty<FoodProduct>();
    }

    #endregion

    #region Дополнительные методы для работы с БД

    // Асинхронные версии
    public async Task<IEnumerable<FoodProduct>> GetAllProductsAsync()
    {
        return await _context.Set<FoodProduct>()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<FoodProduct>> GetProductsByTypeAsync(string productType)
    {
        return await _context.Set<FoodProduct>()
            .Where(p => p.IsActive && p.ProductType == productType)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<FoodProduct>> GetExpiringProductsAsync(int daysThreshold = 3)
    {
        return await _context.Set<FoodProduct>()
            .Where(p => p.IsActive && p.DaysUntilBad <= daysThreshold)
            .OrderBy(p => p.DaysUntilBad)
            .ToListAsync();
    }

    public async Task<FoodProduct> GetProductByIdAsync(int id)
    {
        return await _context.Set<FoodProduct>().FindAsync(id);
    }

    public async Task UpdateProductAsync(FoodProduct product)
    {
        if (product == null) throw new ArgumentNullException(nameof(product));

        product.UpdatedAt = DateTime.UtcNow;
        _context.Entry(product).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task<Dictionary<string, double>> GetQualityStatisticsAsync()
    {
        var products = await GetAllProductsAsync();

        return new Dictionary<string, double>
        {
            { "MaxQuality", MaxQuality(products) },
            { "MinQuality", MinQuality(products) },
            { "AverageQuality", AverageQuality(products) },
            { "MedianQuality", MedianQuality(products) },
            { "TotalProducts", products.Count() }
        };
    }

    // Синхронные версии (для обратной совместимости)
    public IEnumerable<FoodProduct> GetAllProducts()
    {
        return GetAllProductsAsync().GetAwaiter().GetResult();
    }

    public FoodProduct GetProductById(int id)
    {
        return GetProductByIdAsync(id).GetAwaiter().GetResult();
    }

    public void UpdateProduct(FoodProduct product)
    {
        UpdateProductAsync(product).GetAwaiter().GetResult();
    }

    public Dictionary<string, double> GetQualityStatistics()
    {
        return GetQualityStatisticsAsync().GetAwaiter().GetResult();
    }

    #endregion
}