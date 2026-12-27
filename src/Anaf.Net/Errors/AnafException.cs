using System.Net;

namespace Anaf.Net.Errors;

/// <summary>ANAF nu a dat un răspuns bun. Mesajul nu are coduri fiscale sau denumiri, deci poate ajunge în jurnal.</summary>
public abstract class AnafException(string message, HttpStatusCode? statusCode, Exception? innerException = null)
    : Exception(message, innerException)
{
    /// <summary><see langword="null"/> când nu a venit niciun răspuns.</summary>
    public HttpStatusCode? StatusCode { get; } = statusCode;
}
