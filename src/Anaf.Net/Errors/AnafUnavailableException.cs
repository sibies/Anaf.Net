using System.Net;
using System.Net.Http.Headers;

namespace Anaf.Net.Errors;

/// <summary>Nu răspunde acum: conexiune ruptă, limită de timp, prea multe cereri sau eroare la ei. Se poate reîncerca.</summary>
public sealed class AnafUnavailableException : AnafException
{
    internal AnafUnavailableException(HttpStatusCode statusCode, RetryConditionHeaderValue? retryAfter)
        : base($"ANAF nu răspunde acum (HTTP {(int)statusCode}).", statusCode)
    {
        RetryAfter = retryAfter;
    }

    internal AnafUnavailableException(Exception innerException)
        : base("ANAF nu răspunde acum.", statusCode: null, innerException)
    {
    }

    /// <summary>Când se poate reîncerca, dacă ANAF a spus.</summary>
    public RetryConditionHeaderValue? RetryAfter { get; }
}
