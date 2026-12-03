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

## Milestone 3: demo-mode API

### Dependency injection

| ASP.NET Core | NestJS / Node | Notes |
|---|---|---|
| `builder.Services.AddSingleton<IDirectoryService, DemoDirectoryService>()` | `providers: [{ provide: DIRECTORY, useClass: DemoDirectoryService }]` | In C#, interfaces exist at runtime, so the interface itself is the injection token. NestJS needs a string, symbol or abstract class token, because TS interfaces are erased. |
| `AddSingleton` / `AddScoped` / `AddTransient` | default singleton / `Scope.REQUEST` / `Scope.TRANSIENT` | "Scoped" means one instance per HTTP request. The demo directory has no state, so a singleton is enough. |
| An endpoint parameter of type `IDirectoryService` | constructor injection | Minimal APIs inject services straight into handler parameters, with no controller class. |

### Minimal API parameter binding

- A handler is a plain method, and ASP.NET Core decides where each parameter comes from:
  - `string id` comes from the route template `/{id}/photo` (↔ `request.params.id` / `@Param('id')`);
  - a record such as `RenderSignatureRequest body` comes from the JSON body (↔ `@Body()`);
  - an interface comes from DI;
  - `HttpRequest` and `CancellationToken` are filled in by the framework.
- `CancellationToken` ↔ `AbortSignal`. It is cancelled when the client disconnects, and I pass it down to every async call.
- `MapGroup("/api")` + extension methods like `MapUserEndpoints(this RouteGroupBuilder api)` ↔ `fastify.register(plugin, { prefix: '/api' })` or a NestJS module. An **extension method** is a static method whose first parameter has `this`, so you call it like an instance method: `api.MapUserEndpoints()`.
- The return type `Task<Results<Ok<UserDto[]>, ProblemHttpResult>>` ↔ a discriminated union `Promise<Ok<UserDto[]> | Problem>`. The compiler checks that I only return those types, and OpenAPI lists both responses automatically.

### Errors: Problem Details (RFC 9457)

- `AddProblemDetails()` + `UseExceptionHandler()` + `UseStatusCodePages()` make every error response `application/problem+json`: unhandled exceptions (500), and also empty responses such as a 404 for an unknown route. This is the equivalent of a global `setErrorHandler` in Fastify or an exception filter in NestJS.
- `TypedResults.Problem(statusCode: 404, title: ..., detail: ...)` returns a specific problem. `ApiProblems` keeps the titles in one place.
- **Gotcha:** in Development, minimal APIs set `RouteHandlerOptions.ThrowOnBadRequest = true`, so malformed JSON throws, and the exception handler turns it into **500**. I set it to `false` so the API returns 400 in every environment, and a test covers it.

### Validation (.NET 10)

- `builder.Services.AddValidation()` + DataAnnotations on the record: `record RenderSignatureRequest([Required] string UserId, [Required] string TemplateId)` ↔ a Zod schema, or class-validator `@IsNotEmpty()` + `ValidationPipe` in NestJS.
- The validation code comes from a source generator at build time, so there's no runtime reflection.
- `[Required]` rejects `null`, `""` and whitespace-only strings. A failure returns 400 with `errors: { "UserId": [...], "TemplateId": [...] }`. **The keys use the C# property names (PascalCase), not the JSON names.**
- I checked this by running it, because the docs page I read didn't show the registration clearly.

### Routing: an SPA fallback that doesn't hide API 404s

- `MapFallbackToFile("index.html")` would also answer `/api/typo` with the React app. I constrain it to paths outside `/api` with `{*path:nonfile:regex(^(?!api(/|$)))}`:
  - `*path` is an optional catch-all;
  - `nonfile` skips paths that look like files (`.js`, `.png`);
  - the `regex` part is a negative lookahead that excludes `api`.
- **Gotcha:** route constraints reject a *missing* value, so `/` didn't match the optional catch-all. The root needs its own `MapFallbackToFile("/", "index.html")`.
- I first tried a catch-all `/api/{**path}` that returned 404. It made the router pick that endpoint instead of answering **415 Unsupported Media Type** for a valid path with the wrong `Content-Type`.

### Binary data: generating a PNG by hand

