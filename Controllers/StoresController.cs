using InStoreAdminPortal.Models.Stores;
using InStoreAdminPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InStoreAdminPortal.Controllers;

[Authorize]
public class StoresController : Controller
{
    private readonly IStoresApiClient _storesApi;
    private readonly ICommunitiesApiClient _communitiesApi;

    public StoresController(IStoresApiClient storesApi, ICommunitiesApiClient communitiesApi)
    {
        _storesApi = storesApi;
        _communitiesApi = communitiesApi;
    }

    public async Task<IActionResult> Index(long? communityId)
    {
        var communities = await _communitiesApi.GetCommunitiesAsync();
        ViewBag.Communities = new SelectList(communities.Data ?? new List<Models.Communities.Community>(), "Id", "Name", communityId);

        if (communityId is null)
        {
            return View(new List<Store>());
        }

        var result = await _storesApi.GetStoresByCommunityAsync(communityId.Value);
        if (!result.Success) TempData["ErrorMessage"] = result.ErrorSummary;

        ViewBag.CommunityId = communityId;
        return View(result.Data ?? new List<Store>());
    }

    [HttpGet]
    public async Task<IActionResult> Create(long? communityId)
    {
        await PopulateDropdownsAsync(communityId);
        return View(new CreateStoreRequest { CommunityId = communityId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateStoreRequest model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model.CommunityId);
            return View(model);
        }

        var result = await _storesApi.CreateStoreAsync(model);
        if (!result.Success || result.Data is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            await PopulateDropdownsAsync(model.CommunityId);
            return View(model);
        }

        // Credentials are only ever returned once — show them on a dedicated page.
        return View("Created", result.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(long storeId, long communityId)
    {
        var result = await _storesApi.ResetPasswordAsync(storeId);
        TempData[result.Success ? "StatusMessage" : "ErrorMessage"] =
            result.Success ? "Password reset — new credentials were sent to the store's registered contact." : result.ErrorSummary;
        return RedirectToAction(nameof(Index), new { communityId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(long storeId, long communityId, bool @lock)
    {
        var result = await _storesApi.LockUnlockAsync(storeId, @lock);
        TempData[result.Success ? "StatusMessage" : "ErrorMessage"] =
            result.Success ? $"Store {(@lock ? "locked" : "unlocked")}." : result.ErrorSummary;
        return RedirectToAction(nameof(Index), new { communityId });
    }

    private async Task PopulateDropdownsAsync(long? communityId)
    {
        var communities = await _communitiesApi.GetCommunitiesAsync();
        ViewBag.Communities = new SelectList(communities.Data ?? new List<Models.Communities.Community>(), "Id", "Name", communityId);

        var categories = await _storesApi.GetCategoriesAsync();
        ViewBag.Categories = new SelectList(categories.Data ?? new List<StoreCategory>(), "Id", "Name");

        ViewBag.StoreTypes = new SelectList(StoreTypes.All);
    }
}
