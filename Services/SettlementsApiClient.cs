using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Models.Settlements;
using InStoreAdminPortal.Services.Http;

namespace InStoreAdminPortal.Services;

public interface ISettlementsApiClient
{
    Task<ApiResponse<long>> ApproveAsync(ApproveSettlementRequest request, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<SettlementSummaryRow>>> GetSettlementsAsync(long? storeId, CancellationToken ct = default);
}

public class SettlementsApiClient : ApiClientBase, ISettlementsApiClient
{
    public SettlementsApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<long>> ApproveAsync(ApproveSettlementRequest request, CancellationToken ct = default)
        => PostAsync<ApproveSettlementRequest, long>("/api/admin/settlements/approve", request, ct);

    public Task<ApiResponse<IReadOnlyList<SettlementSummaryRow>>> GetSettlementsAsync(long? storeId, CancellationToken ct = default)
    {
        var query = storeId.HasValue ? $"?storeId={storeId.Value}" : string.Empty;
        return GetAsync<IReadOnlyList<SettlementSummaryRow>>($"/api/admin/settlements{query}", ct);
    }
}