- `byte[]` ↔ `Uint8Array`. `Span<byte>` ↔ a `subarray()` view, but it allocates nothing and can live on the stack (`stackalloc byte[4]`).
- `BinaryPrimitives.WriteInt32BigEndian(span, value)` ↔ `new DataView(buf).setInt32(0, value, false)`.
- `SHA256.HashData(bytes)` ↔ `crypto.createHash('sha256').update(bytes).digest()`. Hashing the user id makes each identicon deterministic.
- `ZLibStream` (`System.IO.Compression`) ↔ `zlib.deflateSync`. The `using (...) { }` **block** matters here: disposing the stream flushes the compressed data before I read the buffer.
- `System.IO.Hashing.Crc32` (a NuGet package) computes the PNG chunk checksums.
- `readonly record struct Rgb(byte Red, byte Green, byte Blue)`: a `struct` is a **value type**, copied on assignment, with no heap allocation. TS has no equivalent. `var (red, green, blue) = color;` ↔ array/object destructuring.
- `bool[,]` is a real 2D array (↔ `boolean[][]` in TS, which is an array of arrays).
- `const` (compile-time constant, like an inlined literal) vs `static readonly` (set once at runtime, used for arrays and objects).

### The smallest endpoint: `GET /api/templates`

- `SignatureTemplates.All.Select(TemplateDto.From).ToArray()`: `TemplateDto.From` is passed as a **method group**, without a lambda, like `templates.map(TemplateDto.from)` in TS.
- `private static Ok<TemplateDto[]> GetTemplates() => ...` is an **expression-bodied member**: the body is a single expression, like an arrow function with no braces.
- The handler is synchronous and has no parameters, because the templates are compiled into Core and need no DI or I/O. Minimal APIs accept sync and async handlers alike.
- A separate `TemplateDto` keeps the HTML out of the list response. The API contract is decoupled from the domain record, so adding a field to `SignatureTemplate` doesn't change the JSON.
- The static factory `TemplateDto.From(...)` lives on the DTO, the same pattern as `UserDto.From(...)`.

### Testing the API

- `ApiFactory : WebApplicationFactory<Program>` is shared by test classes through `IClassFixture<ApiFactory>`, so the in-memory server starts once per test class.
- Tests can reuse the API's own DTOs (`UserDto`, `RenderSignatureResponse`) because the test project references the API project.
- `GetFromJsonAsync<T>` / `ReadFromJsonAsync<T>` use web defaults: camelCase and case-insensitive (↔ `await res.json() as T`). `JsonSerializerOptions.Web` gives the same settings to `JsonSerializer`.
- `Assert.Single(items, predicate)` returns the matching item. `Assert.Superset(expected, actual)` checks set inclusion.
- **Gotcha:** after building once with a temporary `wwwroot/`, the static web assets manifest still pointed at the deleted folder, and every API test failed with `DirectoryNotFoundException`. `dotnet clean` fixed it.

### Tooling

- `SignatureStudio.Api.http`: requests you can run from Visual Studio, Rider or VS Code (REST Client), like a Postman collection committed with the code.
- `AddOpenApi(options => options.AddDocumentTransformer(...))` changes the generated document, for example its title and description.

## Code review: safety and project hygiene

### Host header injection
- I first built the photo URL from `request.Scheme` + `request.Host`. The client controls the `Host` header, and `AllowedHosts: "*"` accepts any value, so `Host: evil.example` put `<img src="http://evil.example/...">` into the signature HTML. That HTML gets pasted into emails sent to real recipients, so the hole could add a tracking pixel or swap the photo. Node has the same trap with `req.headers.host`.
- I wrote the test first (`Photo_urls_ignore_a_spoofed_host_header`) and watched it fail on all 10 users, then fixed the code.
- **Fix:** URLs that leave the app are built from **configuration**, not from the request.

### Options pattern ↔ NestJS `ConfigModule` + Zod
- `PublicUrlOptions` is a plain class bound to the `PublicUrl` section of the configuration (`appsettings.json`, environment variable `PublicUrl__BaseUrl`; the double underscore means "nested").
- `AddOptions<T>().BindConfiguration(...).Validate(...).ValidateOnStart()` makes the app **refuse to start** with an invalid value, like validating `process.env` with Zod at boot. A test checks that an `ftp://` or relative URL throws `OptionsValidationException`.
- `PhotoUrls` receives `IOptions<PublicUrlOptions>` through a **primary constructor** and is registered as a singleton. Endpoints inject it instead of `HttpRequest`.
- `Uri` is bound straight from a string, and the property pattern `BaseUrl is { IsAbsoluteUri: true, Scheme: "http" or "https" }` checks several properties at once, like destructuring with conditions.

