using InStoreAdminPortal.Models.Settlements;
using InStoreAdminPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InStoreAdminPortal.Controllers;

[Authorize]
public class SettlementsController : Controller
{
    private readonly ISettlementsApiClient _settlementsApi;

    public SettlementsController(ISettlementsApiClient settlementsApi)
    {
        _settlementsApi = settlementsApi;
    }

    public async Task<IActionResult> Index(long? storeId)
    {
        var result = await _settlementsApi.GetSettlementsAsync(storeId);
        if (!result.Success) TempData["ErrorMessage"] = result.ErrorSummary;

        ViewBag.StoreId = storeId;
        return View(result.Data ?? new List<SettlementSummaryRow>());
    }

    [HttpGet]
    public IActionResult Approve(long? storeId) => View(new ApproveSettlementRequest { StoreId = storeId ?? 0 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(ApproveSettlementRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _settlementsApi.ApproveAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            return View(model);
        }

        TempData["StatusMessage"] = $"Settlement approved for store {model.StoreId} (Settlement Id {result.Data}).";
        return RedirectToAction(nameof(Index), new { storeId = model.StoreId });
    }
}
