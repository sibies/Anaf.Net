using System.Text.Json.Serialization;

namespace Anaf.Net.Bilant;

public sealed class BilantAnafResponse
{
    [JsonPropertyName("an")]
    public int An { get; init; }

    [JsonPropertyName("cui")]
    public long Cui { get; init; }

    [JsonPropertyName("deni")]
    public string? Denumire { get; init; }

    [JsonPropertyName("caen")]
    public int? Caen { get; init; }

    [JsonPropertyName("den_caen")]
    public string? DenumireCaen { get; init; }

    /// <summary>Indicatorii diferă după felul bilanțului.</summary>
    [JsonPropertyName("i")]
    public IReadOnlyList<IndicatorBilant>? Indicatori { get; init; }
}

public sealed class IndicatorBilant
{
    [JsonPropertyName("indicator")]
    public required string Cod { get; init; }

    [JsonPropertyName("val_indicator")]
    public long? Valoare { get; init; }

    [JsonPropertyName("val_den_indicator")]
    public string? Denumire { get; init; }
}
