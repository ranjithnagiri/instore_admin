using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Models.Coupons;
using InStoreAdminPortal.Services.Http;

namespace InStoreAdminPortal.Services;

public interface ICouponsApiClient
{
    Task<ApiResponse<long>> CreateCouponAsync(CreateCouponRequest request, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<Coupon>>> GetCouponsAsync(long? communityId, long? storeId, CancellationToken ct = default);
}

public class CouponsApiClient : ApiClientBase, ICouponsApiClient
{
    public CouponsApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<long>> CreateCouponAsync(CreateCouponRequest request, CancellationToken ct = default)
        => PostAsync<CreateCouponRequest, long>("/api/admin/coupons", request, ct);

    public Task<ApiResponse<IReadOnlyList<Coupon>>> GetCouponsAsync(long? communityId, long? storeId, CancellationToken ct = default)
    {
        var query = BuildQuery(("communityId", communityId?.ToString()), ("storeId", storeId?.ToString()));
        return GetAsync<IReadOnlyList<Coupon>>($"/api/admin/coupons{query}", ct);
    }

    private static string BuildQuery(params (string Key, string? Value)[] pairs)
    {
        var parts = pairs.Where(p => !string.IsNullOrEmpty(p.Value))
                          .Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value!)}")
                          .ToList();
        return parts.Count == 0 ? string.Empty : "?" + string.Join("&", parts);
    }
}
