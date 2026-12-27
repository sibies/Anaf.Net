namespace Anaf.Net.Bilant;

/// <summary>
/// Informațiile publice din situațiile financiare anuale ale agenților economici.
/// https://static.anaf.ro/static/10/Anaf/Informatii_R/doc_WS_Bilant_V1.txt
/// </summary>
public interface IBilantAnafClient
{
    /// <summary>Situația financiară a unui an, sau <see langword="null"/> când ANAF nu are una.</summary>
    Task<BilantAnafResponse?> GetBilant(long cui, int an, CancellationToken cancellationToken = default);
}
