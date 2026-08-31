using InStoreAdminPortal.Models.Wallet;
using InStoreAdminPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InStoreAdminPortal.Controllers;

[Authorize]
public class WalletController : Controller
{
    private readonly IWalletApiClient _walletApi;

    public WalletController(IWalletApiClient walletApi)
    {
        _walletApi = walletApi;
    }

    [HttpGet]
    public IActionResult Adjust() => View(new ManualWalletAdjustmentRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adjust(ManualWalletAdjustmentRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _walletApi.AdjustAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            return View(model);
        }

        TempData["StatusMessage"] = $"Wallet adjustment of {model.Amount:0.00} posted for resident {model.ResidentId}.";
        return View(new ManualWalletAdjustmentRequest());
    }
}
