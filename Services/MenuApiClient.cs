using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Models.StoreOps;
using InStoreAdminPortal.Services.Http;

namespace InStoreAdminPortal.Services;

public interface IMenuApiClient
{
    Task<ApiResponse<long>> CreateMenuItemAsync(CreateMenuItemRequest request, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<MenuItem>>> GetMenuItemsAsync(CancellationToken ct = default);
    Task<ApiResponse<long>> CreateAddonAsync(CreateAddonRequest request, CancellationToken ct = default);
}

public class MenuApiClient : ApiClientBase, IMenuApiClient
{
    public MenuApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<long>> CreateMenuItemAsync(CreateMenuItemRequest request, CancellationToken ct = default)
        => PostAsync<CreateMenuItemRequest, long>("/api/store/menu/items", request, ct);

    public Task<ApiResponse<IReadOnlyList<MenuItem>>> GetMenuItemsAsync(CancellationToken ct = default)
        => GetAsync<IReadOnlyList<MenuItem>>("/api/store/menu/items", ct);

    public Task<ApiResponse<long>> CreateAddonAsync(CreateAddonRequest request, CancellationToken ct = default)
        => PostAsync<CreateAddonRequest, long>("/api/store/menu/addons", request, ct);
}
