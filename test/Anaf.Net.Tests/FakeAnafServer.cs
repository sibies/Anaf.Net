using System.Net;
using System.Text;

namespace Anaf.Net.Tests;

/// <summary>Stă în locul conexiunii: nicio cerere din teste nu pleacă la ANAF.</summary>
internal sealed class FakeAnafServer(Func<HttpResponseMessage> answer) : HttpMessageHandler
{
    public HttpMethod? Method { get; private set; }

    public string? Address { get; private set; }

    public string? Body { get; private set; }

    public static FakeAnafServer With(string json, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new(() => new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
    }

    public AnafClient CreateClient() => new(new HttpClient(this));

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Method = request.Method;
        Address = request.RequestUri!.AbsoluteUri;
        Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        return answer();
    }
}
