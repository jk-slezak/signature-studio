using Microsoft.AspNetCore.Http.HttpResults;
using SignatureStudio.Core;

namespace SignatureStudio.Api.Templates;

public static class TemplateEndpoints
{
    public static RouteGroupBuilder MapTemplateEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/templates", GetTemplates)
            .WithTags("Templates")
            .WithName("GetTemplates");

        return api;
    }

    private static Ok<TemplateDto[]> GetTemplates() =>
        TypedResults.Ok(SignatureTemplates.All.Select(TemplateDto.From).ToArray());
}
