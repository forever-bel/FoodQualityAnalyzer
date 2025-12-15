namespace FoodQualityAnalyzer.Models.Core;

public interface IShrinkable
{
    void Remove(FoodProduct product);
    void Remove(int id);
    void Remove();
}