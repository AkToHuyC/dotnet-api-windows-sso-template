using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DotnetApiWindowsSsoTemplate.WebApi.Common.Converters;

public sealed class DateOnlyJsonConverter : JsonConverter<DateOnly>
{
    private static readonly string[] Formats =
    [
        "yyyy-MM-dd", // ISO (дефолт)
        "dd.MM.yyyy", // твой формат
        "yyyy.MM.dd" // на всякий
    ];

    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException("The JSON value is not in a supported DateOnly format.");
        var s = reader.GetString();
        if (string.IsNullOrWhiteSpace(s))
            return default;

        return DateOnly.TryParseExact(s, Formats, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var d)
            ? d
            : throw new JsonException("The JSON value is not in a supported DateOnly format.");
    }

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
}