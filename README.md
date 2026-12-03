# Signature Studio

[![CI](https://github.com/jk-slezak/signature-studio/actions/workflows/ci.yml/badge.svg)](https://github.com/jk-slezak/signature-studio/actions/workflows/ci.yml)
[![Azure Pipelines](https://dev.azure.com/jakubslezak/Signature%20Studio/_apis/build/status%2Fjk-slezak.signature-studio?branchName=main)](https://dev.azure.com/jakubslezak/Signature%20Studio/_build/latest?definitionId=1&branchName=main)

Generate email-client-safe HTML signatures from an organization's directory (Microsoft Graph or built-in demo data).

![Signature Studio: a list of people, three templates and a live signature preview](docs/images/studio-desktop.png)

> **Educational project.** I'm a React/TypeScript developer learning C# and .NET. This app is how I'm learning ASP.NET Core, Blazor and Microsoft Graph, and how I'm connecting them to the frontend stack I already know. My notes are in [LEARNING.md](LEARNING.md).

## Highlights

- **One C# renderer, two places.** `SignatureStudio.Core` renders signatures on the server (for copying) and in the browser through Blazor WebAssembly (for the live preview), so both always produce the same HTML.
- **React + TypeScript studio** with TanStack Query, Less CSS Modules and a responsive layout, checked with axe for accessibility.
- **ASP.NET Core 10 minimal API** with OpenAPI, Swagger UI and RFC 9457 Problem Details.
- **Microsoft Graph directory mode** with app-only access and the least privileged permissions, behind the same interface as the demo data.
- **Security by default:** Content Security Policy, HTML encoding in every template, a configured public URL instead of the request's `Host` header, a sandboxed preview, and validated Graph ids.
- **118 automated tests** across xUnit, bUnit and Vitest, run on both GitHub Actions and Azure Pipelines.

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

## Architecture

```mermaid
flowchart LR
    subgraph Browser
        SPA["React + TypeScript SPA<br/>TanStack Query"]
        Preview["signature-preview custom element<br/>Blazor WebAssembly"]
        SPA -- "HTML attributes" --> Preview
    end

    subgraph Server["ASP.NET Core 10"]
        API["Minimal API<br/>/api/*"]
        Assets["MapStaticAssets<br/>/_framework, /_content"]
        Directory{{"IDirectoryService"}}
        Demo["DemoDirectoryService<br/>10 fictional people"]
        GraphService["GraphDirectoryService"]
    end

    Core[["SignatureStudio.Core<br/>models and templates"]]
    MicrosoftGraph[("Microsoft Graph")]

    SPA -- "JSON over fetch" --> API
    Preview -. "loads the .NET runtime" .-> Assets
    API --> Directory
    Directory --> Demo
    Directory -- "Development only" --> GraphService
    GraphService -- "app-only token" --> MicrosoftGraph
    API --> Core
    Preview --> Core
```

- The React app loads people and templates from the API. When you choose a person and a template, it passes them as attributes to `<signature-preview>`, a Blazor component registered as a standard custom element. The custom element is the only contract between the two frameworks.
- The preview renders with the same `SignatureStudio.Core` code as the server, inside a sandboxed iframe, so it updates without a request. **Copy signature** and **Copy HTML** ask the API to render, so what you paste always comes from the server.
- The directory is one interface with two implementations, chosen at startup by configuration. Graph mode reads a real tenant without user sign-in, so it runs only in Development.
- Photo links in signatures are built from the configured `PublicUrl:BaseUrl`, never from the incoming request, because recipients' email clients load them later from anywhere.

<details>
<summary>Mobile layout</summary>

<img src="docs/images/studio-mobile.png" alt="Signature Studio on a 390 px wide phone screen" width="300">

</details>

## API

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/users` | Directory users with absolute photo URLs |
| `GET` | `/api/users/{id}/photo` | User photo (PNG or JPEG). Demo mode generates a deterministic identicon. |
| `GET` | `/api/templates` | Built-in signature templates (id, name, description) |
| `POST` | `/api/signatures/render` | Renders `{ userId, templateId }` to email-client-safe HTML |
| `GET` | `/api/health` | Health check |

Errors use [RFC 9457 Problem Details](https://www.rfc-editor.org/rfc/rfc9457) (`application/problem+json`).

## Directory modes

- **Demo** (default): 10 fictional people at `example.com`, works right after `git clone`.
- **Microsoft Graph**: people from a real Microsoft 365 tenant, with app-only access and the least privileged permissions (`User.Read.All`, `ProfilePhoto.Read.All`). It runs only in Development. See [docs/graph-setup.md](docs/graph-setup.md).

> Graph mode is covered by tests against a fake HTTP handler. It has not been run against a live tenant.

## Configuration

| Setting | Environment variable | Default | Purpose |
|---|---|---|---|
| `Directory:Source` | `Directory__Source` | `Demo` | `Demo` or `Graph` |
| `Graph:TenantId`, `Graph:ClientId`, `Graph:ClientSecret` | `Graph__TenantId`, ... | none | Entra ID app registration for Graph mode. Set them with `dotnet user-secrets`, never in a file in the repository |
| `PublicUrl:BaseUrl` | `PublicUrl__BaseUrl` | `http://localhost:5173` (dev), `http://localhost:8080` (Docker) | Public base URL used for photo links inside signatures |

Email recipients load signature photos from `PublicUrl:BaseUrl`, so in a real deployment it must be the public `https://` address of the app. The API refuses to start if the value is not an absolute `http` or `https` URL.

## Security notes

- Directory data is HTML-encoded in every template. Mail addresses that could add `mailto:` parameters (such as `?cc=`) are left out of the signature.
- Every response carries a Content Security Policy (scripts only from the app itself, plus `'wasm-unsafe-eval'` for the Blazor WebAssembly runtime; inline styles allowed only as `style` attributes, which email signatures need), `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY` and `Referrer-Policy: no-referrer`.
- The preview runs in a sandboxed iframe, so it can't run scripts and the app's CSS can't change it.
- Request ids are limited to 128 characters. Outside Development, error responses are Problem Details with no stack traces.
- Swagger UI is enabled in every environment on purpose, because this is a demo app with fictional data. A production service would usually expose it only in development.
- Graph mode reads a real directory without user sign-in, so the API refuses to start with it outside Development. Graph ids must be GUIDs before they are put into a Graph URL, and photos are served only if their bytes are PNG or JPEG.

## Testing

Run `npm test` for the .NET and web suites together.

| Suite | Tools | Tests | Covers |
|---|---|---|---|
| `SignatureStudio.Core.Tests` | xUnit v3 | 29 | Template engine, HTML encoding, mail and phone links |
| `SignatureStudio.Api.Tests` | xUnit v3, `WebApplicationFactory`, fake Graph `HttpMessageHandler` | 50 | Endpoints, Problem Details, security headers, configuration rules, Graph mapping and paging |
| `SignatureStudio.Blazor.Tests` | bUnit | 10 | The `<signature-preview>` component and its sandboxed output |
| `src/web` | Vitest, Testing Library, MSW, axe | 29 | User flows, keyboard selection, loading and error states, clipboard, accessibility |

## CI/CD

- **GitHub Actions** ([`ci.yml`](.github/workflows/ci.yml)) runs on every push to `main` and every pull request, in three jobs: the .NET build and tests, the frontend lint, typecheck, tests and build, and the Docker image build.
- **Azure Pipelines** ([`azure-pipelines.yml`](azure-pipelines.yml)) runs the same three jobs in Azure DevOps on every push to `main` and every pull request, and publishes the test results to the run's Tests tab. Setup steps: [docs/azure-pipelines.md](docs/azure-pipelines.md).

## Repository layout

```
SignatureStudio.sln
azure-pipelines.yml       Azure DevOps pipeline
.github/workflows/        GitHub Actions
docs/                     Graph and Azure Pipelines setup, screenshots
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

## What I learned

- **C# from a TypeScript point of view:** records, nullable reference types and pattern matching map closely to what I use in TypeScript. The analyzers and warnings-as-errors act like a strict `tsconfig` plus ESLint.
- **Dependency injection and options:** registering services once in `Program.cs`, and validating configuration at startup so a missing setting fails fast with a clear message.
- **Blazor next to React:** a custom element is a clean boundary between two frameworks, and Content Security Policy needs `'wasm-unsafe-eval'` for the .NET runtime.
- **Microsoft Graph and Entra ID:** app-only vs delegated permissions, least privilege, paging with `@odata.nextLink`, and testing the SDK through a fake `HttpMessageHandler`.
- **Security for generated HTML:** encoding, safe `mailto:` links, not trusting the `Host` header, and sandboxing previews.

Each milestone has its own notes, C# ↔ TypeScript comparisons and exercises in [LEARNING.md](LEARNING.md).
