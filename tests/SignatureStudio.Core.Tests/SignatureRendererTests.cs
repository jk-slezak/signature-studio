namespace SignatureStudio.Core.Tests;

public class SignatureRendererTests
{
    public static TheoryData<string> TemplateIds => [.. SignatureTemplates.All.Select(template => template.Id)];

    [Theory]
    [MemberData(nameof(TemplateIds))]
    public void Fills_every_placeholder_for_a_complete_user(string templateId)
    {
        var html = Render(templateId, TestUsers.Complete, TestUsers.PhotoUrl);

        Assert.DoesNotContain("{{", html);
        Assert.Contains("Ada Nowak", html);
        Assert.Contains("mailto:ada.nowak@example.com", html);
    }

    [Theory]
    [MemberData(nameof(TemplateIds))]
    public void Produces_email_client_safe_markup(string templateId)
    {
        var html = Render(templateId, TestUsers.Complete, TestUsers.PhotoUrl);

        Assert.StartsWith("<table role=\"presentation\"", html);
        Assert.DoesNotContain("<style", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<script", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<link", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("class=", html, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Builds_tel_link_from_phone_number_digits()
    {
        var html = Render("classic", TestUsers.Complete, TestUsers.PhotoUrl);

        Assert.Contains("href=\"tel:+48600100200\"", html);
    }

    [Fact]
    public void Links_a_plain_mail_address_with_mailto()
    {
        var html = Render("classic", TestUsers.Complete, TestUsers.PhotoUrl);

        Assert.Contains("href=\"mailto:ada.nowak@example.com\"", html);
    }

    [Theory]
    [InlineData("ada?cc=spy@example.com")]
    [InlineData("ada@example.com?bcc=spy")]
    [InlineData("ada@example.com&body=hi")]
    [InlineData("ada@example.com#spy")]
    [InlineData("ada@example.com\n")]
    [InlineData("ada nowak@example.com")]
    public void Omits_mail_that_could_inject_mailto_parameters(string mail)
    {
        var html = Render("classic", TestUsers.Complete with { Mail = mail }, TestUsers.PhotoUrl);

        Assert.DoesNotContain("mailto:", html);
        Assert.DoesNotContain("spy", html);
    }

    [Fact]
    public void Omits_photo_when_user_has_no_photo_url()
    {
        var html = Render("classic", TestUsers.Complete, photoUrl: null);

        Assert.DoesNotContain("<img", html);
    }

    [Fact]
    public void Omits_phone_line_when_user_has_no_phone()
    {
        var html = Render("classic", TestUsers.Complete with { Phone = null }, TestUsers.PhotoUrl);

        Assert.DoesNotContain("tel:", html);
    }

    [Theory]
    [InlineData("n/a")]
    [InlineData("-")]
    [InlineData("ext. 15")]
    public void Omits_phone_line_when_phone_has_no_digits_before_any_text(string phone)
    {
        var html = Render("classic", TestUsers.Complete with { Phone = phone }, TestUsers.PhotoUrl);

        Assert.DoesNotContain("tel:", html);
        Assert.DoesNotContain($">{phone}</a>", html);
    }

    [Theory]
    [InlineData("+48 600 100 200 ext. 15")]
    [InlineData("+48 600 100 200 x15")]
    [InlineData("+48 600 100 200 wew. 15")]
    public void Leaves_the_extension_out_of_the_tel_link(string phone)
    {
        var html = Render("classic", TestUsers.Complete with { Phone = phone }, TestUsers.PhotoUrl);

        Assert.Contains("href=\"tel:+48600100200\"", html);
        Assert.Contains($">{phone}</a>", html);
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    public void Compact_separates_mail_and_phone_only_when_both_exist(bool hasMail, bool hasPhone, bool expectSeparator)
    {
        var user = TestUsers.Complete with
        {
            Mail = hasMail ? TestUsers.Complete.Mail : null,
            Phone = hasPhone ? TestUsers.Complete.Phone : null,
        };

        var html = Render("compact", user, TestUsers.PhotoUrl);

        Assert.Equal(expectSeparator, html.Contains("> | </span>", StringComparison.Ordinal));
    }

    private static string Render(string templateId, DirectoryUser user, string? photoUrl)
    {
        var template = SignatureTemplates.Find(templateId);
        Assert.NotNull(template);

        return SignatureRenderer.Render(template, user, photoUrl);
    }
}
