using InStoreAdminPortal.Models.StoreOps;
using InStoreAdminPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InStoreAdminPortal.Controllers;

[Authorize]
public class MenuController : Controller
{
    private readonly IMenuApiClient _menuApi;

    public MenuController(IMenuApiClient menuApi)
    {
        _menuApi = menuApi;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _menuApi.GetMenuItemsAsync();
        if (!result.Success) TempData["ErrorMessage"] = result.ErrorSummary;
        return View(result.Data ?? new List<MenuItem>());
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateMenuItemRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMenuItemRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _menuApi.CreateMenuItemAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            return View(model);
        }

        TempData["StatusMessage"] = $"Menu item \"{model.Name}\" added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult CreateAddon(long? menuItemId) => View(new CreateAddonRequest { MenuItemId = menuItemId ?? 0 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAddon(CreateAddonRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _menuApi.CreateAddonAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            return View(model);
        }

        TempData["StatusMessage"] = $"Addon \"{model.Name}\" added.";
        return RedirectToAction(nameof(Index));
    }
}
