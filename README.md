# Anaf.Net
Client .Net pentru ANAF

[![NuGet](https://img.shields.io/nuget/v/Anaf.Net.svg?style=flat-square)](https://www.nuget.org/packages/Anaf.Net)

Documentatie ANAF: https://www.anaf.ro/anaf/internet/ANAF/servicii_online/servicii_web_anaf

![logo](anaf_ro.png)

Portalul ANAF oferă posibilitatea obținerii de informații despre:

1. Registrul RO e-Factura - publicat în data de 15.11.2021 
2. Informaţiile publice din situaţiile financiare/raportările contabile anuale aferente agenţilor economici - publicat în data de 20.01.2021
3. Registrul persoanelor impozabile înregistrate în scopuri de TVA, registrul persoanelor impozabile care aplică sistemul TVA la încasare, registrul persoanelor care aplică plata defalcata a TVA şi registrul contribuabililor inactivi/reactivați
4. Registrul agricultorilor care aplică regimul special
5. Registrul entităților/unităților de cult - publicat în data de 01.04.2019
6. Prezentare servicii WEB SPV - publicat în data de 21.02.2018

şi prin intermediul serviciilor web sincrone şi asincrone

## Folosire

Clientul primește `HttpClient` din afară, deci merge cu `IHttpClientFactory`:

```csharp
services.AddHttpClient<IAnafClient, AnafClient>();
```

```csharp
var raspuns = await anafClient.GetInformatiiPlatitorTva([4221306], DateOnly.FromDateTime(DateTime.Today), cancellationToken);
foreach (var contribuabil in raspuns.Found)
{
    Console.WriteLine(contribuabil.DateGenerale.Denumire);
}
```

| Metoda | Serviciul | Coduri fiscale pe cerere |
|---|---|---|
| `GetInformatiiPlatitorTva` | plătitori de TVA, v9 | 100 |
| `InregistreazaCererePlatitorTva`, `DescarcaRaspunsPlatitorTva` | plătitori de TVA, asincron, v8 | 100 |
| `GetInformatiiRegAgric` | registrul agricultorilor, v2 | 500 |
| `GetInformatiiRegCult` | registrul cultelor, v2 | 500 |
| `GetBilant` | situațiile financiare | 1 |

**ANAF primește cel mult o cerere pe secundă de la un client.** Librăria nu ține ritmul: îl ține aplicația.

Codurile pe care ANAF nu le știe vin în `NotFound`. Când nu se poate afla nimic, metodele aruncă:

| Excepția | Când | Se reîncearcă |
|---|---|---|
| `AnafUnavailableException` | conexiune ruptă, limită de timp, prea multe cereri, eroare la ANAF | da, mai târziu |
| `AnafRefusedException` | cerere refuzată sau trimisă la altă adresă | nu |
| `AnafFormatException` | răspuns cu altă formă: serviciul s-a schimbat sau a venit o pagină | nu |

## Trecerea de la 2.0.0 la 3.0.0

- cere .NET 10 sau mai nou; `Newtonsoft.Json` nu mai e folosit;
- `new AnafClient()` devine `new AnafClient(httpClient)`;
- codurile fiscale sunt `long`, iar ziua cerută se dă mereu: `GetInformatiiPlatitorTva([cui], data)`;
- metodele nu mai întorc `null` la eroare, ci aruncă excepțiile de mai sus; doar `GetBilant` întoarce `null`, când nu există
  situația;
- datele calendaristice sunt `DateOnly?`, iar câmpurile `Cod`, `Message` și `Success` au dispărut: v9 nu le mai trimite;
- `GetInformatiiPlatitorTvaV6` a dispărut, iar perechea asincronă se numește `InregistreazaCererePlatitorTva` și
  `DescarcaRaspunsPlatitorTva`.

Testele folosesc un server fals și nu trimit nimic la ANAF.
