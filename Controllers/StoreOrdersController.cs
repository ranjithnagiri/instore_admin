using InStoreAdminPortal.Models.StoreOps;
using InStoreAdminPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InStoreAdminPortal.Controllers;

[Authorize]
public class StoreOrdersController : Controller
{
    private readonly IStoreOrdersApiClient _ordersApi;

    public StoreOrdersController(IStoreOrdersApiClient ordersApi)
    {
        _ordersApi = ordersApi;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _ordersApi.GetQueueAsync();
        if (!result.Success) TempData["ErrorMessage"] = result.ErrorSummary;
        return View(result.Data ?? new List<StoreOrderQueueRow>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(long orderId)
    {
        var result = await _ordersApi.AcceptAsync(orderId);
        TempData[result.Success ? "StatusMessage" : "ErrorMessage"] =
            result.Success ? $"Order #{orderId} accepted." : result.ErrorSummary;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(long orderId, string? reason)
    {
        var result = await _ordersApi.RejectAsync(orderId, new RejectOrderRequest { Reason = reason });
        TempData[result.Success ? "StatusMessage" : "ErrorMessage"] =
            result.Success ? $"Order #{orderId} rejected." : result.ErrorSummary;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pack(long orderId)
    {
        var result = await _ordersApi.PackAsync(orderId);
        TempData[result.Success ? "StatusMessage" : "ErrorMessage"] =
            result.Success ? $"Order #{orderId} marked as packed." : result.ErrorSummary;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Dispatch(long orderId)
    {
        var result = await _ordersApi.DispatchAsync(orderId);
        TempData[result.Success ? "StatusMessage" : "ErrorMessage"] =
            result.Success ? $"Order #{orderId} dispatched." : result.ErrorSummary;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deliver(long orderId, bool otpVerified, double? collectedAmount)
    {
        var result = await _ordersApi.DeliverAsync(orderId, new MarkDeliveredRequest
        {
            OtpVerified = otpVerified,
            CollectedAmount = collectedAmount
        });
        TempData[result.Success ? "StatusMessage" : "ErrorMessage"] =
            result.Success ? $"Order #{orderId} marked delivered." : result.ErrorSummary;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult ProposeSubstitution(long orderItemId) => View(new ProposeSubstitutionRequest { OrderItemId = orderItemId });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProposeSubstitution(ProposeSubstitutionRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _ordersApi.ProposeSubstitutionAsync(model);
        TempData[result.Success ? "StatusMessage" : "ErrorMessage"] =
            result.Success ? "Substitution proposed to the resident." : result.ErrorSummary;
        return RedirectToAction(nameof(Index));
    }
}
