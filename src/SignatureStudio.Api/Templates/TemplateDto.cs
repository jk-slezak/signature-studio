using SignatureStudio.Core;

namespace SignatureStudio.Api.Templates;

public sealed record TemplateDto(string Id, string Name, string Description)
{
    public static TemplateDto From(SignatureTemplate template) =>
        new(template.Id, template.Name, template.Description);
}
