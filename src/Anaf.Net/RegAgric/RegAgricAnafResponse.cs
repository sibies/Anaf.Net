using System.Text.Json.Serialization;
using Anaf.Net.Internal;

namespace Anaf.Net.RegAgric;

public sealed class RegAgricAnafResponse
{
    [JsonPropertyName("cui")]
    public required long Cui { get; init; }

    /// <summary>Ziua pentru care s-a făcut căutarea.</summary>
    [JsonPropertyName("data")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? Data { get; init; }

    [JsonPropertyName("denumire")]
    public string? Denumire { get; init; }

    [JsonPropertyName("adresa")]
    public string? Adresa { get; init; }

    /// <summary>Numărul de înmatriculare la Registrul Comerțului.</summary>
    [JsonPropertyName("nrRegCom")]
    public string? NrRegCom { get; init; }

    [JsonPropertyName("telefon")]
    public string? Telefon { get; init; }

    [JsonPropertyName("fax")]
    public string? Fax { get; init; }

    [JsonPropertyName("codPostal")]
    public string? CodPostal { get; init; }

    /// <summary>Actul de autorizare.</summary>
    [JsonPropertyName("act")]
    public string? Act { get; init; }

    [JsonPropertyName("stare_inregistrare")]
    public string? StareInregistrare { get; init; }

    /// <summary>Ziua înscrierii în registru.</summary>
    [JsonPropertyName("dataInceputRegAgric")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataInceput { get; init; }

    /// <summary>Ziua radierii din registru.</summary>
    [JsonPropertyName("dataAnulareRegAgric")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataAnulare { get; init; }

    /// <summary>Dacă era înscris în registru în ziua cerută.</summary>
    [JsonPropertyName("statusRegAgric")]
    public required bool Inregistrat { get; init; }
}
