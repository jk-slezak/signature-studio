using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Graph;
using Microsoft.Kiota.Abstractions.Authentication;
using SignatureStudio.Api.Photos;
using SignatureStudio.Api.Users.Graph;

namespace SignatureStudio.Api.Tests.Graph;

public sealed class GraphDirectoryServiceTests : IDisposable
{
    private const string AdaId = "6e7b768e-07e2-4810-8459-485f84f8f204";
    private const string BenId = "87d349ed-44d7-43e1-9a83-5f2406dee5bd";
    private const string NextPageUrl = "https://graph.microsoft.com/v1.0/users?$skiptoken=page-2";

    private static readonly byte[] JpegBytes = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10];

    private static readonly object Ada = new
    {
        id = AdaId,
        displayName = "Ada Nowak",
        jobTitle = "Frontend Developer",
        department = "Engineering",
        mail = "ada.nowak@contoso.com",
        businessPhones = new[] { "+48 600 100 200", "+48 600 100 299" },
        mobilePhone = "+48 700 000 000",
    };

    private static readonly object DisabledAda = new
    {
        id = AdaId,
        displayName = "Ada Nowak",
        accountEnabled = false,
    };

    private static readonly object Ben = new
    {
        id = BenId,
        displayName = "Ben Carter",
        jobTitle = (string?)null,
        department = (string?)null,
        mail = (string?)null,
        businessPhones = Array.Empty<string>(),
        mobilePhone = (string?)null,
    };

    private readonly FakeGraphHandler _handler = new();
    private readonly HttpClient _httpClient;
    private readonly GraphDirectoryService _directory;

    public GraphDirectoryServiceTests()
    {
        _httpClient = new HttpClient(_handler);
        _directory = new GraphDirectoryService(
            new GraphServiceClient(_httpClient, new AnonymousAuthenticationProvider()),
            NullLogger<GraphDirectoryService>.Instance);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
        _handler.Dispose();
    }

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Requests_only_enabled_accounts_and_the_properties_a_signature_needs()
    {
        _handler.On(IsUsersList, () => FakeGraphHandler.Json(UsersPage([Ada])));

        await _directory.GetUsersAsync(CancellationToken);

        var query = Uri.UnescapeDataString(Assert.Single(_handler.Requests).Query);
        Assert.Contains($"$select={string.Join(',', GraphDirectoryService.SelectedProperties)}", query);
        Assert.Contains($"$filter={GraphDirectoryService.EnabledAccountsFilter}", query);
        Assert.Contains($"$top={GraphDirectoryService.PageSize}", query);
    }

    [Fact]
    public async Task Maps_users_sorted_by_name_and_skips_entries_without_a_name()
    {
        var nameless = new { id = "0c5a4d5e-6a6f-4d3c-9b2b-2a7c9a1d0e11", displayName = (string?)null };
        _handler.On(IsUsersList, () => FakeGraphHandler.Json(UsersPage([Ben, nameless, Ada])));

        var users = await _directory.GetUsersAsync(CancellationToken);

        Assert.Equal(["Ada Nowak", "Ben Carter"], users.Select(user => user.DisplayName));
        var ada = users[0];
        Assert.Equal(AdaId, ada.Id);
        Assert.Equal("Frontend Developer", ada.JobTitle);
        Assert.Equal("Engineering", ada.Department);
        Assert.Equal("ada.nowak@contoso.com", ada.Mail);
        Assert.Equal("+48 600 100 200", ada.Phone);
        Assert.Null(users[1].Phone);
    }

    [Fact]
    public async Task Follows_next_links_until_the_last_page()
    {
        _handler
            .On(uri => uri.Query.Contains("skiptoken", StringComparison.Ordinal), () => FakeGraphHandler.Json(UsersPage([Ben])))
            .On(IsUsersList, () => FakeGraphHandler.Json(UsersPage([Ada], NextPageUrl)));

        var users = await _directory.GetUsersAsync(CancellationToken);

        Assert.Equal(2, _handler.Requests.Count);
        Assert.Equal([AdaId, BenId], users.Select(user => user.Id));
    }

    [Fact]
    public async Task Finds_a_user_by_object_id()
    {
        _handler.On(uri => uri.AbsolutePath == $"/v1.0/users/{AdaId}", () => FakeGraphHandler.Json(Ada));

        var user = await _directory.FindUserAsync(AdaId, CancellationToken);

        Assert.Equal("Ada Nowak", user?.DisplayName);
    }

    [Fact]
    public async Task Does_not_find_a_disabled_account()
    {
        _handler.On(uri => uri.AbsolutePath == $"/v1.0/users/{AdaId}", () => FakeGraphHandler.Json(DisabledAda));

        Assert.Null(await _directory.FindUserAsync(AdaId, CancellationToken));
    }

    [Fact]
    public async Task Returns_no_user_when_graph_does_not_know_the_id()
    {
        _handler.On(_ => true, FakeGraphHandler.NotFound);

        Assert.Null(await _directory.FindUserAsync(AdaId, CancellationToken));
    }

    [Theory]
    [InlineData("..")]
    [InlineData("../groups")]
    [InlineData("anna-kowalska")]
    [InlineData("{6e7b768e-07e2-4810-8459-485f84f8f204}")]
    public async Task Rejects_ids_that_are_not_object_ids_without_calling_graph(string id)
    {
        Assert.Null(await _directory.FindUserAsync(id, CancellationToken));
        Assert.Null(await _directory.GetPhotoAsync(id, CancellationToken));
        Assert.Empty(_handler.Requests);
    }

    [Fact]
    public async Task Returns_a_jpeg_photo_with_its_content_type()
    {
        _handler.On(uri => uri.AbsolutePath == $"/v1.0/users/{AdaId}/photo/$value", () => FakeGraphHandler.Bytes(JpegBytes));

        var photo = await _directory.GetPhotoAsync(AdaId, CancellationToken);

        Assert.NotNull(photo);
        Assert.Equal(ImageContentType.Jpeg, photo.ContentType);
        Assert.Equal(JpegBytes, photo.Content);
    }

    [Fact]
    public async Task Returns_no_photo_when_the_user_has_none()
    {
        _handler.On(_ => true, FakeGraphHandler.NotFound);

        Assert.Null(await _directory.GetPhotoAsync(AdaId, CancellationToken));
    }

    [Fact]
    public async Task Returns_no_photo_when_graph_refuses_access()
    {
        _handler.On(_ => true, () => FakeGraphHandler.Error(HttpStatusCode.Forbidden));

        Assert.Null(await _directory.GetPhotoAsync(AdaId, CancellationToken));
    }

    [Fact]
    public async Task Returns_no_photo_when_the_bytes_are_not_an_image()
    {
        _handler.On(_ => true, () => FakeGraphHandler.Bytes("<script>alert(1)</script>"u8.ToArray()));

        Assert.Null(await _directory.GetPhotoAsync(AdaId, CancellationToken));
    }

    private static bool IsUsersList(Uri uri) => uri.AbsolutePath == "/v1.0/users";

    private static Dictionary<string, object> UsersPage(object[] users, string? nextLink = null)
    {
        var page = new Dictionary<string, object> { ["value"] = users };
        if (nextLink is not null)
        {
            page["@odata.nextLink"] = nextLink;
        }

        return page;
    }
}
