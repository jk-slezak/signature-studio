using System.Net;
using System.Text.Json;

namespace SignatureStudio.Api.Tests.Graph;

public sealed class FakeGraphHandler : HttpMessageHandler
{
    private readonly List<(Func<Uri, bool> Matches, Func<HttpResponseMessage> Respond)> _routes = [];

    public List<Uri> Requests { get; } = [];

    public FakeGraphHandler On(Func<Uri, bool> matches, Func<HttpResponseMessage> respond)
    {
        _routes.Add((matches, respond));
        return this;
    }

    public static HttpResponseMessage Json(object body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(JsonSerializer.Serialize(body), System.Text.Encoding.UTF8, "application/json") };

    public static HttpResponseMessage NotFound() =>
        Json(new { error = new { code = "Request_ResourceNotFound", message = "Not found." } }, HttpStatusCode.NotFound);

    public static HttpResponseMessage Bytes(byte[] content) =>
        new(HttpStatusCode.OK) { Content = new ByteArrayContent(content) };

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var uri = request.RequestUri!;
        Requests.Add(uri);

        var route = _routes.FirstOrDefault(candidate => candidate.Matches(uri));
        return route.Respond is null
            ? throw new InvalidOperationException($"Unexpected Graph request: {uri}")
            : Task.FromResult(route.Respond());
    }
}
