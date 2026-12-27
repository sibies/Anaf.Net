using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Anaf.Net.Errors;

namespace Anaf.Net.Internal;

/// <summary>Singurul loc care trimite: spune prin excepții diferite că ANAF nu răspunde, refuză sau răspunde altfel.</summary>
internal sealed class AnafSender(HttpClient httpClient)
{
    public async Task<T> SendAsync<T>(
        HttpMethod method,
        string address,
        HttpContent? content,
        JsonTypeInfo<T> form,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, address) { Content = content };
        using var response = await ExchangeAsync(request, cancellationToken).ConfigureAwait(false);
        ThrowIfNotAnswered(response);

        var body = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return JsonSerializer.Deserialize(body, form) ?? throw new AnafFormatException(response.StatusCode, path: null);
        }
        catch (JsonException exception)
        {
            /* Doar locul: mesajul excepției poate cita răspunsul, deci nu se păstrează drept cauză. */
            throw new AnafFormatException(response.StatusCode, exception.Path);
        }
    }

    private async Task<HttpResponseMessage> ExchangeAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            return await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException exception)
        {
            throw new AnafUnavailableException(exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new AnafUnavailableException(exception);
        }
    }

    private static void ThrowIfNotAnswered(HttpResponseMessage response)
    {
        switch (response.StatusCode)
        {
            /* Un cod fiscal necunoscut, cerut singur, vine cu 404 și cu un răspuns bun. */
            case HttpStatusCode.OK or HttpStatusCode.NotFound:
                return;

            case HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests or >= HttpStatusCode.InternalServerError:
                throw new AnafUnavailableException(response.StatusCode, response.Headers.RetryAfter);

            default:
                throw new AnafRefusedException(response.StatusCode);
        }
    }
}
