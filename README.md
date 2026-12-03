# Signature Studio

Generate email-client-safe HTML signatures from an organization's directory (Microsoft Graph or built-in demo data).

> **Educational project.** I'm a React/TypeScript developer learning C# and .NET. This app is how I'm learning ASP.NET Core, Blazor and Microsoft Graph, and how I'm connecting them to the frontend stack I already know. My notes are in [LEARNING.md](LEARNING.md).

🚧 Work in progress. The full README (architecture, screenshots) arrives with the last milestone.

## Run it

**With Docker (no .NET or Node needed):**

```sh
docker compose up --build
```

Then open http://localhost:8080.

**For development** (requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and Node 26):

```sh
npm install
npm run dev
```

- Web app: http://localhost:5173 (Vite proxies `/api`, plus the Blazor WebAssembly files under `/_framework` and `/_content`, to the API)
- API: http://localhost:5130
- Swagger UI: http://localhost:5130/swagger (OpenAPI document at `/openapi/v1.json`)

## API

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/users` | Directory users with absolute photo URLs |
| `GET` | `/api/users/{id}/photo` | User photo (PNG). Demo mode generates a deterministic identicon. |
| `GET` | `/api/templates` | Built-in signature templates (id, name, description) |
| `POST` | `/api/signatures/render` | Renders `{ userId, templateId }` to email-client-safe HTML |
| `GET` | `/api/health` | Health check |

Errors use [RFC 9457 Problem Details](https://www.rfc-editor.org/rfc/rfc9457) (`application/problem+json`). The demo directory contains 10 fictional people at `example.com`, so the app works without a Microsoft 365 tenant.

## Directory modes

- **Demo** (default): 10 fictional people, works right after `git clone`.
- **Microsoft Graph**: people from a real Microsoft 365 tenant, with app-only access and the least privileged permissions (`User.Read.All`, `ProfilePhoto.Read.All`). It runs only in Development. See [docs/graph-setup.md](docs/graph-setup.md).

> Graph mode is covered by tests against a fake HTTP handler. It has not been run against a live tenant.

## Configuration

| Setting | Environment variable | Default | Purpose |
|---|---|---|---|
| `Directory:Source` | `Directory__Source` | `Demo` | `Demo` or `Graph` |
| `Graph:TenantId`, `Graph:ClientId`, `Graph:ClientSecret` | `Graph__TenantId`, ... | none | Entra ID app registration for Graph mode. Set them with `dotnet user-secrets`, never in a file in the repository |
| `PublicUrl:BaseUrl` | `PublicUrl__BaseUrl` | `http://localhost:5173` (dev), `http://localhost:8080` (Docker) | Public base URL used for photo links inside signatures |

Email recipients load signature photos from `PublicUrl:BaseUrl`, so in a real deployment it must be the public `https://` address of the app. The API never builds links from the request's `Host` header, and it refuses to start if the value is not an absolute `http` or `https` URL.

## Security notes

- Directory data is HTML-encoded in every template. Mail addresses that could add `mailto:` parameters (such as `?cc=`) are left out of the signature.
- Every response carries a Content Security Policy (scripts only from the app itself, plus `'wasm-unsafe-eval'` for the Blazor WebAssembly runtime; inline styles allowed only as `style` attributes, which email signatures need), `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY` and `Referrer-Policy: no-referrer`.
- The preview runs in a sandboxed iframe, so it can't run scripts and the app's CSS can't change it.
- Request ids are limited to 128 characters. Outside Development, error responses are Problem Details with no stack traces.
- Swagger UI is enabled in every environment on purpose, because this is a demo app with fictional data. A production service would usually expose it only in development.
- Graph mode reads a real directory without user sign-in, so the API refuses to start with it outside Development. Graph ids must be GUIDs before they are put into a Graph URL, and photos are served only if their bytes are PNG or JPEG.

**Tests:** run `npm test` for the .NET and web suites together.

## Repository layout

```
SignatureStudio.sln
src/
  SignatureStudio.Core/     shared C# models and signature rendering
  SignatureStudio.Api/      ASP.NET Core minimal API
  SignatureStudio.Blazor/   <signature-preview> custom element: renders previews in the browser with Core
  web/                      React + TypeScript + Vite + Less
tests/
  SignatureStudio.Core.Tests/
  SignatureStudio.Api.Tests/
  SignatureStudio.Blazor.Tests/   bUnit component tests
```
