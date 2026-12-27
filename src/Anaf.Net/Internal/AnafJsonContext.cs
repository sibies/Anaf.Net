using System.Text.Json.Serialization;
using Anaf.Net.Bilant;
using Anaf.Net.PlatitorTva;
using Anaf.Net.RegAgric;
using Anaf.Net.RegCult;
using Anaf.Net.Responses;

namespace Anaf.Net.Internal;

/* Serviciile scriu același nume când „notFound”, când „notfound”, iar un număr vine uneori ca text. */
[JsonSourceGenerationOptions(
    PropertyNameCaseInsensitive = true,
    NumberHandling = JsonNumberHandling.AllowReadingFromString,
    RespectNullableAnnotations = true)]
[JsonSerializable(typeof(CuiAnafRequest[]))]
[JsonSerializable(typeof(CerereInregistrataAnafResponse))]
[JsonSerializable(typeof(AnafResponse<PlatitorTvaAnafResponse>))]
[JsonSerializable(typeof(AnafResponse<RegAgricAnafResponse>))]
[JsonSerializable(typeof(AnafResponse<RegCultAnafResponse>))]
[JsonSerializable(typeof(BilantAnafResponse))]
internal sealed partial class AnafJsonContext : JsonSerializerContext
{
}
