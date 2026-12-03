using SignatureStudio.Api.Signatures;
using SignatureStudio.Api.Templates;
using SignatureStudio.Api.Users;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info.Title = "Signature Studio API";
    document.Info.Description = "Directory users, signature templates and email-client-safe signature rendering.";
    return Task.CompletedTask;
}));
builder.Services.AddProblemDetails();
builder.Services.AddValidation();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddSingleton<IDirectoryService, DemoDirectoryService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Signature Studio API"));

app.MapStaticAssets();

var api = app.MapGroup("/api");
api.MapGet("/health", () => TypedResults.Ok(new HealthResponse("ok")))
    .WithTags("Health")
    .WithName("GetHealth");
api.MapUserEndpoints();
api.MapTemplateEndpoints();
api.MapSignatureEndpoints();

app.MapFallbackToFile(SpaRoutes.Root, "index.html");
app.MapFallbackToFile(SpaRoutes.AnyPathOutsideApi, "index.html");

app.Run();

record HealthResponse(string Status);

static class SpaRoutes
{
    public const string Root = "/";
    public const string AnyPathOutsideApi = "{*path:nonfile:regex(^(?!api(/|$)))}";
}
