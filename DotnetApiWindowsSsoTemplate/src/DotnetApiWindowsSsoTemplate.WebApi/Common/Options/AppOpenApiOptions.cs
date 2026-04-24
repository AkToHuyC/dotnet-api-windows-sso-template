namespace DotnetApiWindowsSsoTemplate.WebApi.Common.Options;

public sealed class AppOpenApiOptions
{
    public const string SectionName = "OpenApi";

    public bool Enabled { get; set; } = true;
    public string DocumentName { get; set; } = "v1";
    public string Title { get; set; } = "dotnet-api-windows-sso-template";
    public string Version { get; set; } = "v1";
    public string UiPath { get; set; } = "/docs";
    public string JsonPath { get; set; } = "/openapi/{documentName}.json";

    public string GetDocumentName()
    {
        return string.IsNullOrWhiteSpace(DocumentName) ? "v1" : DocumentName.Trim();
    }

    public string GetTitle()
    {
        return string.IsNullOrWhiteSpace(Title) ? "dotnet-api-windows-sso-template" : Title.Trim();
    }

    public string GetVersion()
    {
        return string.IsNullOrWhiteSpace(Version) ? "v1" : Version.Trim();
    }

    public string GetUiPath()
    {
        return NormalizeAbsolutePath(UiPath, "/docs");
    }

    public string GetJsonPath()
    {
        return NormalizeAbsolutePath(JsonPath, "/openapi/{documentName}.json");
    }

    public string GetResolvedJsonPath()
    {
        return GetJsonPath().Replace("{documentName}", GetDocumentName(), StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizeAbsolutePath(string? path, string fallback)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return fallback;
        }

        var normalized = path.Trim();
        return normalized.StartsWith('/') ? normalized : $"/{normalized}";
    }
}
