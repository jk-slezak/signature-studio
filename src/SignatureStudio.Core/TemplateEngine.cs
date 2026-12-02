using System.Net;
using System.Text.RegularExpressions;

namespace SignatureStudio.Core;

public static partial class TemplateEngine
{
    public static string Render(string template, IReadOnlyDictionary<string, string?> values)
    {
        var withSectionsResolved = ResolveSections(template, values);

        return PlaceholderPattern().Replace(
            withSectionsResolved,
            match => WebUtility.HtmlEncode(GetValue(values, match.Groups["name"].Value) ?? string.Empty));
    }

    private static string ResolveSections(string template, IReadOnlyDictionary<string, string?> values) =>
        SectionPattern().Replace(template, match =>
        {
            var name = match.Groups["name"].Value;
            return string.IsNullOrWhiteSpace(GetValue(values, name))
                ? string.Empty
                : ResolveSections(match.Groups["content"].Value, values);
        });

    private static string? GetValue(IReadOnlyDictionary<string, string?> values, string name) =>
        values.TryGetValue(name, out var value)
            ? value
            : throw new KeyNotFoundException($"Template uses unknown placeholder '{name}'.");

    [GeneratedRegex(@"\{\{#(?<name>\w+)\}\}(?<content>.*?)\{\{/\k<name>\}\}", RegexOptions.Singleline)]
    private static partial Regex SectionPattern();

    [GeneratedRegex(@"\{\{(?<name>\w+)\}\}")]
    private static partial Regex PlaceholderPattern();
}
