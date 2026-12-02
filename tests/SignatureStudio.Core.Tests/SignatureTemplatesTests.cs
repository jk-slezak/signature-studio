namespace SignatureStudio.Core.Tests;

public class SignatureTemplatesTests
{
    [Fact]
    public void Ships_three_templates_with_unique_ids_and_loaded_markup()
    {
        Assert.Equal(["classic", "compact", "accent"], SignatureTemplates.All.Select(template => template.Id));
        Assert.All(SignatureTemplates.All, template => Assert.False(string.IsNullOrWhiteSpace(template.Html)));
    }

    [Fact]
    public void Finds_template_by_id()
    {
        Assert.Equal("Compact", SignatureTemplates.Find("compact")?.Name);
    }

    [Fact]
    public void Returns_null_for_unknown_template_id()
    {
        Assert.Null(SignatureTemplates.Find("does-not-exist"));
    }
}
