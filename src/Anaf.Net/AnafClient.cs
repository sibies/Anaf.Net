using System.Net.Http.Json;
using Anaf.Net.Bilant;
using Anaf.Net.Contracts;
using Anaf.Net.Errors;
using Anaf.Net.Internal;
using Anaf.Net.PlatitorTva;
using Anaf.Net.RegAgric;
using Anaf.Net.RegCult;
using Anaf.Net.Responses;

namespace Anaf.Net;

/// <summary>
/// Clientul serviciilor web publice ANAF, cele fără cont. Primește <see cref="HttpClient"/> din afară, deci merge cu
/// IHttpClientFactory; ritmul de cel mult o cerere pe secundă, cerut de ANAF, îl ține cel care îl folosește.
/// </summary>
public class AnafClient(HttpClient httpClient) : IAnafClient
{
    /// <summary>Cele mai multe coduri fiscale într-o cerere despre plătitorii de TVA.</summary>
    public const int MaxCuiPlatitorTva = 100;

    /// <summary>Cele mai multe coduri fiscale într-o cerere despre registrul agricultorilor sau al cultelor.</summary>
    public const int MaxCuiRegistre = 500;

    private const string Adresa = "https://webservicesp.anaf.ro";

    private const string AdresaPlatitorTva = $"{Adresa}/api/PlatitorTvaRest/v9/tva";

    private const string AdresaPlatitorTvaAsincron = $"{Adresa}/AsynchWebService/api/v8/ws/tva";

    private const string AdresaRegAgric = $"{Adresa}/RegAgric/api/v2/ws/agric";

    private const string AdresaRegCult = $"{Adresa}/RegCult/api/v2/ws/cult";

    private const string AdresaBilant = $"{Adresa}/bilant";

    private readonly AnafSender _sender = new(httpClient);

    public Task<AnafResponse<PlatitorTvaAnafResponse>> GetInformatiiPlatitorTva(
        IReadOnlyCollection<long> cui,
        DateOnly data,
        CancellationToken cancellationToken = default)
    {
        return _sender.SendAsync(
            HttpMethod.Post,
            AdresaPlatitorTva,
            CreateContent(cui, data, MaxCuiPlatitorTva),
            AnafJsonContext.Default.AnafResponsePlatitorTvaAnafResponse,
            cancellationToken);
    }

    public async Task<string> InregistreazaCererePlatitorTva(
        IReadOnlyCollection<long> cui,
        DateOnly data,
        CancellationToken cancellationToken = default)
    {
        var response = await _sender.SendAsync(
            HttpMethod.Post,
            AdresaPlatitorTvaAsincron,
            CreateContent(cui, data, MaxCuiPlatitorTva),
            AnafJsonContext.Default.CerereInregistrataAnafResponse,
            cancellationToken).ConfigureAwait(false);

        return response.CorrelationId;
    }

    public Task<AnafResponse<PlatitorTvaAnafResponse>> DescarcaRaspunsPlatitorTva(
        string id,
        CancellationToken cancellationToken = default)
    {
        return _sender.SendAsync(
            HttpMethod.Get,
            $"{AdresaPlatitorTvaAsincron}?id={Uri.EscapeDataString(id)}",
            content: null,
            AnafJsonContext.Default.AnafResponsePlatitorTvaAnafResponse,
            cancellationToken);
    }

    public Task<AnafResponse<RegAgricAnafResponse>> GetInformatiiRegAgric(
        IReadOnlyCollection<long> cui,
        DateOnly data,
        CancellationToken cancellationToken = default)
    {
        return _sender.SendAsync(
            HttpMethod.Post,
            AdresaRegAgric,
            CreateContent(cui, data, MaxCuiRegistre),
            AnafJsonContext.Default.AnafResponseRegAgricAnafResponse,
            cancellationToken);
    }

    public Task<AnafResponse<RegCultAnafResponse>> GetInformatiiRegCult(
        IReadOnlyCollection<long> cui,
        DateOnly data,
        CancellationToken cancellationToken = default)
    {
        return _sender.SendAsync(
            HttpMethod.Post,
            AdresaRegCult,
            CreateContent(cui, data, MaxCuiRegistre),
            AnafJsonContext.Default.AnafResponseRegCultAnafResponse,
            cancellationToken);
    }

    public async Task<BilantAnafResponse?> GetBilant(long cui, int an, CancellationToken cancellationToken = default)
    {
        var bilant = await _sender.SendAsync(
            HttpMethod.Get,
            $"{AdresaBilant}?an={an}&cui={cui}",
            content: null,
            AnafJsonContext.Default.BilantAnafResponse,
            cancellationToken).ConfigureAwait(false);

        return string.IsNullOrEmpty(bilant.Denumire) ? null : bilant;
    }

    private static JsonContent CreateContent(IReadOnlyCollection<long> cui, DateOnly data, int max)
    {
        if (cui.Count == 0 || cui.Count > max)
        {
            throw new ArgumentOutOfRangeException(nameof(cui), cui.Count, $"O cerere are între 1 și {max} de coduri fiscale.");
        }

        var request = cui.Select(cod => new CuiAnafRequest(cod, data)).ToArray();
        return JsonContent.Create(request, AnafJsonContext.Default.CuiAnafRequestArray);
    }
}
