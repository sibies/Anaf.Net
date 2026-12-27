using FluentAssertions;
using Xunit;

namespace Anaf.Net.Tests;

public class RegistreTests
{
    private static readonly DateOnly Ziua = new(2026, 12, 24);

    [Fact]
    public async Task Registrul_agricultorilor_se_citeste()
    {
        var server = FakeAnafServer.With("""
            {"cod":200,"message":"SUCCESS","found":[{"cui":"12345674","data":"2026-12-24","denumire":"FERMA DE PROBĂ","dataInceputRegAgric":"2020-01-01","dataAnulareRegAgric":" ","statusRegAgric":true}],"notfound":[{"cui":4000000007,"data":"2026-12-24"}]}
            """);

        var raspuns = await server.CreateClient().GetInformatiiRegAgric([12345674, 4000000007], Ziua);

        server.Address.Should().Be("https://webservicesp.anaf.ro/RegAgric/api/v2/ws/agric");
        raspuns.NotFound.Should().Equal(4000000007);
        var ferma = raspuns.Found.Should().ContainSingle().Subject;
        ferma.Cui.Should().Be(12345674);
        ferma.Inregistrat.Should().BeTrue();
        ferma.DataInceput.Should().Be(new DateOnly(2020, 1, 1));
        ferma.DataAnulare.Should().BeNull();
    }

    [Fact]
    public async Task Registrul_cultelor_se_citeste()
    {
        var server = FakeAnafServer.With("""
            {"found":[{"cui":12345674,"denumire":"PAROHIA DE PROBĂ","dataInceputRegCult":"2019-04-01","dataAnulareRegCult":"","statusRegCult":true}],"notFound":["4000000007"]}
            """);

        var raspuns = await server.CreateClient().GetInformatiiRegCult([12345674, 4000000007], Ziua);

        server.Address.Should().Be("https://webservicesp.anaf.ro/RegCult/api/v2/ws/cult");
        raspuns.NotFound.Should().Equal(4000000007);
        raspuns.Found.Should().ContainSingle().Which.Inregistrat.Should().BeTrue();
    }

    [Fact]
    public async Task Bilantul_se_citeste()
    {
        var server = FakeAnafServer.With("""
            {"an":2024,"cui":12345674,"deni":"FIRMA DE PROBĂ","caen":6201,"den_caen":"Software","i":[{"indicator":"I1","val_indicator":-15,"val_den_indicator":"Profit"}]}
            """);

        var bilant = await server.CreateClient().GetBilant(12345674, 2024);

        server.Address.Should().Be("https://webservicesp.anaf.ro/bilant?an=2024&cui=12345674");
        bilant!.Indicatori.Should().ContainSingle().Which.Valoare.Should().Be(-15);
    }

    [Fact]
    public async Task Bilantul_care_nu_exista_e_null()
    {
        var server = FakeAnafServer.With("""{"an":2024,"cui":12345674,"deni":"","caen":0,"den_caen":"","i":[]}""");

        (await server.CreateClient().GetBilant(12345674, 2024)).Should().BeNull();
    }
}
