using InStoreAdminPortal.Models.Communities;
using InStoreAdminPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InStoreAdminPortal.Controllers;

[Authorize]
public class CommunitiesController : Controller
{
    private readonly ICommunitiesApiClient _communitiesApi;

    public CommunitiesController(ICommunitiesApiClient communitiesApi)
    {
        _communitiesApi = communitiesApi;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _communitiesApi.GetCommunitiesAsync();
        if (!result.Success) TempData["ErrorMessage"] = result.ErrorSummary;
        return View(result.Data ?? new List<Community>());
    }

    public async Task<IActionResult> Details(long id)
    {
        var communityResult = await _communitiesApi.GetCommunityAsync(id);
        if (!communityResult.Success || communityResult.Data is null)
        {
            TempData["ErrorMessage"] = communityResult.ErrorSummary;
            return RedirectToAction(nameof(Index));
        }

        var blocksResult = await _communitiesApi.GetBlocksAsync(id);
        ViewBag.Blocks = blocksResult.Data ?? new List<Block>();
        if (!blocksResult.Success) TempData["ErrorMessage"] = blocksResult.ErrorSummary;

        return View(communityResult.Data);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateCommunityRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCommunityRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _communitiesApi.CreateCommunityAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            return View(model);
        }

        TempData["StatusMessage"] = $"Community \"{model.Name}\" created (Id {result.Data}).";
        return RedirectToAction(nameof(Details), new { id = result.Data });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(long id, string status)
    {
        var result = await _communitiesApi.SetStatusAsync(id, status);
        TempData[result.Success ? "StatusMessage" : "ErrorMessage"] =
            result.Success ? $"Community status updated to {status}." : result.ErrorSummary;
        return RedirectToAction(nameof(Details), new { id });
    }

    // --- Blocks ---

    [HttpGet]
    public IActionResult CreateBlock(long communityId) => View(new CreateBlockRequest { CommunityId = communityId });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBlock(CreateBlockRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _communitiesApi.CreateBlockAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            return View(model);
        }

        TempData["StatusMessage"] = $"Block \"{model.Name}\" added.";
        return RedirectToAction(nameof(Details), new { id = model.CommunityId });
    }

    public async Task<IActionResult> BlockFlats(long blockId, long communityId)
    {
        var result = await _communitiesApi.GetFlatsAsync(blockId);
        if (!result.Success) TempData["ErrorMessage"] = result.ErrorSummary;

        ViewBag.BlockId = blockId;
        ViewBag.CommunityId = communityId;
        return View(result.Data ?? new List<Flat>());
    }

    // --- Flats ---

    [HttpGet]
    public IActionResult CreateFlat(long blockId, long communityId)
    {
        ViewBag.CommunityId = communityId;
        return View(new CreateFlatRequest { BlockId = blockId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFlat(CreateFlatRequest model, long communityId)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.CommunityId = communityId;
            return View(model);
        }

        var result = await _communitiesApi.CreateFlatAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            ViewBag.CommunityId = communityId;
            return View(model);
        }

        TempData["StatusMessage"] = $"Flat \"{model.FlatNumber}\" added.";
        return RedirectToAction(nameof(BlockFlats), new { blockId = model.BlockId, communityId });
    }
}