### Escaping depends on context
- HTML-encoding protects against markup injection, but not against **URI-level** injection. `href="mailto:{{mail}}"` with the value `ada?cc=spy@example.com` is valid HTML, yet the mail client adds a CC.
- **Fix in Core:** a mail address goes into the template only if it matches a conservative pattern (no whitespace, `? & # % " < >`, exactly one `@`). Otherwise the section disappears. Phone links were already safe, because `phoneUri` keeps only digits and `+`.
- Regex detail: `$` also matches **before a trailing `\n`**, so `ada@example.com\n` would pass. `\z` means the true end of the string.

### Small hardening steps
- Security headers (`nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`) are set in `Response.OnStarting`. That runs right before the response is sent, so the headers survive even when `UseExceptionHandler` clears the response. The equivalent in Node is `helmet()`.
- `[StringLength(MaxIdLength)]` puts an upper bound on input that ends up echoed in error messages. A `const` declared in the record can be used inside attribute arguments.
- CSP comes in milestone 5, because Blazor WebAssembly needs `'wasm-unsafe-eval'`.

### Project hygiene
- **Central Package Management:** `Directory.Packages.props` holds every NuGet version once, and the `.csproj` files contain only `<PackageReference Include="..." />`. That's like one catalog of versions (pnpm catalogs) instead of a version in every `package.json`. A shared MSBuild property (`$(AspNetCoreVersion)`) keeps the ASP.NET Core packages in sync.
- **`Directory.Build.props` per folder:** `tests/Directory.Build.props` adds the xUnit packages, `OutputType Exe` and `<Using Include="Xunit" />` for every test project. It **must import the parent file** (`GetPathOfFileAbove`), because MSBuild stops at the first `Directory.Build.props` it finds.
- **Analyzers:** `AnalysisLevel=latest-recommended` + `EnforceCodeStyleInBuild` work like a stricter ESLint config. Combined with `TreatWarningsAsErrors`, they fail the build. They found 2 things: seal a record, and underscores in test names. Underscored test names are a deliberate convention, so the test projects turn off `CA1707`.
- **One type per file and feature folders:** `Program.cs` now only wires things up. Health, the SPA fallback and the security headers live in `Health/` and `Hosting/`, next to `Users/`, `Templates/` and `Signatures/`.
- A local `const string ApiTitle` in top-level statements removes a duplicated string.

## Milestone 4: the React frontend talks to the C# API

This milestone is mostly familiar ground, so these notes focus on where the two worlds meet and on the decisions behind the UI.

### Contract between C# and TypeScript

| C# (API) | TypeScript (web) | Notes |
|---|---|---|
| `record UserDto(string Id, string? JobTitle, ...)` | `interface User { id: string; jobTitle: string \| null }` | `System.Text.Json` writes camelCase by default, and a `null` value is sent as `null`, not left out. So `string?` maps to `string \| null`, not to an optional property. |
| `TypedResults.Problem(...)` → `application/problem+json` | `ApiError` with `status` and `problem` | One `requestJson` helper turns every non-2xx response into an `ApiError`. Its message is `detail ?? title ?? statusText`, so the UI shows the API's own wording. |
| `[Required, StringLength(128)]` → `errors` map | `ProblemDetails.errors?: Record<string, string[]>` | Validation problems are the same RFC 9457 shape with an extra `errors` dictionary. |

- The types are written by hand because there are only 4 DTOs. `openapi-typescript` could generate them from `/openapi/v1.json`, but its current release requires TypeScript 5.x and this project uses 6.0.

### Data fetching

- `POST /api/signatures/render` is used as a **query**, not a mutation. It has no side effects and the same input gives the same HTML, so caching by `['signature', userId, templateId]` is correct: switching back to a person you already viewed is instant.
- `skipToken` (TanStack Query 5) instead of `enabled: false`: the query function only exists when both ids exist, so TypeScript knows they are strings inside it.
- `placeholderData: keepPreviousData` keeps the old preview on screen while the new one loads. The preview is dimmed with `aria-busy`, and the copy buttons are disabled meanwhile, so nobody copies the previous person's signature by accident.
- The first person and template are selected by **derived state** (`chosenId ?? items[0].id`), not by a `useEffect` that sets state after loading. Fewer renders, and no moment with an empty selection.
- `<CopyActions key={html}>` resets the "copied" message whenever the signature changes. Changing `key` remounts a component; that's React's built-in way to reset state.
- Tests use **MSW 3** with `setupServer` to fake the API at the network level, so components are tested with the real `fetch` and TanStack Query, not with mocked hooks. In v3 the option is called `onUnhandledFrame` (it was `onUnhandledRequest`).

