using System.Text.RegularExpressions;

namespace SignatureStudio.Core;

public static partial class SignatureRenderer
{
    public static string Render(SignatureTemplate template, DirectoryUser user, string? photoUrl)
    {
        var phoneUri = ToPhoneUri(user.Phone);
        var values = new Dictionary<string, string?>
        {
            ["displayName"] = user.DisplayName,
            ["jobTitle"] = user.JobTitle,
            ["department"] = user.Department,
            ["mail"] = ToMailtoSafeAddress(user.Mail),
            ["phone"] = phoneUri is null ? null : user.Phone,
            ["phoneUri"] = phoneUri,
            ["photoUrl"] = photoUrl,
        };

        return TemplateEngine.Render(template.Html, values).Trim();
    }

    private static string? ToMailtoSafeAddress(string? mail) =>
        mail is not null && MailtoSafeAddressPattern().IsMatch(mail) ? mail : null;

    private static string? ToPhoneUri(string? phone)
    {
        var number = string.Concat((phone ?? string.Empty)
            .TakeWhile(c => !char.IsLetter(c))
            .Where(c => char.IsAsciiDigit(c) || c == '+'));

        return number.Any(char.IsAsciiDigit) ? "tel:" + number : null;
    }

    [GeneratedRegex(@"^[^\s@?&#%""<>]+@[^\s@?&#%""<>]+\z")]
    private static partial Regex MailtoSafeAddressPattern();
}
