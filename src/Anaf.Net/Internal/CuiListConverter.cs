using System.Text.Json;
using System.Text.Json.Serialization;

namespace Anaf.Net.Internal;

/// <summary>Codurile negăsite: fiecare serviciu le scrie altfel, ca număr, ca text sau ca obiect cu câmpul „cui”.</summary>
internal sealed class CuiListConverter : JsonConverter<IReadOnlyList<long>>
{
    public override IReadOnlyList<long> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var list = JsonDocument.ParseValue(ref reader);
        return list.RootElement.ValueKind == JsonValueKind.Array
            ? list.RootElement.EnumerateArray().Select(ReadCui).ToArray()
            : throw new JsonException();
    }

    public override void Write(Utf8JsonWriter writer, IReadOnlyList<long> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var cui in value)
        {
            writer.WriteNumberValue(cui);
        }

        writer.WriteEndArray();
    }

    private static long ReadCui(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty("cui", out var cui))
        {
            element = cui;
        }

        return long.TryParse(element.ToString(), out var value) ? value : throw new JsonException();
    }
}
