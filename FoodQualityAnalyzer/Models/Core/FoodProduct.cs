using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodQualityAnalyzer.Models.Core;

[Table("FoodProducts")]
public abstract class FoodProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [Required]
    [Range(0, 365)]
    [Column("DaysUntilBad")]
    public int DaysUntilBad { get; set; }

    [Required]
    [Range(1, 365)]
    [Column("MaxLifeDaysValue")]
    public int MaxLifeDays { get; set; }

    [Required]
    [MaxLength(50)]
    public string ProductType { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    [Required]
    public bool IsActive { get; set; } = true;

    protected FoodProduct(string name, int daysUntilBad, int maxLifeDays, string productType)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        DaysUntilBad = daysUntilBad >= 0 ? daysUntilBad : 0;
        MaxLifeDays = maxLifeDays > 0 ? maxLifeDays : 1;
        ProductType = productType;
    }

    public void UpdateDaysUntilBad(int days)
    {
        if (days < 0) throw new ArgumentException("Days cannot be negative");
        DaysUntilBad = days;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reactivate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public abstract double GetQuality();
}