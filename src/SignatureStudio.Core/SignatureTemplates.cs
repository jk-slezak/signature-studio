namespace SignatureStudio.Core;

public static class SignatureTemplates
{
    public static IReadOnlyList<SignatureTemplate> All { get; } =
    [
        Load("classic", "Classic", "Photo on the left, full contact details on the right."),
        Load("compact", "Compact", "Two lines without a photo, good for replies and forwards."),
        Load("accent", "Accent", "Brand-colored accent bar with a highlighted name."),
    ];

    public static SignatureTemplate? Find(string id) =>
        All.FirstOrDefault(template => template.Id == id);

    private static SignatureTemplate Load(string id, string name, string description)
    {
        var resourceName = $"Templates.{id}.html";
        using var stream = typeof(SignatureTemplates).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded template '{resourceName}' was not found.");
        using var reader = new StreamReader(stream);

        return new SignatureTemplate(id, name, description, reader.ReadToEnd());
    }
}
