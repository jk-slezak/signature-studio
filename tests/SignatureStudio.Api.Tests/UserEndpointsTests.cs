using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using SignatureStudio.Api.Users;

namespace SignatureStudio.Api.Tests;

public class UserEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    [Fact]
    public async Task Get_users_returns_demo_directory_with_absolute_photo_urls()
    {
        var client = factory.CreateClient();

        var users = await client.GetFromJsonAsync<UserDto[]>("/api/users", TestContext.Current.CancellationToken);

        Assert.NotNull(users);
        Assert.Equal(10, users.Length);
        var anna = Assert.Single(users, user => user.Id == "anna-kowalska");
        Assert.Equal("Head of Marketing", anna.JobTitle);
        Assert.Equal($"{ApiFactory.PublicBaseUrl}/api/users/anna-kowalska/photo", anna.PhotoUrl);
    }

    [Fact]
    public async Task Photo_urls_ignore_a_spoofed_host_header()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Host = "evil.example";

        var users = await client.GetFromJsonAsync<UserDto[]>("/api/users", TestContext.Current.CancellationToken);

        Assert.NotNull(users);
        Assert.All(users, user => Assert.StartsWith($"{ApiFactory.PublicBaseUrl}/api/users/", user.PhotoUrl));
    }

    [Fact]
    public async Task Get_user_photo_returns_png_image()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/users/anna-kowalska/photo", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("image/png", response.Content.Headers.ContentType?.MediaType);
        var bytes = await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken);
        Assert.Equal(PngSignature, bytes[..PngSignature.Length]);
    }

    [Fact]
    public async Task Get_photo_of_unknown_user_returns_not_found_problem()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/users/nobody/photo", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ApiFactory.ProblemJson, response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
        Assert.Equal("User not found", problem?.Title);
    }
}
