using SignatureStudio.Api.Health;
using SignatureStudio.Api.Hosting;
using SignatureStudio.Api.Signatures;
using SignatureStudio.Api.Templates;
using SignatureStudio.Api.Users;

const string ApiTitle = "Signature Studio API";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info.Title = ApiTitle;
    document.Info.Description = "Directory users, signature templates and email-client-safe signature rendering.";
    return Task.CompletedTask;
}));
builder.Services.AddProblemDetails();
builder.Services.AddValidation();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddOptions<PublicUrlOptions>()
    .BindConfiguration(PublicUrlOptions.SectionName)
    .Validate(options => options.HasValidBaseUrl(), $"{PublicUrlOptions.SectionName}:BaseUrl must be an absolute http or https URL.")
    .ValidateOnStart();
builder.Services.AddSingleton<PhotoUrls>();
builder.Services.AddSingleton<IDirectoryService, DemoDirectoryService>();

var app = builder.Build();

app.UseSecurityHeaders();
app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", ApiTitle));

app.MapStaticAssets();

app.MapGroup("/api")
    .MapHealthEndpoints()
    .MapUserEndpoints()
    .MapTemplateEndpoints()
    .MapSignatureEndpoints();

app.MapSpaFallback();

app.Run();
