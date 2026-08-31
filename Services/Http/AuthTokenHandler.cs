using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using InStoreAdminPortal.Models.Auth;
using InStoreAdminPortal.Models.Common;

namespace InStoreAdminPortal.Services.Http;

/// <summary>
/// Attaches "Authorization: Bearer {accessToken}" to every outgoing request to the
/// InStore API. If the API responds 401, it makes one attempt to refresh the token
/// via /api/auth/refresh (using a handler-less client to avoid recursion) and retries
/// the original request exactly once.
/// </summary>
public class AuthTokenHandler : DelegatingHandler
{
    private readonly ISessionTokenStore _tokenStore;
    private readonly IHttpClientFactory _httpClientFactory;

    public const string RawClientName = "InStoreApiRaw";

    public AuthTokenHandler(ISessionTokenStore tokenStore, IHttpClientFactory httpClientFactory)
    {
        _tokenStore = tokenStore;
        _httpClientFactory = httpClientFactory;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        AttachToken(request);

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.Unauthorized || string.IsNullOrEmpty(_tokenStore.RefreshToken))
        {
            return response;
        }

        // Attempt a single silent refresh, then retry the original request once.
        var refreshed = await TryRefreshAsync(cancellationToken);
        if (!refreshed)
        {
            return response;
        }

        response.Dispose();

        var retryRequest = await CloneRequestAsync(request);
        AttachToken(retryRequest);
        return await base.SendAsync(retryRequest, cancellationToken);
    }

    private void AttachToken(HttpRequestMessage request)
    {
        var token = _tokenStore.AccessToken;
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    private async Task<bool> TryRefreshAsync(CancellationToken cancellationToken)
    {
        try
        {
            var rawClient = _httpClientFactory.CreateClient(RawClientName);
            var payload = new RefreshTokenRequest { RefreshToken = _tokenStore.RefreshToken! };

            using var response = await rawClient.PostAsJsonAsync("/api/auth/refresh", payload, ApiJsonOptions.Default, cancellationToken);
            if (!response.IsSuccessStatusCode) return false;

            var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var result = await JsonSerializer.DeserializeAsync<ApiResponse<AuthResultResponse>>(stream, ApiJsonOptions.Default, cancellationToken);

            if (result?.Success != true || result.Data?.AccessToken is null) return false;

            _tokenStore.SetTokens(result.Data.AccessToken, result.Data.RefreshToken);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static async Task<HttpRequestMessage> CloneRequestAsync(HttpRequestMessage original)
    {
        var clone = new HttpRequestMessage(original.Method, original.RequestUri);

        if (original.Content is not null)
        {
            var bytes = await original.Content.ReadAsByteArrayAsync();
            clone.Content = new ByteArrayContent(bytes);
            foreach (var header in original.Content.Headers)
            {
                clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        foreach (var header in original.Headers)
        {
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        return clone;
    }
}
