# LEARNING: C# and .NET from a TypeScript/Node developer's perspective

Notes from each milestone of the project. Each entry maps a .NET concept to its closest equivalent in TypeScript, Node or NestJS.

## Milestone 1: project skeleton

### Project structure and tooling

| .NET | TS / Node | Notes |
|---|---|---|
| `SignatureStudio.sln` | root `package.json` with `workspaces` | A solution groups projects, and IDEs (Visual Studio, Rider) open it as one unit. .NET 10 creates the new XML-based `.slnx` format by default. I used `--format sln` on purpose so that any Visual Studio version can open the file. |
| `*.csproj` | a package's `package.json` | `PackageReference` ↔ npm `dependencies`. `ProjectReference` ↔ a dependency on another workspace. `.cs` files in the project folder are included automatically, with no `include` list. |
| NuGet | npm registry | `dotnet add package X` ↔ `npm install X`. To search, use `dotnet package search X`. |
| `global.json` | `.nvmrc` / `engines` | Pins the SDK version. `rollForward: latestFeature` allows a newer patch or feature band within 10.0.x, similar to `^10.0.100`. |
| `Directory.Build.props` | shared `tsconfig.base.json` + `extends` | MSBuild imports this file **automatically** into every project below it in the folder tree, so no `extends` is needed. I keep `TargetFramework`, `Nullable` and `TreatWarningsAsErrors` there. |
| `<Nullable>enable</Nullable>` | `strictNullChecks` | `string` can't be `null`, but `string?` can. The compiler warns about violations, and `TreatWarningsAsErrors` makes those warnings fail the build. |
| `<ImplicitUsings>enable</ImplicitUsings>` | no close equivalent (a bit like `globals` in ESLint) | The compiler adds common `using System; using System.Linq; ...` directives, so I don't have to write them in every file. |
| `dotnet watch` | `tsx watch` / `nodemon` | Restarts or hot-reloads the API when a file changes. |
| `appsettings.json` + `appsettings.Development.json` | `.env` + `.env.development` | Layered configuration. `ASPNETCORE_ENVIRONMENT` ↔ `NODE_ENV`. The ports for `dotnet run` are in `Properties/launchSettings.json`. |

### ASP.NET Core minimal APIs

- `WebApplication.CreateBuilder(args)` → `builder.Services.Add...()` → `builder.Build()` → `app.Map...()` → `app.Run()`. In Fastify, these steps are: create the instance, `register` plugins, define routes, `listen`. **Register services (DI) before `Build()`, and routes and middleware after it.**
- `app.MapGet("/api/health", () => TypedResults.Ok(...))` ↔ `fastify.get('/api/health', async () => ...)`. Using `TypedResults` instead of `Results` makes the response type known at compile time, so the OpenAPI document describes the response schema on its own.
- **Minimal APIs vs controllers:** controllers (`[ApiController]`, `[HttpGet]`) are the equivalent of NestJS controllers with decorators. I chose minimal APIs because with 4 endpoints they are simpler and closer to Fastify, and they have been the recommended starting point since .NET 6. DI, middleware and configuration work the same way in both styles.
- `record HealthResponse(string Status);` ↔ `type HealthResponse = Readonly<{ status: string }>`. A record is an immutable type with value-based equality. `System.Text.Json` serializes `Status` as `status` (camelCase) in JSON.
- `AddOpenApi()` + `MapOpenApi()`: the built-in OpenAPI 3.1 document generator (`/openapi/v1.json`). Since .NET 9, the template no longer includes Swashbuckle. I'll add Swagger UI in milestone 3.
- `MapStaticAssets()` + `MapFallbackToFile("index.html")` serve the built React app from `wwwroot` with an SPA fallback, like `@fastify/static` with `setNotFoundHandler`. In dev mode Vite serves the frontend, and this setup is used in Docker.

### Testing

- **xUnit v3** ↔ Vitest. `[Fact]` ↔ `it(...)`, `Assert.Equal(expected, actual)` ↔ `expect(actual).toBe(expected)`. **Watch out: in xUnit, the expected value comes first, then the actual one.**
- `WebApplicationFactory<Program>` runs the whole API in memory, without opening a port, like `fastify.inject()` or `Test.createTestingModule()` + supertest in NestJS.
- `IClassFixture<T>` ↔ a `beforeAll` shared by the tests in a class. xUnit injects the fixture through the constructor.
- **Primary constructor** (C# 12): `class HealthEndpointTests(WebApplicationFactory<Program> factory)` ↔ `constructor(private readonly factory: ...)` in TS.
- `TestContext.Current.CancellationToken` ↔ `AbortSignal`. The xUnit v3 analyzer requires passing it to async methods so that a cancelled test also cancels its I/O.
- `async Task` ↔ `async (): Promise<void>`. `Task<T>` ↔ `Promise<T>`.
- **.NET 10:** a `Program` written with top-level statements is automatically `public`, so tests can see it without adding `public partial class Program;`.
- **Microsoft.Testing.Platform (MTP):** xunit.v3 4.x runs on the new test platform. The .NET 10 SDK requires opting in through `global.json` (`"test": { "runner": "Microsoft.Testing.Platform" }`), and a solution is passed as `dotnet test --solution X.sln`. MTP fails (exit code 8) when a test project contains no tests, so `Core.Tests` arrives together with the code in milestone 2.

### Frontend (things that were new to me)

- **Less + CSS Modules:** `*.module.less` produces hashed class names, like `.module.scss`. Tokens (`@color-primary`) and mixins (`.focus-ring()`, `.from-breakpoint(@bp; { ... })` with a detached ruleset) are injected into every file through `css.preprocessorOptions.less.additionalData` with `@import (reference)`. `(reference)` means the import itself emits no CSS. It only makes the variables and mixins available.
