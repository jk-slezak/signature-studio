using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using SignatureStudio.Api.Users;

namespace SignatureStudio.Api.Tests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public const string ProblemJson = "application/problem+json";
    public const string PublicBaseUrl = "https://signatures.example.com";

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder
            .UseSetting("PublicUrl:BaseUrl", PublicBaseUrl)
            .UseSetting(DirectoryRegistration.SourceKey, nameof(DirectorySource.Demo));
}
