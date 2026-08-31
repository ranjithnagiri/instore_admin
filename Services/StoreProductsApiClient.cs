using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Models.StoreOps;
using InStoreAdminPortal.Services.Http;

namespace InStoreAdminPortal.Services;

public interface IStoreProductsApiClient
{
    Task<ApiResponse<long>> UpsertProductAsync(UpsertProductRequest request, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<Product>>> GetProductsAsync(CancellationToken ct = default);
    Task<ApiResponse<object>> UpdateStockAsync(UpdateStockRequest request, CancellationToken ct = default);
}

public class StoreProductsApiClient : ApiClientBase, IStoreProductsApiClient
{
    public StoreProductsApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<long>> UpsertProductAsync(UpsertProductRequest request, CancellationToken ct = default)
        => PostAsync<UpsertProductRequest, long>("/api/store/products", request, ct);

    public Task<ApiResponse<IReadOnlyList<Product>>> GetProductsAsync(CancellationToken ct = default)
        => GetAsync<IReadOnlyList<Product>>("/api/store/products", ct);

    public Task<ApiResponse<object>> UpdateStockAsync(UpdateStockRequest request, CancellationToken ct = default)
        => PatchAsync<UpdateStockRequest, object>("/api/store/products/stock", request, ct);
}
