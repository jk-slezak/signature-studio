using Microsoft.Extensions.Options;

namespace SignatureStudio.Api.Users;

public sealed class PhotoUrls(IOptions<PublicUrlOptions> options)
{
    private readonly string _baseUrl = (options.Value.BaseUrl
        ?? throw new InvalidOperationException($"{PublicUrlOptions.SectionName}:BaseUrl is not configured."))
        .AbsoluteUri.TrimEnd('/');

    public string For(string userId) => $"{_baseUrl}/api/users/{Uri.EscapeDataString(userId)}/photo";
}
