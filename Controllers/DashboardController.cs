using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InStoreAdminPortal.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IDashboardApiClient _dashboardApi;

    public DashboardController(IDashboardApiClient dashboardApi)
    {
        _dashboardApi = dashboardApi;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _dashboardApi.GetDashboardAsync();
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorSummary;
        }
        return View(result.Data ?? new List<Models.Dashboard.AdminDashboardRow>());
    }

    public async Task<IActionResult> LowStock(long? communityId)
    {
        var result = await _dashboardApi.GetLowStockAsync(communityId);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorSummary;
        }
        ViewBag.CommunityId = communityId;
        return View(result.Data ?? new List<Models.Dashboard.LowStockRow>());
    }

    public async Task<IActionResult> AuditLogs(string? entityType, long? entityId, int page = 1, int pageSize = 50)
    {
        var result = await _dashboardApi.GetAuditLogsAsync(entityType, entityId, page, pageSize);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorSummary;
        }
        ViewBag.EntityType = entityType;
        ViewBag.EntityId = entityId;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        return View(result.Data ?? new List<Models.Dashboard.AuditLog>());
    }
}