### Accessibility choices

- Both pickers are native **radio groups**: `<fieldset>` + `<legend>` + visually hidden `<input type="radio">` inside a `<label>` card. The browser provides arrow-key navigation, a single tab stop and screen reader announcements ("radio, 1 of 10, checked") for free. A custom ARIA listbox would need all of that written by hand.
- The `<legend>` contains an `<h2>`, which HTML allows, so the group is both labelled and reachable by heading navigation.
- Selected and focused cards are styled with CSS `:has(.input:checked)` and `:has(.input:focus-visible)`, so there is no extra state or class toggling in JS. The selected card gets a thicker border as well as a color change, so the state doesn't rely on color alone.
- There's a skip link to `<main tabIndex={-1}>`, loading text is in `role="status"` and errors are in `role="alert"` with a "Try again" button.
- `axe-core` runs on the whole rendered app in a test. I checked that it really fails by removing an image's `alt`. `color-contrast` is off there because jsdom has no layout engine; the token colors meet WCAG AA.

### Email HTML in the browser

- The preview is `<iframe sandbox="" srcDoc=...>`. An empty `sandbox` means no scripts and a unique origin, and the iframe keeps the app's CSS away from the signature, much like an email client shows it.
- `srcDoc` starts with `<!doctype html>`, because without a doctype the browser renders in **quirks mode**, which changes table and image spacing.
- "Copy signature" writes a `ClipboardItem` with two formats: `text/html`, which rich editors such as Outlook and Gmail paste as a formatted signature, and `text/plain`, a line-per-block fallback for plain-text fields. "Copy HTML" writes the source with `writeText`, for tools that ask for raw HTML.

## Milestone 5: a Blazor WebAssembly custom element inside React

The preview is now `<signature-preview>`, a Blazor component compiled to WebAssembly. It calls the **same `SignatureRenderer`** the API uses, so one C# library runs on the server and in the browser. The copy buttons still use the API's HTML; a bUnit test proves both produce identical output for every template.

### Razor components ↔ React components

| Blazor | React | Notes |
|---|---|---|
| `SignaturePreview.razor` (markup + `@code`) | a `.tsx` function component | Razor mixes HTML and C#. `@if` ↔ `{cond && ...}`, and `@value` is HTML-encoded like `{value}` in JSX. |
| `[Parameter] public string? DisplayName { get; set; }` | `props.displayName` | Parameters are public properties marked with an attribute. |
| `OnParametersSet()` | computing values in the render body, or `useMemo` | Runs every time the parent passes new parameters. I compute the HTML there once, not on every render. |
| `private string? _html;` | a variable derived in render | It's a field on the component instance: a Razor component is a class, not a function. |
| `builder.RootComponents.RegisterCustomElement<SignaturePreview>("signature-preview")` | `customElements.define(...)` | The `Microsoft.AspNetCore.Components.CustomElements` package turns a component into a standard web component. |

### Custom elements as the boundary between frameworks

- React doesn't know Blazor exists. It renders `<signature-preview display-name="Ada Nowak" ...>` like any HTML tag, and the browser hands the attributes to Blazor.
- **Attributes, not properties.** Blazor maps the kebab-case attribute `display-name` to the `DisplayName` parameter. HTML attributes are strings only, which is exactly what a directory user has. React 19 sets unknown props on custom elements as attributes, and an `undefined` prop removes the attribute, so Blazor gets `null`, the same as `string?`.
- Attributes also avoid a classic custom element bug: a JS *property* set before the element is defined (before WebAssembly has loaded) shadows the real property later. Attributes are read when the element upgrades.
- TypeScript doesn't know the tag, so `signaturePreviewElement.d.ts` adds it to `JSX.IntrinsicElements`, the TS version of a C# interface for the element's attributes.
- `useIsCustomElementDefined` uses `customElements.whenDefined()` to show "Loading the preview engine…" until Blazor has started.
- The jsdom tests never run WebAssembly. They check the contract (which attributes React sets), and bUnit checks what Blazor renders for those parameters. Each side is tested against the shared attribute list.

