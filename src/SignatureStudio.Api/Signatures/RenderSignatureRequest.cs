using System.ComponentModel.DataAnnotations;

namespace SignatureStudio.Api.Signatures;

public sealed record RenderSignatureRequest([Required] string UserId, [Required] string TemplateId);

public sealed record RenderSignatureResponse(string Html);
