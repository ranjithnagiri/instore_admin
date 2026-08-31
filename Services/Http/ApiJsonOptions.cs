using System.Text.Json;

namespace InStoreAdminPortal.Services.Http;

public static class ApiJsonOptions
{
    /// <summary>
    /// The InStore API serializes with the default ASP.NET Core camelCase policy.
    /// This mirrors that on the client side for both serialize and deserialize.
    /// </summary>
    public static readonly JsonSerializerOptions Default = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };
}
