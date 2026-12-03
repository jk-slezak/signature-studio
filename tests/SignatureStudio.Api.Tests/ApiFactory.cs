using Microsoft.AspNetCore.Mvc.Testing;

namespace SignatureStudio.Api.Tests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public const string ProblemJson = "application/problem+json";
}
