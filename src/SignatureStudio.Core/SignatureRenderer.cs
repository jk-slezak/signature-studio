using System.Text.RegularExpressions;

namespace SignatureStudio.Core;

public static partial class SignatureRenderer
{
    public static string Render(SignatureTemplate template, DirectoryUser user, string? photoUrl)
    {
        var values = new Dictionary<string, string?>
        {
            ["displayName"] = user.DisplayName,
            ["jobTitle"] = user.JobTitle,
            ["department"] = user.Department,
            ["mail"] = ToMailtoSafeAddress(user.Mail),
            ["phone"] = user.Phone,
            ["phoneUri"] = ToPhoneUri(user.Phone),
            ["photoUrl"] = photoUrl,
        };

        return TemplateEngine.Render(template.Html, values).Trim();
    }

    private static string? ToMailtoSafeAddress(string? mail) =>
        mail is not null && MailtoSafeAddressPattern().IsMatch(mail) ? mail : null;

    private static string? ToPhoneUri(string? phone) =>
        string.IsNullOrWhiteSpace(phone)
            ? null
            : "tel:" + string.Concat(phone.Where(c => char.IsAsciiDigit(c) || c == '+'));

    [GeneratedRegex(@"^[^\s@?&#%""<>]+@[^\s@?&#%""<>]+\z")]
    private static partial Regex MailtoSafeAddressPattern();
}
