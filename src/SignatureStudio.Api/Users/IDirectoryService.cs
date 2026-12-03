using SignatureStudio.Core;

namespace SignatureStudio.Api.Users;

public interface IDirectoryService
{
    Task<IReadOnlyList<DirectoryUser>> GetUsersAsync(CancellationToken cancellationToken);

    Task<DirectoryUser?> FindUserAsync(string id, CancellationToken cancellationToken);

    Task<UserPhoto?> GetPhotoAsync(string id, CancellationToken cancellationToken);
}

public sealed record UserPhoto(byte[] Content, string ContentType);
