using FoodQualityAnalyzer.Models.Core;
using FoodQualityAnalyzer.Models.Data;
using FoodQualityAnalyzer.Services;
using FoodQualityAnalyzer.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FoodQualityAnalyzer.Controllers;

public class ProductsController : Controller
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProductsAsync();
        return View(products);
    }

    public IActionResult Create()
    {
        var model = new CreateProductViewModel
        {
            ProductTypes = new List<string> { "Овощ", "Фрукт", "Мясо", "Выпечка" }
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductViewModel model)
    {
        if (ModelState.IsValid)
        {
            FoodProduct newProduct = null;

            switch (model.SelectedProductType)
            {
                case "Овощ":
                    newProduct = new Vegetable(model.Name, model.DaysUntilBad,
                        model.MaxLifeDays, model.NeedToCook, model.IsHard);
                    break;
                case "Фрукт":
                    newProduct = new Fruit(model.Name, model.DaysUntilBad,
                        model.MaxLifeDays, model.IsPopular, model.IsExotic);
                    break;
                case "Мясо":
                    newProduct = new Meat(model.Name, model.DaysUntilBad,
                        model.MaxLifeDays, model.IsRed, model.WithBones);
                    break;
                case "Выпечка":
                    newProduct = new Backery(model.Name, model.DaysUntilBad,
                        model.MaxLifeDays, model.IsSweet, model.IsBread);
                    break;
            }

            if (newProduct != null)
            {
                await _productService.AddProductAsync(newProduct);
                return RedirectToAction("Index", "Home");
            }
        }

        model.ProductTypes = new List<string> { "Овощ", "Фрукт", "Мясо", "Выпечка" };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _productService.RemoveProductAsync(id);
        return Json(new { success });
    }
}