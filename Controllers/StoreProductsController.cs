using InStoreAdminPortal.Models.StoreOps;
using InStoreAdminPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InStoreAdminPortal.Controllers;

[Authorize]
public class StoreProductsController : Controller
{
    private readonly IStoreProductsApiClient _productsApi;

    public StoreProductsController(IStoreProductsApiClient productsApi)
    {
        _productsApi = productsApi;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _productsApi.GetProductsAsync();
        if (!result.Success) TempData["ErrorMessage"] = result.ErrorSummary;
        return View(result.Data ?? new List<Product>());
    }

    [HttpGet]
    public IActionResult Create() => View("Upsert", new UpsertProductRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UpsertProductRequest model)
    {
        if (!ModelState.IsValid) return View("Upsert", model);

        var result = await _productsApi.UpsertProductAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            return View("Upsert", model);
        }

        TempData["StatusMessage"] = $"Product \"{model.Name}\" saved (Id {result.Data}).";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(long productId, string? name, double mrp, double sellingPrice)
    {
        // Lightweight edit entry point: the list view passes the row's current values
        // in the querystring since there's no GET-by-id endpoint for a single product.
        return View("Upsert", new UpsertProductRequest
        {
            ProductId = productId,
            Name = name ?? string.Empty,
            Mrp = mrp,
            SellingPrice = sellingPrice
        });
    }

    [HttpGet]
    public IActionResult UpdateStock(long productId, string? name) => View(new UpdateStockRequest { ProductId = productId });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStock(UpdateStockRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _productsApi.UpdateStockAsync(model);
        TempData[result.Success ? "StatusMessage" : "ErrorMessage"] =
            result.Success ? $"Stock updated for product {model.ProductId}." : result.ErrorSummary;
        return RedirectToAction(nameof(Index));
    }
}
