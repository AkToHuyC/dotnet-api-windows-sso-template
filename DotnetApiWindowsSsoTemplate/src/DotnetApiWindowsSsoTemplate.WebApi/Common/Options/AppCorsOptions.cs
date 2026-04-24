namespace DotnetApiWindowsSsoTemplate.WebApi.Common.Options;

public sealed class AppCorsOptions
{
    public const string SectionName = "Cors";

    public bool Enabled { get; set; }
    public bool AllowCredentials { get; set; } = true;
    public string[] AllowedOrigins { get; set; } = [];
    public string[] AllowedMethods { get; set; } =
    [
        "GET",
        "POST",
        "PUT",
        "PATCH",
        "DELETE",
        "OPTIONS",
    ];
    public string[] AllowedHeaders { get; set; } =
    [
        "Accept",
        "Authorization",
        "Content-Type",
        "X-Requested-With",
    ];

    public string[] GetAllowedOrigins()
    {
        return Normalize(AllowedOrigins);
    }

    public string[] GetAllowedMethods()
    {
        return Normalize(AllowedMethods);
    }

    public string[] GetAllowedHeaders()
    {
        return Normalize(AllowedHeaders);
    }

    private static string[] Normalize(IEnumerable<string>? values)
    {
        return values?
            .Select(value => value.Trim())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray()
            ?? [];
    }
}
