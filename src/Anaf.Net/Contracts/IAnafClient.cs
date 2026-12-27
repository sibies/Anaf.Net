using Anaf.Net.Bilant;
using Anaf.Net.Errors;
using Anaf.Net.PlatitorTva;
using Anaf.Net.RegAgric;
using Anaf.Net.RegCult;

namespace Anaf.Net.Contracts;

/// <summary>
/// Serviciile web publice ANAF. Un cod fiscal pe care ANAF nu îl știe vine în lista celor negăsite; dacă nu se poate
/// afla nimic, metodele aruncă <see cref="AnafUnavailableException"/>, <see cref="AnafRefusedException"/> sau
/// <see cref="AnafFormatException"/>.
/// </summary>
public interface IAnafClient : IPlatitorTvaAnafClient, IRegAgricAnafClient, IRegCultAnafClient, IBilantAnafClient
{
}
