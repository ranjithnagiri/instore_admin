using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Models.Stores;
using InStoreAdminPortal.Services.Http;

namespace InStoreAdminPortal.Services;

public interface IStoresApiClient
{
    Task<ApiResponse<CreateStoreResponse>> CreateStoreAsync(CreateStoreRequest request, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<Store>>> GetStoresByCommunityAsync(long communityId, CancellationToken ct = default);
    Task<ApiResponse<object>> ResetPasswordAsync(long storeId, CancellationToken ct = default);
    Task<ApiResponse<object>> LockUnlockAsync(long storeId, bool @lock, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<StoreCategory>>> GetCategoriesAsync(CancellationToken ct = default);
}

public class StoresApiClient : ApiClientBase, IStoresApiClient
{
    public StoresApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<CreateStoreResponse>> CreateStoreAsync(CreateStoreRequest request, CancellationToken ct = default)
        => PostAsync<CreateStoreRequest, CreateStoreResponse>("/api/admin/stores", request, ct);

    public Task<ApiResponse<IReadOnlyList<Store>>> GetStoresByCommunityAsync(long communityId, CancellationToken ct = default)
        => GetAsync<IReadOnlyList<Store>>($"/api/admin/stores/community/{communityId}", ct);

    public Task<ApiResponse<object>> ResetPasswordAsync(long storeId, CancellationToken ct = default)
        => PostAsync<object>($"/api/admin/stores/{storeId}/reset-password", ct);

    public Task<ApiResponse<object>> LockUnlockAsync(long storeId, bool @lock, CancellationToken ct = default)
        => PostAsync<LockUnlockStoreRequest, object>($"/api/admin/stores/{storeId}/lock", new LockUnlockStoreRequest { Lock = @lock }, ct);

    public Task<ApiResponse<IReadOnlyList<StoreCategory>>> GetCategoriesAsync(CancellationToken ct = default)
        => GetAsync<IReadOnlyList<StoreCategory>>("/api/admin/stores/categories", ct);
}
