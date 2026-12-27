using Anaf.Net.Responses;

namespace Anaf.Net.RegAgric;

/// <summary>
/// Registrul agricultorilor care aplică regimul special.
/// https://static.anaf.ro/static/10/Anaf/Informatii_R/documentatie_SWRARG_v2.txt
/// </summary>
public interface IRegAgricAnafClient
{
    /// <summary>Cel mult 500 de coduri fiscale, cu datele valabile în ziua cerută.</summary>
    Task<AnafResponse<RegAgricAnafResponse>> GetInformatiiRegAgric(
        IReadOnlyCollection<long> cui,
        DateOnly data,
        CancellationToken cancellationToken = default);
}
