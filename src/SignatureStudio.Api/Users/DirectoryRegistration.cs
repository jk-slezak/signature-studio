using Azure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using SignatureStudio.Api.Users.Graph;

namespace SignatureStudio.Api.Users;

public static class DirectoryRegistration
{
    public const string SourceKey = "Directory:Source";
    public const string GraphOutsideDevelopmentMessage =
        "Graph directory mode reads a real tenant without user sign-in, so it only runs in Development.";

    private static readonly string[] GraphScopes = ["https://graph.microsoft.com/.default"];

    public static IHostApplicationBuilder AddDirectory(this IHostApplicationBuilder builder)
    {
        var source = builder.Configuration.GetValue(SourceKey, DirectorySource.Demo);

        if (source == DirectorySource.Demo)
        {
            builder.Services.AddSingleton<IDirectoryService, DemoDirectoryService>();
            return builder;
        }

        if (!builder.Environment.IsDevelopment())
        {
            throw new InvalidOperationException(GraphOutsideDevelopmentMessage);
        }

        builder.Services.AddOptions<GraphOptions>()
            .BindConfiguration(GraphOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        builder.Services.AddSingleton(services =>
        {
            var options = services.GetRequiredService<IOptions<GraphOptions>>().Value;
            var credential = new ClientSecretCredential(options.TenantId, options.ClientId, options.ClientSecret);
            return new GraphServiceClient(credential, GraphScopes);
        });
        builder.Services.AddSingleton<IDirectoryService, GraphDirectoryService>();

        return builder;
    }
}
