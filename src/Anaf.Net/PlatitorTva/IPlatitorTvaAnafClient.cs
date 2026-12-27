using Anaf.Net.Responses;

namespace Anaf.Net.PlatitorTva;

/// <summary>
/// Datele contribuabililor: denumirea, adresa, TVA, TVA la încasare, plata defalcată, starea de inactiv, Registrul RO
/// e-Factura.
/// https://static.anaf.ro/static/10/Anaf/Informatii_R/Servicii_web/doc_WS_V9.txt
/// https://static.anaf.ro/static/10/Anaf/Informatii_R/Servicii_web/doc_WS_Async_V8.txt
/// </summary>
public interface IPlatitorTvaAnafClient
{
    /// <summary>Cel mult 100 de coduri fiscale, cu datele valabile în ziua cerută.</summary>
    Task<AnafResponse<PlatitorTvaAnafResponse>> GetInformatiiPlatitorTva(
        IReadOnlyCollection<long> cui,
        DateOnly data,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Serviciul asincron: întoarce identificatorul cu care se descarcă răspunsul, o singură dată, după cel puțin două
    /// secunde și în cel mult trei zile.
    /// </summary>
    Task<string> InregistreazaCererePlatitorTva(
        IReadOnlyCollection<long> cui,
        DateOnly data,
        CancellationToken cancellationToken = default);

    /// <summary>Răspunsul unei cereri înregistrate cu <see cref="InregistreazaCererePlatitorTva"/>.</summary>
    Task<AnafResponse<PlatitorTvaAnafResponse>> DescarcaRaspunsPlatitorTva(
        string id,
        CancellationToken cancellationToken = default);
}
