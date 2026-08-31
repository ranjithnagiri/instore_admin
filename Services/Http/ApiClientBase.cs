using System.Net.Http.Json;
using InStoreAdminPortal.Models.Common;

namespace InStoreAdminPortal.Services.Http;

public abstract class ApiClientBase
{
    protected readonly HttpClient Http;

    protected ApiClientBase(HttpClient http)
    {
        Http = http;
    }

    protected async Task<ApiResponse<T>> GetAsync<T>(string url, CancellationToken ct = default)
        => await SendAsync<T>(new HttpRequestMessage(HttpMethod.Get, url), ct);

    protected async Task<ApiResponse<TResp>> PostAsync<TReq, TResp>(string url, TReq body, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(body, options: ApiJsonOptions.Default)
        };
        return await SendAsync<TResp>(request, ct);
    }

    protected async Task<ApiResponse<TResp>> PostAsync<TResp>(string url, CancellationToken ct = default)
        => await SendAsync<TResp>(new HttpRequestMessage(HttpMethod.Post, url), ct);

    protected async Task<ApiResponse<TResp>> PatchAsync<TReq, TResp>(string url, TReq body, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, url)
        {
            Content = JsonContent.Create(body, options: ApiJsonOptions.Default)
        };
        return await SendAsync<TResp>(request, ct);
    }

    private async Task<ApiResponse<T>> SendAsync<T>(HttpRequestMessage request, CancellationToken ct)
    {
        HttpResponseMessage response;
        try
        {
            response = await Http.SendAsync(request, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new ApiClientException($"Could not reach the InStore API: {ex.Message}", null, ex);
        }

        using (response)
        {
            ApiResponse<T>? parsed;
            try
            {
                parsed = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(ApiJsonOptions.Default, ct);
            }
            catch (Exception ex)
            {
                throw new ApiClientException(
                    $"Unexpected response from InStore API (HTTP {(int)response.StatusCode}).",
                    (int)response.StatusCode, ex);
            }

            if (parsed is null)
            {
                throw new ApiClientException(
                    $"Empty response from InStore API (HTTP {(int)response.StatusCode}).",
                    (int)response.StatusCode);
            }

            if (!response.IsSuccessStatusCode && !parsed.Success)
            {
                // Still return the parsed envelope — callers surface parsed.ErrorSummary
                // to the user rather than a raw exception, since the API already gives
                // a friendly message/errors list for validation-type failures.
            }

            return parsed;
        }
    }
}
