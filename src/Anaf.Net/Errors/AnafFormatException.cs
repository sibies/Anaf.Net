using System.Net;

namespace Anaf.Net.Errors;

/// <summary>Răspunsul are altă formă decât cea cunoscută: serviciul s-a schimbat sau a venit o pagină în loc de date.</summary>
public sealed class AnafFormatException : AnafException
{
    internal AnafFormatException(HttpStatusCode statusCode, string? path)
        : base($"Răspunsul ANAF are altă formă la {path ?? "$"} (HTTP {(int)statusCode}).", statusCode)
    {
    }
}
