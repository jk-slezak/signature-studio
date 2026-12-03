# Running Signature Studio against Microsoft Graph

By default the app uses 10 fictional demo users. Graph mode reads people from a real Microsoft 365 tenant instead.

> **Status:** Graph mode is covered by automated tests against a fake HTTP handler. It has **not** been run against a live tenant, because I don't have one.

## Why it only runs in Development

Graph mode uses **app-only** access (client credentials): the app signs in as itself, not as a user. Signature Studio has no user sign-in, so in a hosted environment anyone who can reach it could list the whole directory. That's why the API refuses to start in Graph mode unless `ASPNETCORE_ENVIRONMENT` is `Development`. The Docker image runs in Production, so it always uses demo data.

## 1. Register an app in Microsoft Entra ID

You need a tenant where you can grant admin consent.

1. Open the [Microsoft Entra admin center](https://entra.microsoft.com) → **Identity** → **Applications** → **App registrations** → **New registration**.
2. Name it, for example *Signature Studio (local)*, and choose **Accounts in this organizational directory only**. No redirect URI is needed.
3. Copy the **Application (client) ID** and the **Directory (tenant) ID** from the overview page.

## 2. Grant the least privileged permissions

**API permissions** → **Add a permission** → **Microsoft Graph** → **Application permissions**:

| Permission | Used for |
|---|---|
| `User.Read.All` | Listing users and reading one user (`GET /users`, `GET /users/{id}`) |
| `ProfilePhoto.Read.All` | Reading profile photos (`GET /users/{id}/photo/$value`) |

Then select **Grant admin consent**. Application permissions don't work without it.

## 3. Create a client secret

**Certificates & secrets** → **New client secret**, then copy the **Value**. It's shown only once.

## 4. Store the settings outside the repository

The Api project uses [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets). They are stored in your user profile, never in the repository, and the app loads them only in Development.

```sh
dotnet user-secrets set "Directory:Source" "Graph" --project src/SignatureStudio.Api
dotnet user-secrets set "Graph:TenantId" "<directory-tenant-id>" --project src/SignatureStudio.Api
dotnet user-secrets set "Graph:ClientId" "<application-client-id>" --project src/SignatureStudio.Api
dotnet user-secrets set "Graph:ClientSecret" "<client-secret-value>" --project src/SignatureStudio.Api
```

Environment variables work too: `Directory__Source`, `Graph__TenantId`, `Graph__ClientId`, `Graph__ClientSecret`.

## 5. Run

```sh
npm run dev
```

If a setting is missing, the API stops at startup and names it. To go back to demo data:

```sh
dotnet user-secrets remove "Directory:Source" --project src/SignatureStudio.Api
```

## What the app requests

- Enabled accounts only: `GET /users?$select=id,displayName,accountEnabled,jobTitle,department,mail,businessPhones,mobilePhone&$filter=accountEnabled eq true&$top=999`. The list follows `@odata.nextLink` up to 1,000 people and is sorted by name in the app.
- The first business phone is used in the signature.
- Looking a person up by id (`GET /users/{id}`) returns "not found" for disabled accounts too, so render and photo match the list.
- Photos come from `GET /users/{id}/photo/$value`. A missing photo, one that isn't PNG or JPEG, or any Graph error on that call (for example `403` when `ProfilePhoto.Read.All` isn't consented) falls back to the generated identicon. Errors other than `404` are logged as warnings.
- Ids that aren't Entra object ids (GUIDs) are rejected before any request is made.
- Throttled requests (`429`) are retried by the Graph SDK, which honours the `Retry-After` header.

## Before using this for real

User secrets aren't encrypted. A production service would use a certificate or a managed identity instead of a client secret, sign users in, and check that they're allowed to see the directory.
