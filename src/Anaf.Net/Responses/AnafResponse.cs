using System.Text.Json.Serialization;
using Anaf.Net.Internal;

namespace Anaf.Net.Responses;

/// <summary>Răspunsul la o cerere cu mai multe coduri fiscale.</summary>
public sealed class AnafResponse<T>
{
    [JsonPropertyName("found")]
    public required IReadOnlyList<T> Found { get; init; }

    /// <summary>Codurile fiscale pe care ANAF nu le știe.</summary>
    [JsonPropertyName("notFound")]
    [JsonConverter(typeof(CuiListConverter))]
    public IReadOnlyList<long> NotFound { get; set; } = [];
}
