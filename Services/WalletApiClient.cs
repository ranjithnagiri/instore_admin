using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Models.Wallet;
using InStoreAdminPortal.Services.Http;

namespace InStoreAdminPortal.Services;

public interface IWalletApiClient
{
    Task<ApiResponse<object>> AdjustAsync(ManualWalletAdjustmentRequest request, CancellationToken ct = default);
}

public class WalletApiClient : ApiClientBase, IWalletApiClient
{
    public WalletApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<object>> AdjustAsync(ManualWalletAdjustmentRequest request, CancellationToken ct = default)
        => PostAsync<ManualWalletAdjustmentRequest, object>("/api/admin/wallet/adjust", request, ct);
}
