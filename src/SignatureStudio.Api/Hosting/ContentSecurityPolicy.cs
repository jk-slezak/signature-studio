namespace SignatureStudio.Api.Hosting;

public static class ContentSecurityPolicy
{
    public static string Build(Uri publicBaseUrl) => string.Join("; ",
        "default-src 'self'",
        "script-src 'self' 'wasm-unsafe-eval'",
        "style-src 'self'",
        "style-src-attr 'unsafe-inline'",
        $"img-src 'self' data: {publicBaseUrl.GetLeftPart(UriPartial.Authority)}",
        "connect-src 'self'",
        "object-src 'none'",
        "base-uri 'self'",
        "form-action 'self'",
        "frame-ancestors 'none'");
}