### Hosting the WebAssembly files from the API

- The API project references the Blazor project. `MapStaticAssets()` (.NET 9+) then serves `/_framework/*` (the .NET runtime, `dotnet.native.wasm` and the app's assemblies compiled to `.wasm`) and `/_content/...` (the custom elements JS module), with the right content types and precompressed brotli/gzip files. The old `UseBlazorFrameworkFiles()` is not needed.
- A trap I hit: running the API **outside Development without publishing** returns `200` with an empty body for these files. Static web assets from referenced projects are only wired up in Development or from published output. Docker publishes, so production is fine.
- Fingerprinting (`OverrideHtmlAssetPlaceholders`) is off, because there's no Blazor `index.html` whose `<script>` tags could be rewritten. React's `index.html` loads the plain `/_framework/blazor.webassembly.js`, and the `vite-ignore` attribute tells Vite not to bundle it.
- In development, Vite proxies `/_framework` and `/_content` to the API, like `/api`.
- **Download size:** the published `_framework` is about **2.1 MB brotli-compressed**, mostly the .NET runtime. Publishing trims unused IL (tree shaking for .NET). `InvariantGlobalization` drops the ICU culture data, because Core only does ordinal string work and HTML encoding.

### Content Security Policy

`ContentSecurityPolicy.Build(publicBaseUrl)` is a pure function with unit tests. The middleware sends its result on every response:

| Directive | Why |
|---|---|
| `default-src 'self'` | Nothing loads from other origins unless allowed below. |
| `script-src 'self' 'wasm-unsafe-eval'` | Only the app's own JS files. `'wasm-unsafe-eval'` lets the browser compile WebAssembly; it does **not** allow JS `eval`. No inline scripts. |
| `style-src 'self'` + `style-src-attr 'unsafe-inline'` | Stylesheets only from the app, but inline `style="..."` attributes are allowed. A `srcdoc` iframe **inherits the CSP of the page that embeds it**, and email signatures are inline-styled by design. `<style>` elements stay blocked. |
| `img-src 'self' data: <PublicUrl origin>` | Signature photos come from the configured public URL, which may be another host. `data:` is for Swagger UI icons. |
| `connect-src 'self'` | `fetch` only to the app's own API. |
| `object-src 'none'`, `base-uri 'self'`, `form-action 'self'`, `frame-ancestors 'none'` | No plugins, no `<base>` hijacking, no form posts elsewhere, no framing of the app (the modern `X-Frame-Options`). |

I checked the policy on the published app in headless Chrome: the Blazor preview renders with its inline styles, and Swagger UI still works, because it loads only script files.

### bUnit ↔ Testing Library

| bUnit | Testing Library | Notes |
|---|---|---|
| `class SignaturePreviewTests : BunitContext` | `render()` + automatic cleanup | The test class *is* the test context, and xUnit disposes it after each test. |
| `Render<SignaturePreview>(p => p.Add(c => c.DisplayName, "Ada"))` | `render(<SignaturePreview displayName="Ada" />)` | Parameters are typed lambdas, so a renamed parameter is a compile error, not a silent `undefined`. |
| `preview.Render(p => p.Add(...))` | `rerender(...)` | Passes new parameters to the same instance. |
| `preview.Find("iframe")` / `FindAll` | `container.querySelector` | CSS selectors on the rendered markup, parsed with AngleSharp. |

**Exercise:** add a bUnit test showing that a user without a phone gets no `tel:` link in the preview (hint: leave `Phone` out of the parameters, then assert on `srcdoc`).

## Milestone 6: Microsoft Graph directory mode

`GraphDirectoryService` implements the same `IDirectoryService` as the demo data, so endpoints, Core, React and Blazor didn't change. That's the payoff of the interface from milestone 3: one `AddDirectory()` call picks the implementation from configuration.

### Microsoft Graph SDK ↔ JS `@microsoft/microsoft-graph-client`

| C# (Microsoft.Graph 6, Kiota) | TypeScript / REST | Notes |
|---|---|---|
| `graph.Users.GetAsync(r => { r.QueryParameters.Select = [...]; r.QueryParameters.Filter = "..."; r.QueryParameters.Top = 999; })` | `client.api('/users').select([...]).filter('...').top(999).get()` | Kiota generates a typed **request builder** for every URL segment. `graph.Users[id].Photo.Content` is `/users/{id}/photo/$value`, checked by the compiler. |
| `PageIterator<User, UserCollectionResponse>.CreatePageIterator(graph, firstPage, user => ...)` | a `while (page['@odata.nextLink'])` loop | The callback returns `false` to stop early, which I use for the 1,000-user cap. |
| `catch (ApiException e) when (e.ResponseStatusCode == 404)` | `if (response.status === 404)` | Graph errors are `ODataError`, which extends Kiota's `ApiException`. `when` is an **exception filter**: the `catch` only runs if the condition is true, so other errors keep their stack trace. |
| `Photo.Content.GetAsync()` → `Task<Stream>` | `fetch(...).then(r => r.arrayBuffer())` | Binary content comes back as a stream that I copy into a `byte[]`. |
| `new GraphServiceClient(new ClientSecretCredential(tenantId, clientId, secret), ["https://graph.microsoft.com/.default"])` | MSAL `ConfidentialClientApplication.acquireTokenByClientCredential` | Azure.Identity fetches and caches the app-only token. `.default` means "all application permissions the admin granted". |
| Default middleware: `RetryHandler`, `RedirectHandler`, ... | custom fetch wrappers | I checked in the package: the default pipeline includes Kiota's `RetryHandler`, which waits for the `Retry-After` header on `429` throttling. |

- I verified the open questions in the installed package instead of guessing: a throwaway console app printed the `ODataError` namespace, the default handler list and the photo method's return type.
- `$filter=accountEnabled eq true` works without "advanced query" headers, but combining `$filter` with `$orderby` doesn't, so the list is sorted in C#.

### App-only vs delegated permissions

- **Delegated**: the app acts *as a signed-in user* and sees what that user can see.
- **Application (app-only)**: the app acts *as itself*. An admin consents once and the app can read every user in the tenant. Signature tools need this, because they generate signatures for everybody.
- **Least privilege**: `User.Read.All` for users and `ProfilePhoto.Read.All` for photos are the smallest permissions the docs list for these calls. `Directory.Read.All` would also work, but it can read far more.
- Since app-only access has no user sign-in, anyone reaching the app could list the directory. So `AddDirectory()` **throws at startup** if Graph mode is configured outside Development.

### Secrets and configuration

| .NET | Node | Notes |
|---|---|---|
| `dotnet user-secrets set "Graph:ClientSecret" "..."` | an uncommitted `.env.local` | Stored in the user profile, outside the repository, and loaded only in Development. `UserSecretsId` in the csproj is just a folder name, not a secret. |
| `Graph__ClientSecret` environment variable | `process.env.GRAPH_CLIENT_SECRET` | `__` means nesting, like `:` in JSON. |
| `[Required]` + `.ValidateDataAnnotations().ValidateOnStart()` | a Zod schema checked at boot | A missing setting stops the app at startup with one message per field, instead of failing on the first Graph call. |
| `Configuration.GetValue("Directory:Source", DirectorySource.Demo)` | `process.env.X ?? 'demo'` plus parsing | Binds the string to an enum; a typo fails startup with "Failed to convert configuration value". |

### Two small security points

- **Path injection:** the id from `/api/users/{id}/photo` ends up in the Graph URL path. A value like `..` would turn `/v1.0/users/..` into `/v1.0/` after URL normalisation, which is a different Graph resource. Entra object ids are GUIDs, so `Guid.TryParseExact(id, "D", ...)` rejects everything else **before any request**, and a test checks that no request was sent.
- **Content sniffing:** the photo endpoint sends `X-Content-Type-Options: nosniff`, so the declared content type is what the browser trusts. `ImageContentType.Detect` reads the leading bytes (PNG `89 50 4E 47 ...`, JPEG `FF D8 FF`) and serves only real images. Anything else falls back to the identicon. The identicon encoder now reuses the same PNG signature constant.

### Testing Graph without a tenant

- `FakeGraphHandler : HttpMessageHandler` is the C# equivalent of MSW: it sits under `HttpClient`, matches requests by URL, returns canned JSON or bytes, and records every request so tests can assert on the exact `$select`, `$filter` and `$top`.
- The test client is `new GraphServiceClient(new HttpClient(handler), new AnonymousAuthenticationProvider())`. No token and no network, but the real SDK code path: request builders, JSON parsing, `PageIterator` following `@odata.nextLink`, and 404 → `ODataError`.
- `WebApplicationFactory.WithWebHostBuilder(b => b.UseEnvironment("Production").UseSetting(...))` checks the startup rules: Graph is refused in Production, and missing credentials report all three fields.

**Exercise:** write a test showing that a user with no `businessPhones` but a `mobilePhone` gets the mobile number, then make it pass in `GraphDirectoryService.ToDirectoryUser`. Today only the business phone is used.


## Milestone 7: Azure Pipelines and the final README

The repository now builds on two CI systems from the same commands: GitHub Actions (`.github/workflows/ci.yml`) and Azure Pipelines (`azure-pipelines.yml`).

### Azure Pipelines ↔ GitHub Actions

| Azure Pipelines | GitHub Actions | Notes |
|---|---|---|
| `trigger:` and `pr:` | `on: push` and `on: pull_request` | For a GitHub repository, `pr:` lists the target branches of pull requests. |
| `pool: vmImage: ubuntu-latest` | `runs-on: ubuntu-latest` | Microsoft-hosted agent. |
| `stages` → `jobs` → `steps` | `jobs` → `steps` | Stages are an extra level, useful later for build → deploy. Jobs without `dependsOn` may run in parallel, but the free tier has one hosted job at a time, so they queue. |
| `- task: UseDotNet@2` with `useGlobalJson: true` | `uses: actions/setup-dotnet` with `global-json-file` | Both read the SDK version from `global.json`. |
| `- task: UseNode@1` with `versionSource: fromFile` | `uses: actions/setup-node` with `node-version-file` | Both read `.nvmrc`. |
| `- script:` | `- run:` | A shell command. |
| `- task: Cache@2` with `npm_config_cache` | `setup-node` with `cache: npm` | Cache npm's download folder keyed on `package-lock.json`, not `node_modules`, because `npm ci` deletes it anyway. |
| `condition: succeededOrFailed()` | `if: success() \|\| failure()` | Runs even after a failed step, but not when the run is cancelled (`always()` would also run then). |
| `- task: PublishTestResults@2` | a test reporter action | Shows each test in the run's Tests tab. |

### Test reports from Microsoft.Testing.Platform

- With the new runner (`"test": { "runner": "Microsoft.Testing.Platform" }` in `global.json`), the xUnit v3 test apps take their own report options: `dotnet test --solution ... --report-xunit-trx --results-directory <dir>` writes one TRX file per test project.
- TRX is the Visual Studio test result format, which `PublishTestResults@2` reads as `testResultsFormat: VSTest`.
- Vitest writes JUnit XML with `--reporter=default --reporter=junit --outputFile.junit=<file>`. Keeping `default` keeps the normal console output.

**Exercise:** make the Docker job wait for the two test jobs with `dependsOn: [Backend, Frontend]`, then compare the run's timeline with the parallel version. Which order would you keep, and why?

## Review fixes

A full code review of the repository found a few bugs. Each fix started with a failing test.

- **Tests must not read your machine's secrets.** `WebApplicationFactory` starts the API in Development, and Development loads `dotnet user-secrets`. With `Directory:Source=Graph` stored locally, 22 API tests failed, and with credentials stored they would have called a real tenant. `ApiFactory` now pins `Directory:Source=Demo` with `UseSetting`, so the tests behave the same on every machine. In Vitest terms, it's like a test reading your `.env.local`.
- **Degrade gracefully where it's safe, fail visibly where it isn't.** A photo error (for example `403` when `ProfilePhoto.Read.All` wasn't consented) now falls back to the identicon and logs a warning, because a missing avatar shouldn't break a signature. Errors when listing or finding people still surface as `500`, because a broken directory should be noticed.
- **`[LoggerMessage]` ↔ `console.warn`:** the attribute on a `partial` method makes the compiler generate the logging code, with the message template parsed once and `{StatusCode}` kept as a structured field that log tools can filter on. The log line doesn't include the user id, so no personal data ends up in logs.
- **Same rules for the list and for lookups.** The list filters `accountEnabled eq true`, but `GET /users/{id}` returns disabled accounts too. Selecting `accountEnabled` and checking it in the mapping keeps both paths consistent.
- **Validate data you turn into links.** `tel:` links now use only the part before the first letter (which cuts off `ext. 15`, `x15` and `wew. 15`), and a phone with no digits is left out, the same way an unsafe mail address is.
- **Separators belong to the pair, not to one side.** In the Compact template, ` | ` now sits in a section nested inside both `{{#mail}}` and `{{#phone}}`, so it only appears when both values exist.
