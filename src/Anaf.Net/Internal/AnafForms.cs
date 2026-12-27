using System.Text.Json.Serialization;

namespace Anaf.Net.Internal;

internal sealed record CuiAnafRequest(
    [property: JsonPropertyName("cui")] long Cui,
    [property: JsonPropertyName("data")] DateOnly Data);

internal sealed record CerereInregistrataAnafResponse
{
    [JsonPropertyName("correlationId")]
    public required string CorrelationId { get; init; }
}
