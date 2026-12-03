using SignatureStudio.Api.Hosting;

namespace SignatureStudio.Api.Tests;

public class ContentSecurityPolicyTests
{
    private readonly string _policy = ContentSecurityPolicy.Build(new Uri("https://cdn.example.com/signatures/"));

    [Fact]
    public void Allows_webassembly_but_no_inline_or_evaluated_script()
    {
        Assert.Contains("script-src 'self' 'wasm-unsafe-eval';", _policy);
        Assert.DoesNotContain("'unsafe-eval'", _policy);
        Assert.DoesNotContain("script-src 'self' 'unsafe-inline'", _policy);
    }

    [Fact]
    public void Allows_signature_photos_from_the_public_origin_only()
    {
        Assert.Contains("img-src 'self' data: https://cdn.example.com;", _policy);
    }

    [Fact]
    public void Allows_inline_style_attributes_of_email_html_but_not_style_elements()
    {
        Assert.Contains("style-src 'self';", _policy);
        Assert.Contains("style-src-attr 'unsafe-inline';", _policy);
    }

    [Fact]
    public void Forbids_framing_and_plugins()
    {
        Assert.Contains("frame-ancestors 'none'", _policy);
        Assert.Contains("object-src 'none'", _policy);
    }
}
