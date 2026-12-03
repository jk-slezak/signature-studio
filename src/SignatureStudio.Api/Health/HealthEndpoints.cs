using Microsoft.AspNetCore.Http.HttpResults;

namespace SignatureStudio.Api.Health;

public static class HealthEndpoints
{
    public static RouteGroupBuilder MapHealthEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/health", GetHealth)
            .WithTags("Health")
            .WithName("GetHealth");

        return api;
    }

    private static Ok<HealthResponse> GetHealth() => TypedResults.Ok(new HealthResponse("ok"));
}
