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
- API: http://localhost:5130, OpenAPI document at `/openapi/v1.json`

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
