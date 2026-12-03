using System.Net;
using System.Text;
using System.Text.Json;

namespace SignatureStudio.Api.Tests;

public class ApiConventionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Unknown_api_path_returns_problem_json_instead_of_the_spa()
    {
        var response = await factory.CreateClient().GetAsync("/api/does-not-exist", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ApiFactory.ProblemJson, response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Malformed_json_body_returns_bad_request_problem()
    {
        using var content = new StringContent("{not json", Encoding.UTF8, "application/json");

        var response = await factory.CreateClient().PostAsync("/api/signatures/render", content, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(ApiFactory.ProblemJson, response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Body_without_json_content_type_returns_unsupported_media_type()
    {
        using var content = new StringContent("userId=anna-kowalska", Encoding.UTF8, "text/plain");

        var response = await factory.CreateClient().PostAsync("/api/signatures/render", content, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Fact]
    public async Task OpenApi_document_describes_the_public_endpoints()
    {
        var json = await factory.CreateClient().GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken);

        var paths = JsonDocument.Parse(json).RootElement.GetProperty("paths").EnumerateObject().Select(path => path.Name);
        Assert.Superset(
            new HashSet<string> { "/api/health", "/api/users", "/api/users/{id}/photo", "/api/templates", "/api/signatures/render" },
            paths.ToHashSet());
    }

    [Fact]
    public async Task Swagger_ui_is_served()
    {
        var response = await factory.CreateClient().GetAsync("/swagger/index.html", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }
}
