using System.ComponentModel.DataAnnotations;

namespace SignatureStudio.Api.Signatures;

public sealed record RenderSignatureRequest(
    [Required, StringLength(RenderSignatureRequest.MaxIdLength)] string UserId,
    [Required, StringLength(RenderSignatureRequest.MaxIdLength)] string TemplateId)
{
    public const int MaxIdLength = 128;
}
