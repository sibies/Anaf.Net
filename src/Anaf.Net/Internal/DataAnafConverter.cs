using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Anaf.Net.Internal;

/// <summary>O zi scrisă „2026-12-24”; ANAF trimite un text gol când ziua lipsește.</summary>
internal sealed class DataAnafConverter : JsonConverter<DateOnly?>
{
    private const string Format = "yyyy-MM-dd";

    public override DateOnly? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = reader.GetString();
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        return DateOnly.TryParseExact(text.Trim(), Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data)
            ? data
            : throw new JsonException();
    }

    public override void Write(Utf8JsonWriter writer, DateOnly? value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value?.ToString(Format, CultureInfo.InvariantCulture));
    }
}
