namespace FoodQualityAnalyzer.Models.Core;

public interface ISpreadable
{
    void Add(FoodProduct product);
    void Add(IEnumerable<FoodProduct> products);
}