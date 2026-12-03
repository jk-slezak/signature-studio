using SignatureStudio.Core;

namespace SignatureStudio.Api.Users;

public sealed record UserDto(
    string Id,
    string DisplayName,
    string? JobTitle,
    string? Department,
    string? Mail,
    string? Phone,
    string PhotoUrl)
{
    public static UserDto From(DirectoryUser user, string photoUrl) =>
        new(user.Id, user.DisplayName, user.JobTitle, user.Department, user.Mail, user.Phone, photoUrl);
}
