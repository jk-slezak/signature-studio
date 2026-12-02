namespace SignatureStudio.Core.Tests;

internal static class TestUsers
{
    public const string PhotoUrl = "https://signatures.example.com/api/users/u-1/photo";

    public static DirectoryUser Complete { get; } = new(
        Id: "u-1",
        DisplayName: "Ada Nowak",
        JobTitle: "Frontend Developer",
        Department: "Engineering",
        Mail: "ada.nowak@example.com",
        Phone: "+48 600 100 200");
}
