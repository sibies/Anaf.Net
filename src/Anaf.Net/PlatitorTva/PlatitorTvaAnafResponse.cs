using System.Text.Json.Serialization;
using Anaf.Net.Internal;

namespace Anaf.Net.PlatitorTva;

/// <summary>Un contribuabil. Câmpurile care lipsesc la ANAF vin ca text gol sau ca <see langword="null"/>.</summary>
public sealed class PlatitorTvaAnafResponse
{
    [JsonPropertyName("date_generale")]
    public required DateGenerale DateGenerale { get; init; }

    [JsonPropertyName("inregistrare_scop_Tva")]
    public required InregistrareScopTva InregistrareScopTva { get; init; }

    [JsonPropertyName("inregistrare_RTVAI")]
    public required InregistrareRtvai InregistrareRtvai { get; init; }

    [JsonPropertyName("stare_inactiv")]
    public required StareInactiv StareInactiv { get; init; }

    [JsonPropertyName("inregistrare_SplitTVA")]
    public required InregistrareSplitTva InregistrareSplitTva { get; init; }

    [JsonPropertyName("adresa_sediu_social")]
    public AdresaSediuSocial? AdresaSediuSocial { get; init; }

    [JsonPropertyName("adresa_domiciliu_fiscal")]
    public AdresaDomiciliuFiscal? AdresaDomiciliuFiscal { get; init; }
}

public sealed class AdresaDomiciliuFiscal
{
    [JsonPropertyName("ddenumire_Strada")]
    public string? DdenumireStrada { get; init; }

    [JsonPropertyName("dnumar_Strada")]
    public string? DnumarStrada { get; init; }

    [JsonPropertyName("ddenumire_Localitate")]
    public string? DdenumireLocalitate { get; init; }

    [JsonPropertyName("dcod_Localitate")]
    public string? DcodLocalitate { get; init; }

    [JsonPropertyName("ddenumire_Judet")]
    public string? DdenumireJudet { get; init; }

    [JsonPropertyName("dcod_Judet")]
    public string? DcodJudet { get; init; }

    [JsonPropertyName("dcod_JudetAuto")]
    public string? DcodJudetAuto { get; init; }

    [JsonPropertyName("dtara")]
    public string? Dtara { get; init; }

    [JsonPropertyName("ddetalii_Adresa")]
    public string? DdetaliiAdresa { get; init; }

    [JsonPropertyName("dcod_Postal")]
    public string? DcodPostal { get; init; }
}

public sealed class AdresaSediuSocial
{
    [JsonPropertyName("sdenumire_Strada")]
    public string? SdenumireStrada { get; init; }

    [JsonPropertyName("snumar_Strada")]
    public string? SnumarStrada { get; init; }

    [JsonPropertyName("sdenumire_Localitate")]
    public string? SdenumireLocalitate { get; init; }

    [JsonPropertyName("scod_Localitate")]
    public string? ScodLocalitate { get; init; }

    [JsonPropertyName("sdenumire_Judet")]
    public string? SdenumireJudet { get; init; }

    [JsonPropertyName("scod_Judet")]
    public string? ScodJudet { get; init; }

    [JsonPropertyName("scod_JudetAuto")]
    public string? ScodJudetAuto { get; init; }

    [JsonPropertyName("stara")]
    public string? Stara { get; init; }

    [JsonPropertyName("sdetalii_Adresa")]
    public string? SdetaliiAdresa { get; init; }

    [JsonPropertyName("scod_Postal")]
    public string? ScodPostal { get; init; }
}

public sealed class DateGenerale
{
    [JsonPropertyName("cui")]
    public required long Cui { get; init; }

