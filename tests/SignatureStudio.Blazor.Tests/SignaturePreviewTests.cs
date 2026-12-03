using Bunit;
using SignatureStudio.Core;

namespace SignatureStudio.Blazor.Tests;

public sealed class SignaturePreviewTests : BunitContext
{
    private const string PhotoUrl = "https://signatures.example.com/api/users/ada-nowak/photo";

    private static readonly DirectoryUser Ada = new(
        "ada-nowak", "Ada Nowak", "Frontend Developer", "Engineering", "ada.nowak@example.com", "+48 600 100 200");

    public static TheoryData<string> TemplateIds => [.. SignatureTemplates.All.Select(template => template.Id)];

    [Theory]
    [MemberData(nameof(TemplateIds))]
    public void Previews_the_same_html_the_api_renders(string templateId)
    {
        var preview = RenderPreview(templateId, Ada);

        var expected = SignatureRenderer.Render(SignatureTemplates.Find(templateId)!, Ada, PhotoUrl);
        Assert.Equal(PreviewDocument.Wrap(expected), preview.Find("iframe").GetAttribute("srcdoc"));
    }

    [Fact]
    public void Isolates_the_preview_in_a_titled_sandboxed_iframe()
    {
        var iframe = RenderPreview("classic", Ada).Find("iframe");

        Assert.Equal(string.Empty, iframe.GetAttribute("sandbox"));
        Assert.Equal("Signature preview", iframe.GetAttribute("title"));
    }

    [Theory]
    [InlineData("does-not-exist", "Ada Nowak")]
    [InlineData(null, "Ada Nowak")]
    [InlineData("classic", null)]
    [InlineData("classic", "   ")]
    public void Renders_nothing_without_a_known_template_and_a_name(string? templateId, string? displayName)
    {
        var preview = Render<SignaturePreview>(parameters => parameters
            .Add(component => component.TemplateId, templateId)
            .Add(component => component.DisplayName, displayName));

        Assert.Empty(preview.FindAll("iframe"));
    }

    [Fact]
    public void Updates_the_preview_when_attributes_change()
    {
        var preview = RenderPreview("classic", Ada);

        preview.Render(parameters => parameters.Add(component => component.DisplayName, "Ben Carter"));

        var srcdoc = preview.Find("iframe").GetAttribute("srcdoc");
        Assert.Contains("Ben Carter", srcdoc);
        Assert.DoesNotContain("Ada Nowak", srcdoc);
    }

    private IRenderedComponent<SignaturePreview> RenderPreview(string templateId, DirectoryUser user) =>
        Render<SignaturePreview>(parameters => parameters
            .Add(component => component.TemplateId, templateId)
            .Add(component => component.UserId, user.Id)
            .Add(component => component.DisplayName, user.DisplayName)
            .Add(component => component.JobTitle, user.JobTitle)
            .Add(component => component.Department, user.Department)
            .Add(component => component.Mail, user.Mail)
            .Add(component => component.Phone, user.Phone)
            .Add(component => component.PhotoUrl, PhotoUrl));
}
