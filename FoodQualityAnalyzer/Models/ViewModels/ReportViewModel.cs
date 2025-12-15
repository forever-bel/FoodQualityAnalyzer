namespace FoodQualityAnalyzer.Models.ViewModels;

public class ReportViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string GeneratedAt { get; set; }
    public int ProductCount { get; set; }
    public double MaxQuality { get; set; }
    public double MinQuality { get; set; }
    public double AverageQuality { get; set; }
    public double MedianQuality { get; set; }
    public string ReportData { get; set; }


    public string ProductsSummary { get; set; }
}

public class QualityStatistics
{
    public double MaxQuality { get; set; }
    public double MinQuality { get; set; }
    public double AverageQuality { get; set; }
    public double MedianQuality { get; set; }
    public int TotalProducts { get; set; }
}