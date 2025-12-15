namespace FoodQualityAnalyzer.Models.Core;

public interface IStatistic
{
    double MaxQuality(IEnumerable<FoodProduct> products);
    double MinQuality(IEnumerable<FoodProduct> products);
    double AverageQuality(IEnumerable<FoodProduct> products);
    double MedianQuality(IEnumerable<FoodProduct> products);
}