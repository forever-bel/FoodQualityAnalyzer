using FoodQualityAnalyzer.Services;
using Microsoft.AspNetCore.Mvc;

namespace FoodQualityAnalyzer.Controllers;

public class ReportsController : Controller
{
    private readonly ReportService _reportService;

    public ReportsController(ReportService reportService)
    {
        _reportService = reportService;
    }

    public async Task<IActionResult> Index()
    {
        var reports = await _reportService.GetAllReportsAsync();
        return View(reports);
    }

    public async Task<IActionResult> Details(int id)
    {
        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null)
            return NotFound();

        return View(report);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _reportService.DeleteReportAsync(id);
        if (success)
            return RedirectToAction("Index");

        return NotFound();
    }
}