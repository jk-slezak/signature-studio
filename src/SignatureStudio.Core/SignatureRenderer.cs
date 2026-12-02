namespace SignatureStudio.Core;

public static class SignatureRenderer
{
    public static string Render(SignatureTemplate template, DirectoryUser user, string? photoUrl)
    {
        var values = new Dictionary<string, string?>
        {
            ["displayName"] = user.DisplayName,
            ["jobTitle"] = user.JobTitle,
            ["department"] = user.Department,
            ["mail"] = user.Mail,
            ["phone"] = user.Phone,
            ["phoneUri"] = ToPhoneUri(user.Phone),
            ["photoUrl"] = photoUrl,
        };

        return TemplateEngine.Render(template.Html, values).Trim();
    }

    private static string? ToPhoneUri(string? phone) =>
        string.IsNullOrWhiteSpace(phone)
            ? null
            : "tel:" + string.Concat(phone.Where(c => char.IsAsciiDigit(c) || c == '+'));
}
