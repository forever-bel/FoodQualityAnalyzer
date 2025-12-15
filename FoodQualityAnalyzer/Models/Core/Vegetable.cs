using System.ComponentModel.DataAnnotations.Schema;

namespace FoodQualityAnalyzer.Models.Core;

[Table("Vegetables")]
public class Vegetable : FoodProduct
{
    [Column("NeedToCook")]
    public bool NeedToCook { get; set; }

    [Column("IsHard")]
    public bool IsHard { get; set; }

    public Vegetable(string name, int daysUntilBad, int maxLifeDays, bool needToCook, bool isHard)
        : base(name, daysUntilBad, maxLifeDays, nameof(Vegetable))
    {
        NeedToCook = needToCook;
        IsHard = isHard;
    }

    public Vegetable() : base("", 0, 0, "") { } // Пустой конструктор для EF

    public override double GetQuality()
    {
        if (DaysUntilBad <= 0 || MaxLifeDays <= 0) return 0;

        var quality = DaysUntilBad / (double)MaxLifeDays * 100;
        if (IsHard) quality = Math.Min(quality * 1.05, 100);

        return Math.Round(quality, 2);
    }

    public void UpdateCharacteristics(bool needToCook, bool isHard)
    {
        NeedToCook = needToCook;
        IsHard = isHard;
        UpdatedAt = DateTime.UtcNow;
    }
}