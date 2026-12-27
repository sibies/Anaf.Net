using System.Net;
using Anaf.Net.Errors;
using FluentAssertions;
using Xunit;

namespace Anaf.Net.Tests;

public class EroriTests
{
    private const string Gol = """{"found":[],"notFound":[]}""";

    [Theory]
    [InlineData(HttpStatusCode.RequestTimeout)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task O_eroare_trecatoare_inseamna_ca_nu_raspunde(HttpStatusCode cod)
    {
        var cerere = Cere(FakeAnafServer.With(Gol, cod));

        (await cerere.Should().ThrowAsync<AnafUnavailableException>()).Which.StatusCode.Should().Be(cod);
    }

    [Theory]
    [InlineData(HttpStatusCode.Redirect)]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Forbidden)]
    public async Task Un_refuz_se_vede_ca_refuz(HttpStatusCode cod)
    {
        await Cere(FakeAnafServer.With(Gol, cod)).Should().ThrowAsync<AnafRefusedException>();
    }

    [Theory]
    [InlineData("<html>Pagina nu exista</html>", HttpStatusCode.NotFound)]
    [InlineData("<html>In lucru</html>", HttpStatusCode.OK)]
    [InlineData("null", HttpStatusCode.OK)]
    [InlineData("""{"notFound":[]}""", HttpStatusCode.OK)]
    [InlineData("""{"found":[{"date_generale":{"cui":1}}],"notFound":[]}""", HttpStatusCode.OK)]
    [InlineData("""{"found":[],"notFound":["RO"]}""", HttpStatusCode.OK)]
    public async Task O_alta_forma_nu_trece_drept_raspuns_gol(string raspuns, HttpStatusCode cod)
    {
        await Cere(FakeAnafServer.With(raspuns, cod)).Should().ThrowAsync<AnafFormatException>();
    }

    [Fact]
    public async Task Conexiunea_rupta_inseamna_ca_nu_raspunde()
    {
        var cerere = Cere(new FakeAnafServer(() => throw new HttpRequestException("ruptă")));

        (await cerere.Should().ThrowAsync<AnafUnavailableException>()).Which.StatusCode.Should().BeNull();
    }

    [Fact]
    public async Task Limita_de_timp_a_lui_HttpClient_inseamna_ca_nu_raspunde()
    {
        await Cere(new FakeAnafServer(() => throw new TaskCanceledException())).Should().ThrowAsync<AnafUnavailableException>();
    }

    [Fact]
    public async Task Anularea_ceruta_ramane_anulare()
    {
        var client = FakeAnafServer.With(Gol).CreateClient();

        var cerere = () => client.GetInformatiiPlatitorTva([1], new DateOnly(2026, 12, 24), new CancellationToken(canceled: true));

        await cerere.Should().ThrowAsync<OperationCanceledException>();
    }

    private static Func<Task> Cere(FakeAnafServer server)
    {
        return () => server.CreateClient().GetInformatiiPlatitorTva([1], new DateOnly(2026, 12, 24));
    }
}
