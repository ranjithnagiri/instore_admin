# In-Store Admin Portal (ASP.NET Core MVC)

Admin Portal web client for the In-Store platform, built against the live
Swagger contract at `https://instore.godpixels.com/swagger/v1/swagger.json`
(OpenAPI 3.0.1, `In-Store Platform API v1`).

## Requirements

- .NET 8 SDK
- Network access to the InStore API (`instore.godpixels.com` in prod,
  `testapi.godpixels.com` for the Development environment — see
  `appsettings.Development.json`)

## Running it

```bash
cd InStoreAdminPortal
dotnet restore
dotnet build
dotnet run
```

Then browse to the URL printed in the console (default `http://localhost:5080`)
and log in with an admin account's mobile number + password (or use "Log in
with OTP").

To point at a different API host, edit `InStoreApi:BaseUrl` in
`appsettings.json` / `appsettings.Development.json`, or override via
environment variable: `InStoreApi__BaseUrl=https://your-host`.

## How auth works

- The portal signs the admin in with its **own** ASP.NET Core cookie
  (`InStoreAdmin.Auth`) — that's what gates `[Authorize]` controllers.
- The InStore API's JWT access/refresh tokens are kept **server-side only**,
  in the encrypted session (`InStoreAdmin.Session`) — they never reach the
  browser.
- `AuthTokenHandler` (a `DelegatingHandler`) attaches
  `Authorization: Bearer {accessToken}` to every outgoing API call, and on a
  `401` makes one silent refresh attempt via `/api/auth/refresh` before
  retrying the original request.
- `/api/auth/change-password` is wired up and used when a login response
  returns `mustResetPassword: true` (per the FRD's "force reset on first
  login" requirement for auto-generated store credentials — this covers the
  *admin's own* password; store owners reset theirs the same way when they
  first log into the Store app).

## What's wired up (and matches a real endpoint in the swagger)

| Area | Endpoints used |
|---|---|
| Auth | `POST /api/auth/login`, `/otp/request`, `/otp/verify`, `/refresh`, `/logout`, `/change-password`, `GET /me` |
| Dashboard | `GET /api/admin/dashboard`, `GET /api/admin/low-stock`, `GET /api/admin/audit-logs` |
| Communities | `POST/GET /api/admin/communities`, `GET /{id}`, `PATCH /{id}/status` |
| Blocks | `POST /api/admin/communities/blocks`, `GET /api/admin/communities/{communityId}/blocks` |
| Flats | `POST /api/admin/communities/flats`, `GET /api/admin/communities/blocks/{blockId}/flats` |
| Stores | `POST /api/admin/stores`, `GET /community/{communityId}`, `POST /{storeId}/reset-password`, `POST /{storeId}/lock`, `GET /categories` |
| Coupons | `POST/GET /api/admin/coupons` |
| Settlements | `POST /api/admin/settlements/approve`, `GET /api/admin/settlements` |
| Wallet | `POST /api/admin/wallet/adjust` |

## Store Ops module (Store App surface)

The same project now also exposes the **store-scoped** endpoints (tagged
`Menu`, `Products`, `Orders`, `Reports`, `Settings` in the swagger under
`/api/store/...`). These endpoints infer *which* store you're managing from
the JWT of whoever is logged in — there's no `storeId` parameter — so this
section is meant to be used by logging in with a **store account's**
credentials (the ones generated when an admin onboards a store; see
`Stores/Created.cshtml`), not an admin account. It's reachable from the
"Store Ops" dropdown in the top nav once logged in.

| Screen | Endpoints used |
|---|---|
| Menu Items (`/Menu`) | `POST/GET /api/store/menu/items`, `POST /api/store/menu/addons` |
| Products & Stock (`/StoreProducts`) | `POST/GET /api/store/products`, `PATCH /api/store/products/stock` |
| Order Queue (`/StoreOrders`) | `GET /api/store/orders/queue`, `POST /{id}/accept`, `/reject`, `/pack`, `/dispatch`, `/deliver`, `POST /substitution/propose` |
| Daily Sales / Best Sellers (`/StoreReports`) | `GET /api/store/reports/daily-sales`, `/best-sellers` |
| Store Settings (`/StoreSettings`) | `GET /api/store/settings/me`, `PATCH /api/store/settings/open-close` |

Order Queue's action buttons (Accept / Reject / Pack / Dispatch / Deliver)
are shown conditionally based on each row's current `status`, following the
FRD's lifecycle: New → Accepted → Preparing/Packed → Out for Delivery →
Delivered (or Rejected/Cancelled earlier). The API's status strings weren't
in the swagger enum-documented (`status` is a free `string`), so the exact
values checked in the views (`new`, `accepted`, `packed`, `out_for_delivery`)
are my best inference from the FRD — adjust `Views/StoreOrders/Index.cshtml`
if your backend uses different literals.

**Not covered by this "Store App module" pass** (per your last answer, this
was explicitly Admin + Store only): the **Customer App** surface — Catalog
browsing, placing orders, order tracking/history, coupon apply, wallet
ledger, profile, and reviews — remains unbuilt. Say the word and I'll add
those the same way.

## Known gaps — not a bug, just not in the API yet

The FRD (section 3, "Additional/Modified Requirements") describes several
Admin Portal capabilities that **don't have a corresponding endpoint in the
swagger spec you gave me**, so there's nothing to call:

- Resident management (list/search/activate/reset password/verify) — no
  `/api/admin/residents*` routes exist yet.
- CMS (banners, policy pages, FAQ) — no `/api/admin/cms*` routes.
- Notification template config / failed-notification visibility — no
  `/api/admin/notifications*` routes.
- Full order oversight (search/filter across all orders, refunds queue) —
  only store-scoped order actions (`/api/store/orders/...`) and
  customer-scoped ones exist; there's no admin-wide order list endpoint.
- Reports (Sales/Payment/Customer/Product/Inventory/Tax exports) — only
  store-scoped `/api/store/reports/daily-sales` and `/best-sellers` exist,
  not the community/platform-wide report set the FRD describes.
- GST/FSSAI format validation before go-live, settlement commission basis
  (pre-tax/post-tax) configuration, and store-level order cut-off/pause
  override are FRD requirements with no dedicated endpoints — `CreateStore`
  and `ApproveSettlement` accept the raw fields the API currently exposes.
- Role/permission matrix management (`roles`, `user_roles` tables) — no
  admin-facing CRUD endpoints for roles were in the spec; `/api/auth/login`
  just returns whatever `roles` the account already has.

Once those endpoints land in a future swagger revision, the same
`ApiClientBase` pattern used for the other 7 clients (see `Services/`) drops
straight in — add a model, add a typed client, add a controller/view.

## Project layout

```
Controllers/    MVC controllers (one per FRD module)
Models/         Request/response DTOs mirroring the swagger schemas, by module
Services/       Typed HttpClient API clients (one per module) + Http/ infra
Views/          Razor views, Bootstrap 5 (via CDN)
Program.cs      DI, cookie auth, session, typed HttpClient wiring
```

## Note on compilation

This project was written without access to a local .NET SDK or the real API
host to compile/run against, so please run `dotnet build` and smoke-test the
login flow before relying on it — flag anything that doesn't compile cleanly
and I'll fix it directly.
