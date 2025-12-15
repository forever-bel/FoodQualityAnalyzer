using System.ComponentModel.DataAnnotations.Schema;

namespace FoodQualityAnalyzer.Models.Core;

[Table("Meats")]
public class Meat : FoodProduct
{
    [Column("IsRed")]
    public bool IsRed { get; set; }

    [Column("WithBones")]
    public bool WithBones { get; set; }

    public Meat(string name, int daysUntilBad, int maxLifeDays, bool isRed, bool withBones)
        : base(name, daysUntilBad, maxLifeDays, nameof(Meat))
    {
        IsRed = isRed;
        WithBones = withBones;
    }

    public Meat() : base("", 0, 0, "") { }

    public override double GetQuality()
    {
        if (DaysUntilBad <= 0 || MaxLifeDays <= 0) return 0;

        var quality = DaysUntilBad / (double)MaxLifeDays * 100;
        if (quality <= 10) return 0;

        if (IsRed) quality *= 0.95;

        return Math.Round(quality, 2);
    }

    public void UpdateCharacteristics(bool isRed, bool withBones)
    {
        IsRed = isRed;
        WithBones = withBones;
        UpdatedAt = DateTime.UtcNow;
    }
}