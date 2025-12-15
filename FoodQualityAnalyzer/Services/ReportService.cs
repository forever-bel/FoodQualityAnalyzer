using Microsoft.EntityFrameworkCore;
using FoodQualityAnalyzer.Models.Core;
using System.Text.Json;
using FoodQualityAnalyzer.Models.Data;

namespace FoodQualityAnalyzer.Services;

public class ReportService
{
    private readonly FoodQualityDbContext _context;
    private readonly FoodQualityService _analyzer;

    public ReportService(FoodQualityDbContext context, FoodQualityService analyzer)
    {
        _context = context;
        _analyzer = analyzer;
    }

    public async Task<Report> GenerateReportAsync(IEnumerable<FoodProduct> products, string title = null)
    {
        var productList = products?.ToList() ?? new List<FoodProduct>();

        var report = new Report
        {
            Title = title ?? $"Отчет от {DateTime.Now:dd.MM.yyyy HH:mm}",
            GeneratedAt = DateTime.UtcNow,
            MaxQuality = _analyzer.MaxQuality(productList),
            MinQuality = _analyzer.MinQuality(productList),
            AverageQuality = _analyzer.AverageQuality(productList),
            MedianQuality = _analyzer.MedianQuality(productList), // Добавляем медиану
            ProductCount = productList.Count,
            ReportData = SerializeProductsWithQualityToJson(productList)
        };

        _context.Reports.Add(report);
        await _context.SaveChangesAsync();

        return report;
    }

    public async Task<Report> GenerateReportAsync(string title = null)
    {
        var products = await _context.FoodProducts
            .Where(p => p.IsActive)
            .ToListAsync();

        return await GenerateReportAsync(products, title);
    }

    public async Task<IEnumerable<Report>> GetAllReportsAsync()
    {
        return await _context.Reports
            .OrderByDescending(r => r.GeneratedAt)
            .ToListAsync();
    }

    public async Task<Report> GetReportByIdAsync(int id)
    {
        return await _context.Reports.FindAsync(id);
    }

    public async Task<bool> DeleteReportAsync(int id)
    {
        var report = await _context.Reports.FindAsync(id);
        if (report == null) return false;

        _context.Reports.Remove(report);
        await _context.SaveChangesAsync();
        return true;
    }

    private string SerializeProductsWithQualityToJson(List<FoodProduct> products)
    {
        // Сортируем продукты по убыванию качества
        var productDtos = products
            .Select(p => new ProductQualityDto
            {
                Id = p.Id,
                Name = p.Name,
                ProductType = p.ProductType,
                DaysUntilBad = p.DaysUntilBad,
                MaxLifeDays = p.MaxLifeDays,
                Quality = p.GetQuality(),
                QualityFormatted = $"{p.GetQuality():F2}%",
                Properties = GetProductProperties(p),
                CreatedAt = p.CreatedAt
            })
            .OrderByDescending(p => p.Quality)
            .ToList();

        return JsonSerializer.Serialize(new
        {
            Products = productDtos,
            TotalProducts = products.Count,
            GeneratedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    private Dictionary<string, object> GetProductProperties(FoodProduct product)
    {
        var properties = new Dictionary<string, object>();

        switch (product)
        {
            case Vegetable v:
                properties.Add("NeedToCook", v.NeedToCook);
                properties.Add("IsHard", v.IsHard);
                break;
            case Fruit f:
                properties.Add("IsPopular", f.IsPopular);
                properties.Add("IsExotic", f.IsExotic);
                break;
            case Meat m:
                properties.Add("IsRed", m.IsRed);
                properties.Add("WithBones", m.WithBones);
                break;
            case Backery b:
                properties.Add("IsSweet", b.IsSweet);
                properties.Add("IsBread", b.IsBread);
                break;
        }

        return properties;
    }
}

// DTO для хранения продуктов с качеством
public class ProductQualityDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string ProductType { get; set; }
    public int DaysUntilBad { get; set; }
    public int MaxLifeDays { get; set; }
    public double Quality { get; set; }
    public string QualityFormatted { get; set; }
    public Dictionary<string, object> Properties { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}