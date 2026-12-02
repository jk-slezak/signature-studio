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

## Milestone 2: `SignatureStudio.Core`, the template engine and templates

### C# language

| C# | TypeScript | Notes |
|---|---|---|
| `sealed record DirectoryUser(string Id, string? Phone, ...)` | `type DirectoryUser = Readonly<{ id: string; phone: string \| null }>` | A positional record generates the constructor, properties, value equality and `ToString()`. `sealed` means no other class can inherit from it. |
| `user with { Phone = null }` | `{ ...user, phone: null }` | A non-destructive copy. Tests use it to derive variants from one complete user. |
| `string?` | `string \| null` | Nullable reference types. The compiler checks that I handle `null` before using the value. |
| `static class SignatureRenderer` | a module with exported functions | Pure functions with no state, so there's nothing to inject. I'll add DI (interfaces + services) where something varies, like the directory source in milestone 3. |
| `new Dictionary<string, string?> { ["mail"] = user.Mail }` | `{ mail: user.Mail }` / `Record<string, string \| null>` | Index initializer syntax. Methods accept `IReadOnlyDictionary`, the equivalent of `ReadonlyMap` / `Readonly<Record<...>>`. |
| `values.TryGetValue(name, out var value)` | `map.has(name) ? map.get(name) : ...` | An `out` parameter lets a method return a `bool` and a value at the same time. |
| `x ?? throw new KeyNotFoundException(...)` | needs a helper function | In C#, `throw` can be used as an expression. |
| `[a, b, c]`, `[.. sequence]` | `[a, b, c]`, `[...iterable]` | Collection expressions (C# 12) work for lists, arrays and `TheoryData`. |
| LINQ: `Select`, `Where`, `FirstOrDefault`, `ToDictionary` | `map`, `filter`, `find`, `Object.fromEntries` | LINQ is lazy (like iterator helpers) until something like `ToList()` or `First...()` consumes it. |
| `using var stream = ...;` | `using stream = ...;` (TS 5.2 explicit resource management) | `IDisposable` ↔ `Symbol.dispose`. The stream is closed at the end of the scope. |
| `string.Concat(phone.Where(char.IsAsciiDigit))` | `[...phone].filter(isDigit).join('')` | A `string` is an `IEnumerable<char>`, so LINQ works on it directly. |

### Regular expressions and source generators

- `[GeneratedRegex(@"...")] private static partial Regex SectionPattern();`: a **source generator** writes the regex implementation at build time, so it doesn't have to be parsed at runtime. That's faster and works well when Blazor WebAssembly trims unused code. `partial` means "the other half of this method is generated code". TS has no equivalent, but it's similar in spirit to codegen tools such as GraphQL Codegen.
- `@"..."` is a verbatim string: backslashes are not escape characters, similar to `String.raw` in JS.
- Named groups `(?<name>...)` and the backreference `\k<name>` have the same syntax as in JS.
- `Regex.Replace(input, match => ...)` ↔ `input.replace(regex, (match, ...groups) => ...)`.

### Template engine design

- The syntax is a small subset of Mustache: `{{field}}` inserts a value, and `{{#field}}...{{/field}}` renders its content only when the field has a value (not `null`, empty or whitespace). Sections can nest.
- **Every value is HTML-encoded** (`WebUtility.HtmlEncode`), both in text and in attributes. Directory data comes from Microsoft Graph, so it is untrusted input.
- Sections are resolved first, and placeholders are replaced in a **single pass**. As a result, a value containing `{{secret}}` is never expanded again (see the test `Does_not_expand_placeholders_that_appear_inside_values`).
- An unknown placeholder throws `KeyNotFoundException`. Templates are built in, so a typo in a template should fail fast in tests, not silently render nothing.
- The templates are `.html` files compiled into the DLL as **embedded resources**. In the `.csproj`, `LogicalName="Templates.%(Filename)%(Extension)"` sets a predictable resource name. The closest Vite equivalent is `import html from './classic.html?raw'`.

### HTML for email clients (domain knowledge)

- Layout uses `<table role="presentation" cellpadding="0" cellspacing="0" border="0">`. Outlook for Windows renders HTML with Word's engine, so flexbox, grid and many CSS properties don't work there. `role="presentation"` tells screen readers it's a layout table, not a data table.
- **Inline styles only.** Gmail and many other clients strip `<style>`, `class` and external CSS. A test checks every template for `<style`, `<link`, `<script` and `class=`.
- Images get `width`/`height` attributes and `display:block;border:0`. `border-radius` is a progressive enhancement, because Outlook for Windows ignores it and shows a square photo.
- An image's `src` must be an absolute `https://` URL. Clients block `data:` URIs and don't render SVG, so the API will serve PNG photos at a public URL.
- `tel:` links use only digits and `+` (`+48 600 100 200` → `tel:+48600100200`).

### Testing

- `[Theory]` + `[MemberData(nameof(TemplateIds))]` ↔ `it.each(templateIds)`. Every template automatically gets the "email-safe markup" and "all placeholders filled" tests.
- `[InlineData(...)]` ↔ `it.each([[...], [...]])` with literal values.
- `Assert.Throws<T>(() => ...)` ↔ `expect(() => ...).toThrow(T)`, and it returns the exception for further assertions.
- `Assert.All(items, item => ...)` ↔ `items.forEach(item => expect(...))`, but it reports every failure, not just the first.
- Named arguments (`photoUrl: null`) make call sites readable without an options object.
- Run a single test: `dotnet test --project tests/SignatureStudio.Core.Tests --filter-method "*Keeps_section*"`.

### Tooling

- **File-based apps (.NET 10):** `dotnet run preview.cs` runs a single `.cs` file without a project, like `tsx script.ts`. A `#:project ../path/X.csproj` directive at the top references a project. I used this to render all templates into an HTML file and check them visually.
