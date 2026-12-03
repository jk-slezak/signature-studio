using Microsoft.AspNetCore.Http.HttpResults;
using SignatureStudio.Api.Problems;
using SignatureStudio.Api.Users;
using SignatureStudio.Core;

namespace SignatureStudio.Api.Signatures;

public static class SignatureEndpoints
{
    public static RouteGroupBuilder MapSignatureEndpoints(this RouteGroupBuilder api)
    {
        api.MapPost("/signatures/render", RenderSignature)
            .WithTags("Signatures")
            .WithName("RenderSignature")
            .ProducesValidationProblem();

        return api;
    }

    private static async Task<Results<Ok<RenderSignatureResponse>, ProblemHttpResult>> RenderSignature(
        RenderSignatureRequest body,
        IDirectoryService directory,
        HttpRequest request,
        CancellationToken cancellationToken)
    {
        var template = SignatureTemplates.Find(body.TemplateId);
        if (template is null)
        {
            return ApiProblems.TemplateNotFound(body.TemplateId);
        }

        var user = await directory.FindUserAsync(body.UserId, cancellationToken);
        if (user is null)
        {
            return ApiProblems.UserNotFound(body.UserId);
        }

        var html = SignatureRenderer.Render(template, user, PhotoUrls.For(request, user.Id));

        return TypedResults.Ok(new RenderSignatureResponse(html));
    }
}
