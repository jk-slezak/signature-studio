using Microsoft.AspNetCore.Http.HttpResults;
using SignatureStudio.Api.Photos;
using SignatureStudio.Api.Problems;

namespace SignatureStudio.Api.Users;

public static class UserEndpoints
{
    public static RouteGroupBuilder MapUserEndpoints(this RouteGroupBuilder api)
    {
        var users = api.MapGroup("/users").WithTags("Users");

        users.MapGet("/", GetUsers).WithName("GetUsers");
        users.MapGet("/{id}/photo", GetUserPhoto).WithName("GetUserPhoto");

        return api;
    }

    private static async Task<Ok<UserDto[]>> GetUsers(
        IDirectoryService directory,
        PhotoUrls photoUrls,
        CancellationToken cancellationToken)
    {
        var users = await directory.GetUsersAsync(cancellationToken);

        return TypedResults.Ok(users.Select(user => UserDto.From(user, photoUrls.For(user.Id))).ToArray());
    }

    private static async Task<Results<FileContentHttpResult, ProblemHttpResult>> GetUserPhoto(
        string id,
        IDirectoryService directory,
        CancellationToken cancellationToken)
    {
        if (await directory.FindUserAsync(id, cancellationToken) is null)
        {
            return ApiProblems.UserNotFound(id);
        }

        var photo = await directory.GetPhotoAsync(id, cancellationToken)
            ?? new UserPhoto(Identicon.CreatePng(id), Identicon.ContentType);

        return TypedResults.File(photo.Content, photo.ContentType);
    }
}
