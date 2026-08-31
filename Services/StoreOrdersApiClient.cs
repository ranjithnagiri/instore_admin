using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Models.StoreOps;
using InStoreAdminPortal.Services.Http;

namespace InStoreAdminPortal.Services;

public interface IStoreOrdersApiClient
{
    Task<ApiResponse<IReadOnlyList<StoreOrderQueueRow>>> GetQueueAsync(CancellationToken ct = default);
    Task<ApiResponse<object>> AcceptAsync(long orderId, CancellationToken ct = default);
    Task<ApiResponse<object>> RejectAsync(long orderId, RejectOrderRequest request, CancellationToken ct = default);
    Task<ApiResponse<object>> ProposeSubstitutionAsync(ProposeSubstitutionRequest request, CancellationToken ct = default);
    Task<ApiResponse<object>> PackAsync(long orderId, CancellationToken ct = default);
    Task<ApiResponse<object>> DispatchAsync(long orderId, CancellationToken ct = default);
    Task<ApiResponse<object>> DeliverAsync(long orderId, MarkDeliveredRequest request, CancellationToken ct = default);
}

public class StoreOrdersApiClient : ApiClientBase, IStoreOrdersApiClient
{
    public StoreOrdersApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<IReadOnlyList<StoreOrderQueueRow>>> GetQueueAsync(CancellationToken ct = default)
        => GetAsync<IReadOnlyList<StoreOrderQueueRow>>("/api/store/orders/queue", ct);

    public Task<ApiResponse<object>> AcceptAsync(long orderId, CancellationToken ct = default)
        => PostAsync<object>($"/api/store/orders/{orderId}/accept", ct);

    public Task<ApiResponse<object>> RejectAsync(long orderId, RejectOrderRequest request, CancellationToken ct = default)
        => PostAsync<RejectOrderRequest, object>($"/api/store/orders/{orderId}/reject", request, ct);

    public Task<ApiResponse<object>> ProposeSubstitutionAsync(ProposeSubstitutionRequest request, CancellationToken ct = default)
        => PostAsync<ProposeSubstitutionRequest, object>("/api/store/orders/substitution/propose", request, ct);

    public Task<ApiResponse<object>> PackAsync(long orderId, CancellationToken ct = default)
        => PostAsync<object>($"/api/store/orders/{orderId}/pack", ct);

    public Task<ApiResponse<object>> DispatchAsync(long orderId, CancellationToken ct = default)
        => PostAsync<object>($"/api/store/orders/{orderId}/dispatch", ct);

    public Task<ApiResponse<object>> DeliverAsync(long orderId, MarkDeliveredRequest request, CancellationToken ct = default)
        => PostAsync<MarkDeliveredRequest, object>($"/api/store/orders/{orderId}/deliver", request, ct);
}
