using System.ComponentModel.DataAnnotations.Schema;

namespace FoodQualityAnalyzer.Models.Core;

[Table("Fruits")]
public class Fruit : FoodProduct
{
    [Column("IsPopular")]
    public bool IsPopular { get; set; }

    [Column("IsExotic")]
    public bool IsExotic { get; set; }

    public Fruit(string name, int daysUntilBad, int maxLifeDays, bool isPopular, bool isExotic)
        : base(name, daysUntilBad, maxLifeDays, nameof(Fruit))
    {
        IsPopular = isPopular;
        IsExotic = isExotic;
    }

    public Fruit() : base("", 0, 0, "") { }

    public override double GetQuality()
    {
        if (DaysUntilBad <= 0 || MaxLifeDays <= 0) return 0;

        var quality = DaysUntilBad / (double)MaxLifeDays * 100;
        if (IsExotic) quality *= 0.9;
        return Math.Round(quality, 2);
    }

    public void UpdateCharacteristics(bool isPopular, bool isExotic)
    {
        IsPopular = isPopular;
        IsExotic = isExotic;
        UpdatedAt = DateTime.UtcNow;
    }
}