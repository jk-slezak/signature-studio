using System.Net;
using System.Text.Json;

namespace SignatureStudio.Api.Tests;

public class TemplateEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Get_templates_lists_built_in_templates_without_their_markup()
    {
        var response = await factory.CreateClient().GetAsync("/api/templates", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var templates = JsonSerializer.Deserialize<TemplateBody[]>(json, JsonSerializerOptions.Web);
        Assert.NotNull(templates);
        Assert.Equal(["classic", "compact", "accent"], templates.Select(template => template.Id));
        Assert.All(templates, template =>
        {
            Assert.False(string.IsNullOrWhiteSpace(template.Name));
            Assert.False(string.IsNullOrWhiteSpace(template.Description));
        });
        Assert.DoesNotContain("\"html\"", json);
    }

    private sealed record TemplateBody(string Id, string Name, string Description);
}
