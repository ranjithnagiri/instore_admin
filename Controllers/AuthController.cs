using System.Security.Claims;
using InStoreAdminPortal.Models.Auth;
using InStoreAdminPortal.Services;
using InStoreAdminPortal.Services.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InStoreAdminPortal.Controllers;

public class AuthController : Controller
{
    private readonly IAuthApiClient _authApi;
    private readonly ISessionTokenStore _tokenStore;

    public AuthController(IAuthApiClient authApi, ISessionTokenStore tokenStore)
    {
        _authApi = authApi;
        _tokenStore = tokenStore;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToLocal(returnUrl);

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginRequest());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequest model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var result = await _authApi.LoginAsync(model);
        if (!result.Success || result.Data?.AccessToken is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            return View(model);
        }

        await SignInFromAuthResultAsync(result.Data);

        if (result.Data.MustResetPassword)
            return RedirectToAction(nameof(ChangePassword));

        return RedirectToLocal(returnUrl);
    }

    [HttpGet]
    public IActionResult RequestOtp() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestOtp(string mobile)
    {
        var result = await _authApi.RequestOtpAsync(mobile);
        ViewBag.Mobile = mobile;
        ViewBag.Message = result.Success ? "OTP sent." : result.ErrorSummary;
        return View("VerifyOtp", mobile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyOtp(string mobile, string otp, string? returnUrl = null)
    {
        var result = await _authApi.VerifyOtpAsync(mobile, otp);
        if (!result.Success || result.Data?.AccessToken is null)
        {
            ViewBag.Mobile = mobile;
            ViewBag.Message = result.ErrorSummary;
            return View(mobile);
        }

        await SignInFromAuthResultAsync(result.Data);

        if (result.Data.MustResetPassword)
            return RedirectToAction(nameof(ChangePassword));

        return RedirectToLocal(returnUrl);
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordRequest());

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _authApi.ChangePasswordAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorSummary);
            return View(model);
        }

        TempData["StatusMessage"] = "Password changed successfully.";
        return RedirectToAction("Index", "Dashboard");
    }

    [Authorize]
    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = _tokenStore.RefreshToken;
        if (!string.IsNullOrEmpty(refreshToken))
        {
            try { await _authApi.LogoutAsync(refreshToken); } catch { /* best effort */ }
        }

        _tokenStore.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    private async Task SignInFromAuthResultAsync(AuthResultResponse auth)
    {
        _tokenStore.SetTokens(auth.AccessToken, auth.RefreshToken);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, auth.UserId.ToString()),
            new("UserType", auth.UserType ?? string.Empty)
        };
        foreach (var role in auth.Roles ?? new List<string>())
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Dashboard");
    }
}
