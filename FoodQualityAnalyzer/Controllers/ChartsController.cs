using FoodQualityAnalyzer.Models.Data;
using FoodQualityAnalyzer.Services;
using FoodQualityAnalyzer.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FoodQualityAnalyzer.Controllers;

public class ChartsController : Controller
{
    private readonly ProductService _productService;
    private readonly ReportService _reportService;

    public ChartsController(ProductService productService, ReportService reportService)
    {
        _productService = productService;
        _reportService = reportService;
    }

    [HttpPost]
    public async Task<IActionResult> Index(string selectedProducts)
    {
        if (string.IsNullOrEmpty(selectedProducts))
            return RedirectToAction("Index", "Home");

        var productIds = selectedProducts.Split(',').Select(int.Parse).ToList();
        var allProducts = await _productService.GetAllProductsAsync();
        var selected = allProducts.Where(p => productIds.Contains(p.Id)).ToList();

        var viewModel = new ChartViewModel
        {
            Products = selected,
            Labels = selected.Select(p => p.Name).ToList(),
            Values = selected.Select(p => p.GetQuality()).ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> SaveReport(string title, string selectedProducts)
    {
        if (string.IsNullOrEmpty(selectedProducts))
            return Json(new { success = false, message = "Выберите продукты" });

        try
        {
            var productIds = selectedProducts.Split(',').Select(int.Parse).ToList();
            var allProducts = await _productService.GetAllProductsAsync();
            var selected = allProducts.Where(p => productIds.Contains(p.Id)).ToList();

            var report = await _reportService.GenerateReportAsync(selected,
                title ?? $"Отчет диаграммы от {DateTime.Now:dd.MM.yyyy HH:mm}");

            return Json(new { success = true, reportId = report.Id });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
}