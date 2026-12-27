using Anaf.Net.Responses;

namespace Anaf.Net.RegCult;

/// <summary>
/// Registrul entităților și unităților de cult.
/// https://static.anaf.ro/static/10/Anaf/Informatii_R/index_cult_v2.html
/// </summary>
public interface IRegCultAnafClient
{
    /// <summary>Cel mult 500 de coduri fiscale, cu datele valabile în ziua cerută.</summary>
    Task<AnafResponse<RegCultAnafResponse>> GetInformatiiRegCult(
        IReadOnlyCollection<long> cui,
        DateOnly data,
        CancellationToken cancellationToken = default);
}
