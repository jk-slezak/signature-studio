using Microsoft.AspNetCore.Http.Extensions;

namespace SignatureStudio.Api.Users;

public static class PhotoUrls
{
    public static string For(HttpRequest request, string userId) =>
        UriHelper.BuildAbsolute(
            request.Scheme,
            request.Host,
            request.PathBase,
            $"/api/users/{Uri.EscapeDataString(userId)}/photo");
}
