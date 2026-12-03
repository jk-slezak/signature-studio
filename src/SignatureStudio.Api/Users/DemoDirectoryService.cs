using SignatureStudio.Core;

namespace SignatureStudio.Api.Users;

public sealed class DemoDirectoryService : IDirectoryService
{
    private static readonly IReadOnlyList<DirectoryUser> Users =
    [
        new("anna-kowalska", "Anna Kowalska", "Head of Marketing", "Marketing", "anna.kowalska@example.com", "+48 600 100 201"),
        new("daniel-okafor", "Daniel Okafor", "Sales Director", "Sales", "daniel.okafor@example.com", "+44 20 7946 0958"),
        new("ewa-mazur", "Ewa Mazur", "Office Manager", null, "ewa.mazur@example.com", "+48 600 100 210"),
        new("julia-zielinska", "Julia Zielińska", "HR Business Partner", "People", "julia.zielinska@example.com", "+48 600 100 206"),
        new("katarzyna-lewandowska", "Katarzyna Lewandowska", "Frontend Developer", "Engineering", "katarzyna.lewandowska@example.com", "+48 600 100 208"),
        new("lukas-becker", "Lukas Becker", "Support Specialist", "Customer Support", "lukas.becker@example.com", "+49 30 1234 5678"),
        new("marek-nowicki", "Marek Nowicki", "Senior Backend Developer", "Engineering", "marek.nowicki@example.com", "+48 600 100 202"),
        new("priya-raman", "Priya Raman", "QA Engineer", "Engineering", "priya.raman@example.com", null),
        new("sofia-lindqvist", "Sofia Lindqvist", "Product Designer", "Design", "sofia.lindqvist@example.com", "+46 70 123 45 67"),
        new("tomasz-wisniewski", "Tomasz Wiśniewski", "Customer Success Manager", "Customer Success", "tomasz.wisniewski@example.com", "+48 600 100 204"),
    ];

    public Task<IReadOnlyList<DirectoryUser>> GetUsersAsync(CancellationToken cancellationToken) =>
        Task.FromResult(Users);

    public Task<DirectoryUser?> FindUserAsync(string id, CancellationToken cancellationToken) =>
        Task.FromResult(Users.FirstOrDefault(user => user.Id == id));

    public Task<UserPhoto?> GetPhotoAsync(string id, CancellationToken cancellationToken) =>
        Task.FromResult<UserPhoto?>(null);
}
