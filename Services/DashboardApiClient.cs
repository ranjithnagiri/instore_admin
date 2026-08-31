using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Models.Dashboard;
using InStoreAdminPortal.Services.Http;

namespace InStoreAdminPortal.Services;

public interface IDashboardApiClient
{
    Task<ApiResponse<IReadOnlyList<AdminDashboardRow>>> GetDashboardAsync(CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<LowStockRow>>> GetLowStockAsync(long? communityId, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<AuditLog>>> GetAuditLogsAsync(
        string? entityType, long? entityId, int page, int pageSize, CancellationToken ct = default);
}

public class DashboardApiClient : ApiClientBase, IDashboardApiClient
{
    public DashboardApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<IReadOnlyList<AdminDashboardRow>>> GetDashboardAsync(CancellationToken ct = default)
        => GetAsync<IReadOnlyList<AdminDashboardRow>>("/api/admin/dashboard", ct);

    public Task<ApiResponse<IReadOnlyList<LowStockRow>>> GetLowStockAsync(long? communityId, CancellationToken ct = default)
    {
        var query = communityId.HasValue ? $"?communityId={communityId.Value}" : string.Empty;
        return GetAsync<IReadOnlyList<LowStockRow>>($"/api/admin/low-stock{query}", ct);
    }

    public Task<ApiResponse<IReadOnlyList<AuditLog>>> GetAuditLogsAsync(
        string? entityType, long? entityId, int page, int pageSize, CancellationToken ct = default)
    {
        var parts = new List<string> { $"page={page}", $"pageSize={pageSize}" };
        if (!string.IsNullOrWhiteSpace(entityType)) parts.Add($"entityType={Uri.EscapeDataString(entityType)}");
        if (entityId.HasValue) parts.Add($"entityId={entityId.Value}");

        var query = "?" + string.Join("&", parts);
        return GetAsync<IReadOnlyList<AuditLog>>($"/api/admin/audit-logs{query}", ct);
    }
}
