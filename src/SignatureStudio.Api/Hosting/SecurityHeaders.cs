using Microsoft.Extensions.Options;
using SignatureStudio.Api.Users;

namespace SignatureStudio.Api.Hosting;

public static class SecurityHeaders
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
    {
        var publicBaseUrl = app.ApplicationServices.GetRequiredService<IOptions<PublicUrlOptions>>().Value.RequiredBaseUrl;
        var contentSecurityPolicy = ContentSecurityPolicy.Build(publicBaseUrl);

        return app.Use(async (context, next) =>
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers.ContentSecurityPolicy = contentSecurityPolicy;
                headers.XContentTypeOptions = "nosniff";
                headers.XFrameOptions = "DENY";
                headers["Referrer-Policy"] = "no-referrer";
                return Task.CompletedTask;
            });

            await next(context);
        });
    }
}
