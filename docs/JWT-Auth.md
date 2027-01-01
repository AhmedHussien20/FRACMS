# JWT authentication (portal)

The API issues JWT access tokens and refresh tokens at the portal login. **No endpoint requires a token yet**:
each team adds `[Authorize]` where it is needed.

## Protecting an endpoint

```csharp
[Authorize]                 // on one action, or on the whole controller
[HttpGet]
[Route("getAllUsers")]
public async Task<...> getAllUsers() { ... }
```

- Without a valid token the API answers **401**. The web site then refreshes the token once and retries;
  if that fails, the user goes back to `/Login`.
- Keep `[AllowAnonymous]` off the controller class: it overrides every `[Authorize]` inside it.
  Put `[AllowAnonymous]` only on actions that must stay open (the logins already have it).
- The mobile app does not send tokens yet. Do not put `[Authorize]` on endpoints it calls until it does.
- The logged-in user inside an action: `User.FindFirst(ClaimTypes.NameIdentifier)?.Value` (user id),
  `ClaimTypes.Email`, `ClaimTypes.Name`.

## Endpoints

| Endpoint | Body | Result |
|---|---|---|
| `POST portalLogin` | `{ email, password }` | the usual response plus `token`, `tokenExpiry`, `refreshToken`, `refreshTokenExpiry` |
| `POST api/auth/refresh` | `{ refreshToken }` | `{ token, tokenExpiry, refreshToken, refreshTokenExpiry }`; the old refresh token stops working. 401 when it is not valid |
| `POST api/auth/logout` | `{ refreshToken }` | ends that refresh token |

`api/auth/login` is the bank's login (BankCallback user). Its token works only on the payments `callback`
(policy `AuthPolicies.BankCallback`), and portal tokens are refused there.

## Settings (`CMS-API/appsettings.json`, section `Jwt`)

- `AccessTokenMinutes`: access token lifetime (480).
- `RefreshTokenDays`: refresh token lifetime (7).
- `ExpireMinutes`: the bank token lifetime only.

## Database

Run `Database/Scripts/2026-12-31_AddRefreshTokens.sql` on the database **before** deploying this code.
It adds the `RefreshTokens` table (only SHA-256 hashes of tokens are stored) and three stored procedures.
If it has not been run, users can still log in, but no tokens are issued (the error is logged).

## Web site

`wwwroot/js/site.js` (JWT auth part): `makeGetRequest`, `makePostRequest` and `makePostFormRequest` send the
token through `authFetch`. For a new direct call to the API use `authFetch(url, options)` instead of `fetch`.
Tokens are kept in localStorage: `authToken`, `authTokenExpiry`, `refreshToken`, `refreshTokenExpiry`.

Page guard (like MedicalCenter's `AuthGuard`): every page that uses `_Layout.cshtml` calls `ensureAuthSession()`
when it loads. With a valid access token the page opens; with an expired one it is refreshed first; with no way
to refresh, the user goes to `/Login?returnUrl=<page>` and returns to that page after the login.
Login, password reset and Authorisation have their own layout, so they stay open.
Users who are logged in when this is deployed have no token yet, so they log in once more.
