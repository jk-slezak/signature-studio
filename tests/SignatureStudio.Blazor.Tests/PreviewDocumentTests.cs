namespace SignatureStudio.Blazor.Tests;

public class PreviewDocumentTests
{
    [Fact]
    public void Wraps_the_signature_in_a_standards_mode_document()
    {
        var document = PreviewDocument.Wrap("<table role=\"presentation\"></table>");

        Assert.StartsWith("<!doctype html>", document);
        Assert.Contains("<meta charset=\"utf-8\">", document);
        Assert.Contains("<table role=\"presentation\"></table>", document);
    }
}
