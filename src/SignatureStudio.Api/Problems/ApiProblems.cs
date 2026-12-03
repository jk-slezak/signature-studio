using Microsoft.AspNetCore.Http.HttpResults;

namespace SignatureStudio.Api.Problems;

public static class ApiProblems
{
    public static ProblemHttpResult UserNotFound(string userId) =>
        NotFound("User not found", $"User '{userId}' does not exist in the directory.");

    public static ProblemHttpResult TemplateNotFound(string templateId) =>
        NotFound("Template not found", $"Template '{templateId}' does not exist.");

    private static ProblemHttpResult NotFound(string title, string detail) =>
        TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, title: title, detail: detail);
}
