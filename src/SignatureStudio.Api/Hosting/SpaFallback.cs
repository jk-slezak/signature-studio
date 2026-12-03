namespace SignatureStudio.Api.Hosting;

public static class SpaFallback
{
    private const string IndexFile = "index.html";
    private const string Root = "/";
    private const string AnyPathOutsideApi = "{*path:nonfile:regex(^(?!api(/|$)))}";

    public static IEndpointRouteBuilder MapSpaFallback(this IEndpointRouteBuilder app)
    {
        app.MapFallbackToFile(Root, IndexFile);
        app.MapFallbackToFile(AnyPathOutsideApi, IndexFile);

        return app;
    }
}
