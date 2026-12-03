namespace SignatureStudio.Api.Users;

public sealed class PublicUrlOptions
{
    public const string SectionName = "PublicUrl";

    public Uri? BaseUrl { get; set; }

    public Uri RequiredBaseUrl =>
        BaseUrl ?? throw new InvalidOperationException($"{SectionName}:BaseUrl is not configured.");

    public bool HasValidBaseUrl() => BaseUrl is { IsAbsoluteUri: true, Scheme: "http" or "https" };
}
