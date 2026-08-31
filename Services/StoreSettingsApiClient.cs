using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Models.StoreOps;
using InStoreAdminPortal.Services.Http;
using StoreEntity = InStoreAdminPortal.Models.Stores.Store;

namespace InStoreAdminPortal.Services;

public interface IStoreSettingsApiClient
{
    Task<ApiResponse<StoreEntity>> GetMeAsync(CancellationToken ct = default);
    Task<ApiResponse<object>> SetOpenCloseAsync(SetOpenCloseRequest request, CancellationToken ct = default);
}

public class StoreSettingsApiClient : ApiClientBase, IStoreSettingsApiClient
{
    public StoreSettingsApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<StoreEntity>> GetMeAsync(CancellationToken ct = default)
        => GetAsync<StoreEntity>("/api/store/settings/me", ct);

    public Task<ApiResponse<object>> SetOpenCloseAsync(SetOpenCloseRequest request, CancellationToken ct = default)
        => PatchAsync<SetOpenCloseRequest, object>("/api/store/settings/open-close", request, ct);
}
