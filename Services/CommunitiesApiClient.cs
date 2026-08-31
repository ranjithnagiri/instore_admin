using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Models.Communities;
using InStoreAdminPortal.Services.Http;

namespace InStoreAdminPortal.Services;

public interface ICommunitiesApiClient
{
    Task<ApiResponse<long>> CreateCommunityAsync(CreateCommunityRequest request, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<Community>>> GetCommunitiesAsync(CancellationToken ct = default);
    Task<ApiResponse<Community>> GetCommunityAsync(long id, CancellationToken ct = default);
    Task<ApiResponse<object>> SetStatusAsync(long id, string status, CancellationToken ct = default);

    Task<ApiResponse<long>> CreateBlockAsync(CreateBlockRequest request, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<Block>>> GetBlocksAsync(long communityId, CancellationToken ct = default);

    Task<ApiResponse<long>> CreateFlatAsync(CreateFlatRequest request, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<Flat>>> GetFlatsAsync(long blockId, CancellationToken ct = default);
}

public class CommunitiesApiClient : ApiClientBase, ICommunitiesApiClient
{
    public CommunitiesApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<long>> CreateCommunityAsync(CreateCommunityRequest request, CancellationToken ct = default)
        => PostAsync<CreateCommunityRequest, long>("/api/admin/communities", request, ct);

    public Task<ApiResponse<IReadOnlyList<Community>>> GetCommunitiesAsync(CancellationToken ct = default)
        => GetAsync<IReadOnlyList<Community>>("/api/admin/communities", ct);

    public Task<ApiResponse<Community>> GetCommunityAsync(long id, CancellationToken ct = default)
        => GetAsync<Community>($"/api/admin/communities/{id}", ct);

    // The API expects a bare JSON string body for the new status, e.g. "active".
    public Task<ApiResponse<object>> SetStatusAsync(long id, string status, CancellationToken ct = default)
        => PatchAsync<string, object>($"/api/admin/communities/{id}/status", status, ct);

    public Task<ApiResponse<long>> CreateBlockAsync(CreateBlockRequest request, CancellationToken ct = default)
        => PostAsync<CreateBlockRequest, long>("/api/admin/communities/blocks", request, ct);

    public Task<ApiResponse<IReadOnlyList<Block>>> GetBlocksAsync(long communityId, CancellationToken ct = default)
        => GetAsync<IReadOnlyList<Block>>($"/api/admin/communities/{communityId}/blocks", ct);

    public Task<ApiResponse<long>> CreateFlatAsync(CreateFlatRequest request, CancellationToken ct = default)
        => PostAsync<CreateFlatRequest, long>("/api/admin/communities/flats", request, ct);

    public Task<ApiResponse<IReadOnlyList<Flat>>> GetFlatsAsync(long blockId, CancellationToken ct = default)
        => GetAsync<IReadOnlyList<Flat>>($"/api/admin/communities/blocks/{blockId}/flats", ct);
}
