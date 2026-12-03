namespace SignatureStudio.Blazor;

public static class PreviewDocument
{
    public static string Wrap(string signatureHtml) =>
        $"""<!doctype html><html><head><meta charset="utf-8"></head><body style="margin:16px">{signatureHtml}</body></html>""";
}
