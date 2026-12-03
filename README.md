# Signature Studio

Generate email-client-safe HTML signatures from an organization's directory (Microsoft Graph or built-in demo data).

> **Educational project.** I'm a React/TypeScript developer learning C# and .NET. This app is how I'm learning ASP.NET Core, Blazor and Microsoft Graph, and how I'm connecting them to the frontend stack I already know. My notes are in [LEARNING.md](LEARNING.md).

🚧 Work in progress. The full README (architecture, screenshots, Graph setup) arrives with the last milestone.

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

- Web app: http://localhost:5173 (Vite proxies `/api` to the API)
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

Swagger UI is enabled in every environment on purpose: this is a demo app with fictional data. A production service would usually expose it only in development.

**Tests:** run `npm test` for the .NET and web suites together.

## Repository layout

```
SignatureStudio.sln
src/
  SignatureStudio.Core/     shared C# models and signature rendering
  SignatureStudio.Api/      ASP.NET Core minimal API
  SignatureStudio.Blazor/   Blazor WebAssembly custom element
  web/                      React + TypeScript + Vite + Less
tests/
  SignatureStudio.Core.Tests/
  SignatureStudio.Api.Tests/
```
