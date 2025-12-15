using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace FoodQualityAnalyzer.Models.Core;

[Table("Reports")]
public class Report
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; }

    [Required]
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

    [Required]
    [Range(0, 100)]
    public double MaxQuality { get; set; }

    [Required]
    [Range(0, 100)]
    public double MinQuality { get; set; }

    [Required]
    [Range(0, 100)]
    public double AverageQuality { get; set; }

    [Required]
    [Range(0, 100)]
    public double MedianQuality { get; set; } // Добавляем обратно медиану

    [Required]
    [Range(0, int.MaxValue)]
    public int ProductCount { get; set; }

    [Required]
    public string ReportData { get; set; } = "{}"; // JSON данные

    // Конструктор по умолчанию (нужен для EF)
    public Report() { }

    public Report(string title, double maxQuality, double minQuality,
                  double averageQuality, double medianQuality,
                  int productCount, string reportData)
    {
        Title = title ?? $"Отчет от {DateTime.Now:dd.MM.yyyy HH:mm}";
        MaxQuality = maxQuality;
        MinQuality = minQuality;
        AverageQuality = averageQuality;
        MedianQuality = medianQuality;
        ProductCount = productCount;
        ReportData = reportData;
        GeneratedAt = DateTime.UtcNow;
    }

    // Метод для получения списка продуктов с качеством
    public List<ProductQualityInfo> GetProductsWithQuality()
    {
        if (string.IsNullOrEmpty(ReportData) || ReportData == "{}")
            return new List<ProductQualityInfo>();

        try
        {
            var jsonDoc = JsonDocument.Parse(ReportData);
            if (jsonDoc.RootElement.TryGetProperty("Products", out var productsArray))
            {
                var result = new List<ProductQualityInfo>();

                foreach (var product in productsArray.EnumerateArray())
                {
                    var info = new ProductQualityInfo();

                    if (product.TryGetProperty("Name", out var nameProperty))
                        info.Name = nameProperty.GetString();

                    if (product.TryGetProperty("QualityFormatted", out var qualityProperty))
                        info.Quality = qualityProperty.GetString();

                    if (product.TryGetProperty("ProductType", out var typeProperty))
                        info.Type = typeProperty.GetString();

                    result.Add(info);
                }

                return result;
            }
        }
        catch
        {
            // В случае ошибки парсинга возвращаем пустой список
        }

        return new List<ProductQualityInfo>();
    }

    // Вспомогательный класс для отображения продуктов
    public class ProductQualityInfo
    {
        public string Name { get; set; }
        public string Quality { get; set; }
        public string Type { get; set; }
    }
}