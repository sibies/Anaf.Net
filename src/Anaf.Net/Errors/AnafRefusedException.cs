using System.Net;

namespace Anaf.Net.Errors;

/// <summary>Cererea a fost refuzată sau trimisă la altă adresă; reîncercarea nu ajută.</summary>
public sealed class AnafRefusedException : AnafException
{
    internal AnafRefusedException(HttpStatusCode statusCode)
        : base($"ANAF a refuzat cererea (HTTP {(int)statusCode}).", statusCode)
    {
    }
}
