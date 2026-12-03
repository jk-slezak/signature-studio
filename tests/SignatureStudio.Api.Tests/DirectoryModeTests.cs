using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using SignatureStudio.Api.Users;

namespace SignatureStudio.Api.Tests;

public class DirectoryModeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public void Graph_mode_refuses_to_start_outside_development()
    {
        using var production = factory.WithWebHostBuilder(builder => builder
            .UseEnvironment("Production")
            .UseSetting(DirectoryRegistration.SourceKey, nameof(DirectorySource.Graph)));

        var error = Assert.Throws<InvalidOperationException>(() => production.CreateClient());
        Assert.Equal(DirectoryRegistration.GraphOutsideDevelopmentMessage, error.Message);
    }

    [Fact]
    public void Graph_mode_requires_tenant_client_and_secret()
    {
        using var unconfigured = factory.WithWebHostBuilder(builder => builder
            .UseEnvironment("Development")
            .UseSetting(DirectoryRegistration.SourceKey, nameof(DirectorySource.Graph))
            .UseSetting("Graph:TenantId", string.Empty)
            .UseSetting("Graph:ClientId", string.Empty)
            .UseSetting("Graph:ClientSecret", string.Empty));

        var error = Assert.Throws<OptionsValidationException>(() => unconfigured.CreateClient());
        Assert.Equal(3, error.Failures.Count());
    }
}
