using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignatureStudio.Api.Signatures;

namespace SignatureStudio.Api.Tests;

public class SignatureEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Render_returns_signature_html_with_user_details_and_photo_url()
    {
        var response = await Render(new { userId = "anna-kowalska", templateId = "classic" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<RenderSignatureResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(body);
        Assert.StartsWith("<table", body.Html);
        Assert.Contains("Anna Kowalska", body.Html);
        Assert.Contains($"src=\"{ApiFactory.PublicBaseUrl}/api/users/anna-kowalska/photo\"", body.Html);
    }

    [Fact]
    public async Task Render_ignores_a_spoofed_host_header_in_the_photo_url()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Host = "evil.example";

        var response = await client.PostAsJsonAsync(
            "/api/signatures/render",
            new { userId = "anna-kowalska", templateId = "classic" },
            TestContext.Current.CancellationToken);

        var body = await response.Content.ReadFromJsonAsync<RenderSignatureResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(body);
        Assert.DoesNotContain("evil.example", body.Html);
    }

    [Fact]
    public async Task Render_with_too_long_id_returns_validation_problem()
    {
        var tooLongId = new string('a', RenderSignatureRequest.MaxIdLength + 1);

        var response = await Render(new { userId = tooLongId, templateId = "classic" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        Assert.NotNull(problem);
        Assert.Contains("UserId", problem.Errors.Keys, StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Render_with_unknown_template_returns_not_found_problem()
    {
        var response = await Render(new { userId = "anna-kowalska", templateId = "missing" });

        await AssertProblem(response, HttpStatusCode.NotFound, "Template not found");
    }

    [Fact]
    public async Task Render_with_unknown_user_returns_not_found_problem()
    {
        var response = await Render(new { userId = "nobody", templateId = "classic" });

        await AssertProblem(response, HttpStatusCode.NotFound, "User not found");
    }

    [Fact]
    public async Task Render_without_ids_returns_validation_problem_for_each_field()
    {
        var response = await Render(new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        Assert.NotNull(problem);
        Assert.Equal(["TemplateId", "UserId"], problem.Errors.Keys.Order(StringComparer.OrdinalIgnoreCase).ToArray(), StringComparer.OrdinalIgnoreCase);
    }

    private Task<HttpResponseMessage> Render(object body) =>
        factory.CreateClient().PostAsJsonAsync("/api/signatures/render", body, TestContext.Current.CancellationToken);

    private static async Task AssertProblem(HttpResponseMessage response, HttpStatusCode status, string title)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(ApiFactory.ProblemJson, response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
        Assert.Equal(title, problem?.Title);
    }
}
