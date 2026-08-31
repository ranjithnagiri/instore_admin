using InStoreAdminPortal.Models.Auth;
using InStoreAdminPortal.Models.Common;
using InStoreAdminPortal.Services.Http;

namespace InStoreAdminPortal.Services;

public interface IAuthApiClient
{
    Task<ApiResponse<AuthResultResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<ApiResponse<object>> RequestOtpAsync(string mobile, CancellationToken ct = default);
    Task<ApiResponse<AuthResultResponse>> VerifyOtpAsync(string mobile, string otp, CancellationToken ct = default);
    Task<ApiResponse<object>> LogoutAsync(string refreshToken, CancellationToken ct = default);
    Task<ApiResponse<object>> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default);
    Task<ApiResponse<CurrentUserResponse>> MeAsync(CancellationToken ct = default);
}

public class AuthApiClient : ApiClientBase, IAuthApiClient
{
    public AuthApiClient(HttpClient http) : base(http) { }

    public Task<ApiResponse<AuthResultResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
        => PostAsync<LoginRequest, AuthResultResponse>("/api/auth/login", request, ct);

    public Task<ApiResponse<object>> RequestOtpAsync(string mobile, CancellationToken ct = default)
        => PostAsync<OtpRequestDto, object>("/api/auth/otp/request", new OtpRequestDto { Mobile = mobile }, ct);

    public Task<ApiResponse<AuthResultResponse>> VerifyOtpAsync(string mobile, string otp, CancellationToken ct = default)
        => PostAsync<OtpVerifyRequest, AuthResultResponse>("/api/auth/otp/verify", new OtpVerifyRequest { Mobile = mobile, Otp = otp }, ct);

    public Task<ApiResponse<object>> LogoutAsync(string refreshToken, CancellationToken ct = default)
        => PostAsync<RefreshTokenRequest, object>("/api/auth/logout", new RefreshTokenRequest { RefreshToken = refreshToken }, ct);

    public Task<ApiResponse<object>> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
        => PostAsync<ChangePasswordRequest, object>("/api/auth/change-password", request, ct);

    public Task<ApiResponse<CurrentUserResponse>> MeAsync(CancellationToken ct = default)
        => GetAsync<CurrentUserResponse>("/api/auth/me", ct);
}

// Small DTOs used only by the OTP endpoints (kept private to the auth flow).
public class OtpRequestDto
{
    public string Mobile { get; set; } = string.Empty;
}

public class OtpVerifyRequest
{
    public string Mobile { get; set; } = string.Empty;
    public string Otp { get; set; } = string.Empty;
}
