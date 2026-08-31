using InStoreAdminPortal.Services;
using InStoreAdminPortal.Services.Http;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

var apiBaseUrl = builder.Configuration["InStoreApi:BaseUrl"]
    ?? throw new InvalidOperationException("InStoreApi:BaseUrl is not configured.");

// --- MVC ---
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// --- Session (server-side store for the InStore JWTs) ---
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "InStoreAdmin.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.IdleTimeout = TimeSpan.FromHours(4);
});

// --- Cookie auth for the Admin Portal itself ---
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.Cookie.Name = "InStoreAdmin.Auth";
        options.ExpireTimeSpan = TimeSpan.FromHours(4);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

// --- Token store + auth handler ---
builder.Services.AddScoped<ISessionTokenStore, SessionTokenStore>();
builder.Services.AddTransient<AuthTokenHandler>();

// Handler-less client used internally by AuthTokenHandler to call /api/auth/refresh
// without recursively triggering itself.
builder.Services.AddHttpClient(AuthTokenHandler.RawClientName, client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// --- Typed API clients (all routed through AuthTokenHandler) ---
void ConfigureApiClient(HttpClient client)
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
}

builder.Services.AddHttpClient<IAuthApiClient, AuthApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.AddHttpClient<ICommunitiesApiClient, CommunitiesApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.AddHttpClient<IStoresApiClient, StoresApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.AddHttpClient<ICouponsApiClient, CouponsApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.AddHttpClient<ISettlementsApiClient, SettlementsApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.AddHttpClient<IDashboardApiClient, DashboardApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.AddHttpClient<IWalletApiClient, WalletApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();

// --- Store Ops (Store App) typed clients ---
builder.Services.AddHttpClient<IMenuApiClient, MenuApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.AddHttpClient<IStoreProductsApiClient, StoreProductsApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.AddHttpClient<IStoreOrdersApiClient, StoreOrdersApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.AddHttpClient<IStoreReportsApiClient, StoreReportsApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.AddHttpClient<IStoreSettingsApiClient, StoreSettingsApiClient>(ConfigureApiClient)
    .AddHttpMessageHandler<AuthTokenHandler>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
