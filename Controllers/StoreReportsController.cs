using InStoreAdminPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InStoreAdminPortal.Controllers;

[Authorize]
public class StoreReportsController : Controller
{
    private readonly IStoreReportsApiClient _reportsApi;

    public StoreReportsController(IStoreReportsApiClient reportsApi)
    {
        _reportsApi = reportsApi;
    }

    public async Task<IActionResult> DailySales(DateOnly? from, DateOnly? to)
    {
        var result = await _reportsApi.GetDailySalesAsync(from, to);
        if (!result.Success) TempData["ErrorMessage"] = result.ErrorSummary;

        ViewBag.From = from;
        ViewBag.To = to;
        return View(result.Data ?? new List<Models.StoreOps.DailySalesRow>());
    }

    public async Task<IActionResult> BestSellers(int top = 10)
    {
        var result = await _reportsApi.GetBestSellersAsync(top);
        if (!result.Success) TempData["ErrorMessage"] = result.ErrorSummary;

        ViewBag.Top = top;
        return View(result.Data ?? new List<Models.StoreOps.BestSellerRow>());
    }
}
