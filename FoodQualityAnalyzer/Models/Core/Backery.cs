using System.ComponentModel.DataAnnotations.Schema;

namespace FoodQualityAnalyzer.Models.Core;

[Table("Bakeries")]
public class Backery : FoodProduct
{
    [Column("IsSweet")]
    public bool IsSweet { get; set; }

    [Column("IsBread")]
    public bool IsBread { get; set; }

    public Backery(string name, int daysUntilBad, int maxLifeDays, bool isSweet, bool isBread)
        : base(name, daysUntilBad, maxLifeDays, nameof(Backery))
    {
        IsSweet = isSweet;
        IsBread = isBread;
    }

    public Backery() : base("", 0, 0, "") { }

    public override double GetQuality()
    {
        if (DaysUntilBad <= 0 || MaxLifeDays <= 0) return 0;

        var quality = DaysUntilBad / (double)MaxLifeDays * 100;
        return Math.Round(quality, 2);
    }

    public void UpdateCharacteristics(bool isSweet, bool isBread)
    {
        IsSweet = isSweet;
        IsBread = isBread;
        UpdatedAt = DateTime.UtcNow;
    }
}