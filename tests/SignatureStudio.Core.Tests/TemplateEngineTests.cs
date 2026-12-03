namespace SignatureStudio.Core.Tests;

public class TemplateEngineTests
{
    [Fact]
    public void Replaces_placeholder_with_its_value()
    {
        var html = TemplateEngine.Render("<b>{{name}}</b>", Values(("name", "Ada")));

        Assert.Equal("<b>Ada</b>", html);
    }

    [Fact]
    public void Html_encodes_values_so_directory_data_cannot_inject_markup()
    {
        var html = TemplateEngine.Render(
            "<a title=\"{{name}}\">{{name}}</a>",
            Values(("name", "<script>alert(\"x\")</script>")));

        Assert.DoesNotContain("<script>", html);
        Assert.Equal(
            "<a title=\"&lt;script&gt;alert(&quot;x&quot;)&lt;/script&gt;\">&lt;script&gt;alert(&quot;x&quot;)&lt;/script&gt;</a>",
            html);
    }

    [Fact]
    public void Renders_missing_value_as_empty_text()
    {
        var html = TemplateEngine.Render("[{{name}}]", Values(("name", null)));

        Assert.Equal("[]", html);
    }

    [Fact]
    public void Keeps_section_content_when_value_is_present()
    {
        var html = TemplateEngine.Render("{{#phone}}Tel: {{phone}}{{/phone}}", Values(("phone", "123")));

        Assert.Equal("Tel: 123", html);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Removes_section_when_value_is_missing(string? phone)
    {
        var html = TemplateEngine.Render("A{{#phone}}Tel: {{phone}}{{/phone}}B", Values(("phone", phone)));

        Assert.Equal("AB", html);
    }

    [Fact]
    public void Resolves_sections_nested_inside_other_sections()
    {
        var template = "{{#title}}{{title}}{{#team}} / {{team}}{{/team}}{{/title}}";

        Assert.Equal("Dev / Web", TemplateEngine.Render(template, Values(("title", "Dev"), ("team", "Web"))));
        Assert.Equal("Dev", TemplateEngine.Render(template, Values(("title", "Dev"), ("team", null))));
        Assert.Equal("", TemplateEngine.Render(template, Values(("title", null), ("team", "Web"))));
    }

    [Fact]
    public void Does_not_expand_placeholders_that_appear_inside_values()
    {
        var html = TemplateEngine.Render("{{name}}", Values(("name", "{{secret}}"), ("secret", "leaked")));

        Assert.Equal("{{secret}}", html);
    }

    [Fact]
    public void Throws_for_unknown_placeholder()
    {
        var exception = Assert.Throws<KeyNotFoundException>(() => TemplateEngine.Render("{{missing}}", Values()));

        Assert.Contains("missing", exception.Message);
    }

    private static Dictionary<string, string?> Values(params (string Key, string? Value)[] pairs) =>
        pairs.ToDictionary(pair => pair.Key, pair => pair.Value);
}
