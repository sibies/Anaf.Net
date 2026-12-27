using System.Net;
using FluentAssertions;
using Xunit;

namespace Anaf.Net.Tests;

public class PlatitorTvaTests
{
    private const string Raspuns = """
        {
          "found": [
            {
              "date_generale": {
                "data": "2026-12-24", "cui": 4000000007, "denumire": "ŞCOALA DE PROBĂ", "adresa": "JUD. PROBĂ, STR. ŢĂRII, NR. 1",
                "telefon": "", "fax": "", "codPostal": "50706", "act": "", "stare_inregistrare": "INREGISTRAT din data 06.07.1993",
                "data_inreg_Reg_RO_e_Factura": "2022-09-01", "organFiscalCompetent": "Administraţia", "forma_de_proprietate": "",
                "forma_organizare": "", "forma_juridica": "", "statusRO_e_Factura": true, "data_inregistrare": "1993-07-06",
                "nrRegCom": "", "cod_CAEN": null, "iban": "", "camp_nou": 1
              },
              "inregistrare_scop_Tva": {
                "scpTVA": true,
                "perioade_TVA": [
                  { "data_inceput_ScpTVA": "2020-01-01", "data_sfarsit_ScpTVA": "", "data_anul_imp_ScpTVA": "", "mesaj_ScpTVA": "" }
                ]
              },
              "inregistrare_RTVAI": { "dataInceputTvaInc": "", "dataSfarsitTvaInc": " ", "statusTvaIncasare": false },
              "stare_inactiv": { "dataInactivare": "", "dataReactivare": "", "dataRadiere": "", "statusInactivi": false },
              "inregistrare_SplitTVA": { "dataInceputSplitTVA": "", "statusSplitTVA": false },
              "adresa_sediu_social": { "sdenumire_Judet": "PROBĂ", "scod_JudetAuto": "PB" },
              "adresa_domiciliu_fiscal": { "ddenumire_Judet": "PROBĂ", "dcod_JudetAuto": "PB" }
            }
          ],
          "notFound": [ 12345674 ]
        }
        """;

    private static readonly DateOnly Ziua = new(2026, 12, 24);

    [Fact]
    public async Task Cererea_pleaca_la_v9_si_raspunsul_se_citeste()
    {
        var server = FakeAnafServer.With(Raspuns);

        var raspuns = await server.CreateClient().GetInformatiiPlatitorTva([4000000007, 12345674], Ziua);

        server.Method.Should().Be(HttpMethod.Post);
        server.Address.Should().Be("https://webservicesp.anaf.ro/api/PlatitorTvaRest/v9/tva");
        server.Body.Should().Be("""[{"cui":4000000007,"data":"2026-12-24"},{"cui":12345674,"data":"2026-12-24"}]""");
        raspuns.NotFound.Should().Equal(12345674);

        var firma = raspuns.Found.Should().ContainSingle().Subject;
        firma.DateGenerale.Cui.Should().Be(4000000007);
        firma.DateGenerale.Denumire.Should().Be("ŞCOALA DE PROBĂ");
        firma.DateGenerale.DataInregistrareRoeFactura.Should().Be(new DateOnly(2022, 9, 1));
        firma.InregistrareScopTva.ScpTva.Should().BeTrue();
        firma.InregistrareScopTva.PerioadeTva.Should().ContainSingle()
            .Which.DataSfarsitScpTva.Should().BeNull();
        firma.InregistrareRtvai.DataSfarsitTvaInc.Should().BeNull();
        firma.StareInactiv.DataRadiere.Should().BeNull();
        firma.AdresaDomiciliuFiscal!.DcodJudetAuto.Should().Be("PB");
    }

    [Fact]
    public async Task Un_cod_necunoscut_cerut_singur_vine_cu_404_si_e_un_raspuns_bun()
    {
        var server = FakeAnafServer.With("""{"found":[],"notFound":[12345674]}""", HttpStatusCode.NotFound);

        var raspuns = await server.CreateClient().GetInformatiiPlatitorTva([12345674], Ziua);

        raspuns.Found.Should().BeEmpty();
        raspuns.NotFound.Should().Equal(12345674);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(AnafClient.MaxCuiPlatitorTva + 1)]
    public async Task O_cerere_are_intre_1_si_100_de_coduri(int numar)
    {
        var server = FakeAnafServer.With(Raspuns);

        var cerere = () => server.CreateClient().GetInformatiiPlatitorTva([.. Enumerable.Range(1, numar)], Ziua);

        await cerere.Should().ThrowAsync<ArgumentOutOfRangeException>();
        server.Address.Should().BeNull();
    }

    [Fact]
    public async Task Serviciul_asincron_inregistreaza_cererea_si_descarca_raspunsul()
    {
        var inregistrare = FakeAnafServer.With("""{"cod":200,"message":"Successful","correlationId":"ef05-81d2"}""");
        var id = await inregistrare.CreateClient().InregistreazaCererePlatitorTva([4000000007], Ziua);
        id.Should().Be("ef05-81d2");
        inregistrare.Address.Should().Be("https://webservicesp.anaf.ro/AsynchWebService/api/v8/ws/tva");

        var descarcare = FakeAnafServer.With(Raspuns);
        var raspuns = await descarcare.CreateClient().DescarcaRaspunsPlatitorTva(id);
        raspuns.Found.Should().ContainSingle();
        descarcare.Method.Should().Be(HttpMethod.Get);
        descarcare.Address.Should().Be("https://webservicesp.anaf.ro/AsynchWebService/api/v8/ws/tva?id=ef05-81d2");
    }
}
