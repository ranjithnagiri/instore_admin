using InStoreAdminPortal.Models.StoreOps;
using InStoreAdminPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InStoreAdminPortal.Controllers;

[Authorize]
public class StoreSettingsController : Controller
{
    private readonly IStoreSettingsApiClient _settingsApi;

    public StoreSettingsController(IStoreSettingsApiClient settingsApi)
    {
        _settingsApi = settingsApi;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _settingsApi.GetMeAsync();
        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.ErrorSummary;
            return View(null);
        }
        return View(result.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetOpenClose(bool isOpen, bool isPaused)
    {
        var result = await _settingsApi.SetOpenCloseAsync(new SetOpenCloseRequest { IsOpen = isOpen, IsPaused = isPaused });
        TempData[result.Success ? "StatusMessage" : "ErrorMessage"] =
            result.Success ? "Store status updated." : result.ErrorSummary;
        return RedirectToAction(nameof(Index));
    }
}
