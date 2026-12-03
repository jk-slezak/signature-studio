using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions;
using SignatureStudio.Api.Photos;
using SignatureStudio.Core;

namespace SignatureStudio.Api.Users.Graph;

public sealed partial class GraphDirectoryService(GraphServiceClient graph, ILogger<GraphDirectoryService> logger)
    : IDirectoryService
{
    public const int MaxUsers = 1000;
    public const int PageSize = 999;
    public const string EnabledAccountsFilter = "accountEnabled eq true";

    public static readonly string[] SelectedProperties =
        ["id", "displayName", "accountEnabled", "jobTitle", "department", "mail", "businessPhones", "mobilePhone"];

    public async Task<IReadOnlyList<DirectoryUser>> GetUsersAsync(CancellationToken cancellationToken)
    {
        var firstPage = await graph.Users.GetAsync(request =>
        {
            request.QueryParameters.Select = SelectedProperties;
            request.QueryParameters.Filter = EnabledAccountsFilter;
            request.QueryParameters.Top = PageSize;
        }, cancellationToken);

        if (firstPage is null)
        {
            return [];
        }

        var users = new List<DirectoryUser>();
        var pages = PageIterator<User, UserCollectionResponse>.CreatePageIterator(graph, firstPage, user =>
        {
            if (ToDirectoryUser(user) is { } directoryUser)
            {
                users.Add(directoryUser);
            }

            return users.Count < MaxUsers;
        });
        await pages.IterateAsync(cancellationToken);

        return [.. users.OrderBy(user => user.DisplayName, StringComparer.CurrentCulture)];
    }

    public async Task<DirectoryUser?> FindUserAsync(string id, CancellationToken cancellationToken)
    {
        if (!IsObjectId(id))
        {
            return null;
        }

        var user = await NullWhenNotFound(() => graph.Users[id].GetAsync(
            request => request.QueryParameters.Select = SelectedProperties,
            cancellationToken));

        return user is null ? null : ToDirectoryUser(user);
    }

    public async Task<UserPhoto?> GetPhotoAsync(string id, CancellationToken cancellationToken)
    {
        if (!IsObjectId(id))
        {
            return null;
        }

        await using var photo = await NullOnAnyError(() => graph.Users[id].Photo.Content.GetAsync(
            cancellationToken: cancellationToken));

        if (photo is null)
        {
            return null;
        }

        using var buffer = new MemoryStream();
        await photo.CopyToAsync(buffer, cancellationToken);
        var content = buffer.ToArray();

        return ImageContentType.Detect(content) is { } contentType ? new UserPhoto(content, contentType) : null;
    }

    private static bool IsObjectId(string id) => Guid.TryParseExact(id, "D", out _);

    private static DirectoryUser? ToDirectoryUser(User user) =>
        string.IsNullOrEmpty(user.Id) || string.IsNullOrWhiteSpace(user.DisplayName) || user.AccountEnabled == false
            ? null
            : new DirectoryUser(
                user.Id,
                user.DisplayName,
                user.JobTitle,
                user.Department,
                user.Mail,
                user.BusinessPhones?.FirstOrDefault());

    private static async Task<T?> NullWhenNotFound<T>(Func<Task<T?>> request)
        where T : class
    {
        try
        {
            return await request();
        }
        catch (ApiException error) when (error.ResponseStatusCode == StatusCodes.Status404NotFound)
        {
            return null;
        }
    }

    private async Task<T?> NullOnAnyError<T>(Func<Task<T?>> request)
        where T : class
    {
        try
        {
            return await NullWhenNotFound(request);
        }
        catch (ApiException error)
        {
            LogPhotoUnavailable(error.ResponseStatusCode);
            return null;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Graph returned {StatusCode} for a user photo, falling back to the identicon.")]
    private partial void LogPhotoUnavailable(int statusCode);
}
