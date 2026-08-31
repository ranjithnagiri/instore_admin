using InStoreAdminPortal.Models.Coupons;
using InStoreAdminPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InStoreAdminPortal.Controllers;

[Authorize]
public class CouponsController : Controller
{
    private readonly ICouponsApiClient _couponsApi;
    private readonly ICommunitiesApiClient _communitiesApi;

    public CouponsController(ICouponsApiClient couponsApi, ICommunitiesApiClient communitiesApi)
    {
        _couponsApi = couponsApi;
        _communitiesApi = communitiesApi;
    }

    public async Task<IActionResult> Index(long? communityId, long? storeId)
    {
        var result = await _couponsApi.GetCouponsAsync(communityId, storeId);
        if (!result.Success) TempData["ErrorMessage"] = result.ErrorSummary;

        var communities = await _communitiesApi.GetCommunitiesAsync();
        ViewBag.Communities = new SelectList(communities.Data ?? new List<Models.Communities.Community>(), "Id", "Name", communityId);
        ViewBag.CommunityId = communityId;
        ViewBag.StoreId = storeId;

        return View(result.Data ?? new List<Coupon>());
    }

    [HttpGet]
    public IActionResult Create() => View(BuildFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCouponRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _couponsApi.CreateCouponAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            return View(model);
        }

        TempData["StatusMessage"] = $"Coupon \"{model.Code}\" created.";
        return RedirectToAction(nameof(Index));
    }

    private static CreateCouponRequest BuildFormModel() => new();
}
