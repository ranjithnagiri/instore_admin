using Microsoft.AspNetCore.Http;

namespace InStoreAdminPortal.Services.Http;

/// <summary>
/// Keeps the InStore API's JWT access/refresh tokens in the encrypted server-side
/// session, so the tokens never touch the browser directly (the browser only ever
/// sees the ASP.NET Core auth cookie for this MVC app).
/// </summary>
public interface ISessionTokenStore
{
    string? AccessToken { get; }
    string? RefreshToken { get; }
    void SetTokens(string? accessToken, string? refreshToken);
    void Clear();
}

public class SessionTokenStore : ISessionTokenStore
{
    private const string AccessTokenKey = "instore_access_token";
    private const string RefreshTokenKey = "instore_refresh_token";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public SessionTokenStore(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ISession? Session => _httpContextAccessor.HttpContext?.Session;

    public string? AccessToken => Session?.GetString(AccessTokenKey);

    public string? RefreshToken => Session?.GetString(RefreshTokenKey);

    public void SetTokens(string? accessToken, string? refreshToken)
    {
        var session = Session;
        if (session is null) return;

        if (accessToken is not null) session.SetString(AccessTokenKey, accessToken);
        if (refreshToken is not null) session.SetString(RefreshTokenKey, refreshToken);
    }

    public void Clear()
    {
        var session = Session;
        session?.Remove(AccessTokenKey);
        session?.Remove(RefreshTokenKey);
    }
}
