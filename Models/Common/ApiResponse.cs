namespace InStoreAdminPortal.Models.Common;

/// <summary>
/// Mirrors the {T}ApiResponse envelope returned by every InStore API endpoint
/// (e.g. CommunityApiResponse, Int64ApiResponse, ObjectApiResponse, etc).
/// </summary>
/// <typeparam name="T">Shape of the "data" payload.</typeparam>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }

    public string ErrorSummary =>
        Errors is { Count: > 0 } ? string.Join("; ", Errors) : (Message ?? "Request failed.");
}

/// <summary>
/// Thrown by API clients when the underlying HTTP call fails outright
/// (network error, non-2xx with no parsable envelope, deserialization failure).
/// </summary>
public class ApiClientException : Exception
{
    public int? StatusCode { get; }

    public ApiClientException(string message, int? statusCode = null, Exception? inner = null)
        : base(message, inner)
    {
        StatusCode = statusCode;
    }
}
