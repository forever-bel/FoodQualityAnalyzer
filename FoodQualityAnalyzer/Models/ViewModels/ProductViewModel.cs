using System.ComponentModel.DataAnnotations;

namespace FoodQualityAnalyzer.ViewModels;

public class ProductViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string ProductType { get; set; }
    public int DaysUntilBad { get; set; }
    public int MaxLifeDays { get; set; }
    public double Quality { get; set; }
    public bool IsSelected { get; set; }
}

public class CreateProductViewModel
{
    [Required(ErrorMessage = "Введите название продукта")]
    [Display(Name = "Название продукта")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Выберите тип продукта")]
    [Display(Name = "Тип продукта")]
    public string SelectedProductType { get; set; }

    [Required(ErrorMessage = "Введите максимальный срок годности")]
    [Range(1, 365, ErrorMessage = "Максимальный срок должен быть от 1 до 365 дней")]
    [Display(Name = "Максимальный срок годности (дней)")]
    public int MaxLifeDays { get; set; }

    [Required(ErrorMessage = "Введите оставшийся срок годности")]
    [Range(0, 365, ErrorMessage = "Оставшийся срок должен быть от 0 до 365 дней")]
    [Display(Name = "Оставшийся срок годности (дней)")]
    public int DaysUntilBad { get; set; }

    // Vegetable properties
    public bool NeedToCook { get; set; }
    public bool IsHard { get; set; }

    // Fruit properties
    public bool IsPopular { get; set; }
    public bool IsExotic { get; set; }

    // Meat properties
    public bool IsRed { get; set; }
    public bool WithBones { get; set; }

    // Backery properties
    public bool IsSweet { get; set; }
    public bool IsBread { get; set; }

    public List<string> ProductTypes { get; set; } = new();
}

public class ChartViewModel
{
    public List<Models.Core.FoodProduct> Products { get; set; }
    public List<string> Labels { get; set; }
    public List<double> Values { get; set; }
}

public class ReportViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string GeneratedAt { get; set; }
    public int ProductCount { get; set; }
    public string MaxQuality { get; set; }
    public string MinQuality { get; set; }
    public string AverageQuality { get; set; }
}