    [JsonPropertyName("data")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? Data { get; init; }

    [JsonPropertyName("denumire")]
    public required string Denumire { get; init; }

    [JsonPropertyName("adresa")]
    public string? Adresa { get; init; }

    [JsonPropertyName("nrRegCom")]
    public string? NrRegCom { get; init; }

    [JsonPropertyName("telefon")]
    public string? Telefon { get; init; }

    [JsonPropertyName("fax")]
    public string? Fax { get; init; }

    /// <summary>ANAF îl trimite fără zeroul din față: „50706” pentru 050706.</summary>
    [JsonPropertyName("codPostal")]
    public string? CodPostal { get; init; }

    [JsonPropertyName("act")]
    public string? Act { get; init; }

    [JsonPropertyName("stare_inregistrare")]
    public string? StareInregistrare { get; init; }

    [JsonPropertyName("data_inregistrare")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataInregistrare { get; init; }

    [JsonPropertyName("cod_CAEN")]
    public string? CodCaen { get; init; }

    /// <summary>Contul pentru plata defalcată a TVA, nu contul obișnuit.</summary>
    [JsonPropertyName("iban")]
    public string? Iban { get; init; }

    [JsonPropertyName("data_inreg_Reg_RO_e_Factura")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataInregistrareRoeFactura { get; init; }

    [JsonPropertyName("statusRO_e_Factura")]
    public required bool StatusRoeFactura { get; init; }

    [JsonPropertyName("organFiscalCompetent")]
    public string? OrganFiscalCompetent { get; init; }

    [JsonPropertyName("forma_de_proprietate")]
    public string? FormaDeProprietate { get; init; }

    [JsonPropertyName("forma_organizare")]
    public string? FormaOrganizare { get; init; }

    [JsonPropertyName("forma_juridica")]
    public string? FormaJuridica { get; init; }
}

public sealed class InregistrareRtvai
{
    [JsonPropertyName("dataInceputTvaInc")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataInceputTvaInc { get; init; }

    [JsonPropertyName("dataSfarsitTvaInc")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataSfarsitTvaInc { get; init; }

    [JsonPropertyName("dataActualizareTvaInc")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataActualizareTvaInc { get; init; }

    [JsonPropertyName("dataPublicareTvaInc")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataPublicareTvaInc { get; init; }

    [JsonPropertyName("tipActTvaInc")]
    public string? TipActTvaInc { get; init; }

    [JsonPropertyName("statusTvaIncasare")]
    public required bool StatusTvaIncasare { get; init; }
}

public sealed class InregistrareScopTva
{
    [JsonPropertyName("scpTVA")]
    public required bool ScpTva { get; init; }

    [JsonPropertyName("perioade_TVA")]
    public IReadOnlyList<PerioadeTva>? PerioadeTva { get; init; }
}

public sealed class InregistrareSplitTva
{
    [JsonPropertyName("dataInceputSplitTVA")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataInceputSplitTva { get; init; }

    [JsonPropertyName("dataAnulareSplitTVA")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataAnulareSplitTva { get; init; }

    [JsonPropertyName("statusSplitTVA")]
    public required bool StatusSplitTva { get; init; }
}

public sealed class PerioadeTva
{
    [JsonPropertyName("data_inceput_ScpTVA")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataInceputScpTva { get; init; }

    [JsonPropertyName("data_sfarsit_ScpTVA")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataSfarsitScpTva { get; init; }

    [JsonPropertyName("data_anul_imp_ScpTVA")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataAnulImpScpTva { get; init; }

    [JsonPropertyName("mesaj_ScpTVA")]
    public string? MesajScpTva { get; init; }
}

public sealed class StareInactiv
{
    [JsonPropertyName("dataInactivare")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataInactivare { get; init; }

    [JsonPropertyName("dataReactivare")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataReactivare { get; init; }

    [JsonPropertyName("dataPublicare")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataPublicare { get; init; }

    [JsonPropertyName("dataRadiere")]
    [JsonConverter(typeof(DataAnafConverter))]
    public DateOnly? DataRadiere { get; init; }

    [JsonPropertyName("statusInactivi")]
    public required bool StatusInactivi { get; init; }
}
