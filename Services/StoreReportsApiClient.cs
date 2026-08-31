using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Models.StoreOps;
using InStoreAdminPortal.Services.Http;

namespace InStoreAdminPortal.Services;

public interface IStoreReportsApiClient
{
    Task<ApiResponse<IReadOnlyList<DailySalesRow>>> GetDailySalesAsync(DateOnly? from, DateOnly? to, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<BestSellerRow>>> GetBestSellersAsync(int top, CancellationToken ct = default);
}

public class StoreReportsApiClient : ApiClientBase, IStoreReportsApiClient
{
    public StoreReportsApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<IReadOnlyList<DailySalesRow>>> GetDailySalesAsync(DateOnly? from, DateOnly? to, CancellationToken ct = default)
    {
        var parts = new List<string>();
        if (from.HasValue) parts.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) parts.Add($"to={to.Value:yyyy-MM-dd}");
        var query = parts.Count == 0 ? string.Empty : "?" + string.Join("&", parts);
        return GetAsync<IReadOnlyList<DailySalesRow>>($"/api/store/reports/daily-sales{query}", ct);
    }

    public Task<ApiResponse<IReadOnlyList<BestSellerRow>>> GetBestSellersAsync(int top, CancellationToken ct = default)
        => GetAsync<IReadOnlyList<BestSellerRow>>($"/api/store/reports/best-sellers?top={top}", ct);
}
