# Crm

En liten webapp for kundebehandling (CRM). Dette er startpunktet for MCP-modulen (Modul 3). Appen er den samme som løsningsforslaget til databasemodulen, med kunder og aktiviteter i SQL Server. I tillegg er en MCP-server satt opp i den samme appen, slik at KI-klienter som GitHub Copilot og Claude kan bruke CRM-et gjennom verktøy. Oppgaven står i Canvas.

## Hva den gjør

- **Kunder:** liste med søk og statusfilter, detaljside, opprett, endre og slett.
- **Aktiviteter:** registrer møter, samtaler, e-poster og oppgaver for en kunde, merk dem som ferdige, og se alle åpne aktiviteter i én oversikt. Forfalte aktiviteter er markert.
- **API (JSON):** alle endepunktene under `/api`, som beskrevet under.
- **Dependency injection (DI):** `ICustomerService` og `IActivityService` er registrert, og alle endepunktene får dem som parameter.
- **Database:** tabellene `Customers` og `Activities` i LocalDB, med EF og Dapper.
- **MCP:** en MCP-server på `/mcp` med ett eksempelverktøy, `SearchCustomers`.

## Krav

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026, eller Visual Studio 2022 versjon 17.14 eller nyere
- SQL Server LocalDB, som installeres sammen med Visual Studio (arbeidsmengden **ASP.NET and web development** eller **Data storage and processing**)
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms)
- [Node.js](https://nodejs.org), for å kjøre MCP Inspector
- En KI-klient som støtter MCP: GitHub Copilot i Visual Studio, eller Claude Code

Sjekk at installasjonen fungerer:

```
dotnet --version
sqllocaldb info
node --version
```

`sqllocaldb info` skal vise `MSSQLLocalDB`.

## Lag din egen kopi

1. Klikk **Use this template** øverst på denne siden, og deretter **Create a new repository**.
2. Klone det nye repoet ditt:

```
git clone <url-to-your-repository>
```

## Kjør appen

**Visual Studio:** åpne `Crm.slnx` (eller `Crm.csproj`) og trykk `F5`. Nettleseren åpner <http://localhost:5080>.

**Kommandolinjen:** i mappen som inneholder `Crm.csproj`:

```
dotnet restore
dotnet run
```

Åpne deretter <http://localhost:5080>.

> **Start alltid appen fra prosjektmappen.** Maler og datafiler leses med relative stier, så sidene feiler hvis appen startes fra en annen mappe.

## API-et

Endepunktene under `/api` returnerer data som JSON, ikke HTML.

### Kunder

| Endepunkt | Beskrivelse | Svar |
|---|---|---|
| `GET /api/customers?search=&status=` | Alle kunder, eventuelt filtrert på tekst og status | 200 |
| `GET /api/customers/{id}` | Én kunde | 200, 404 |
| `POST /api/customers` | Opprett kunde | 201, 400 |
| `PUT /api/customers/{id}` | Oppdater kunde | 200, 404, 400 |
| `DELETE /api/customers/{id}` | Slett kunde og kundens aktiviteter | 204, 404 |

### Aktiviteter

| Endepunkt | Beskrivelse | Svar |
|---|---|---|
| `GET /api/customers/{id}/activities` | Aktivitetene til en kunde, nyeste først | 200, 404 |
| `POST /api/customers/{id}/activities` | Opprett aktivitet for en kunde | 201, 404, 400 |
| `GET /api/activities?open=true` | Alle aktiviteter, eller bare åpne med `open=true` | 200 |
| `PUT /api/activities/{id}/done` | Merk som ferdig eller åpen, med `{ "done": true }` | 204, 404 |
| `DELETE /api/activities/{id}` | Slett aktivitet | 204, 404 |

### Oppslagslister

| Endepunkt | Beskrivelse | Svar |
|---|---|---|
| `GET /api/statuses` | Gyldige kundestatuser | 200 |
| `GET /api/activity-types` | Gyldige aktivitetstyper | 200 |

### Valg i løsningen

- **Validering av kunde:** `name` kan ikke være tom, `email` må inneholde `@`, og `status` må være `Lead`, `Active` eller `Inactive`.
- **Validering av aktivitet:** `title` kan ikke være tom, og `type` må være `Meeting`, `Call`, `Email` eller `Task`. Mangler `date`, brukes nåværende tidspunkt.
- **Feilsvar:** Alle 400-svar har formatet `{ "error": "melding" }`.
- **201 Created:** Svaret fra `POST /api/customers` har en `Location`-header med adressen til den nye kunden. Svaret fra `POST /api/customers/{id}/activities` har ingen, siden API-et ikke har et endepunkt for å hente én aktivitet.
- **Sletting av kunde:** Aktivitetene til kunden slettes sammen med kunden.
- **Sortering:** `GET /api/customers` sorterer på navn.
- **JSON-navn:** Egenskapene i JSON starter med liten bokstav (`name`, `email`).

### Test med `.http`-filer

- `Crm.http` inneholder de tre første kallene fra API-videoen.
- `Assignment.http` inneholder alle kallene som tester løsningen, med forventet statuskode i kommentaren over hvert kall.

Åpne filen i Visual Studio, start appen, og trykk **Send request** over et kall. Kjør kallene ovenfra og ned. Noen kall bruker variabler øverst i filen (`@newCustomerId`, `@activityId` og `@tempCustomerId`). Sett dem til id-en i svaret fra opprett-kallet før du kjører de neste. Hvis appen kjører på en annen port enn 5080, endrer du `@host`.

Alle kallene skal gi de samme statuskodene og svarene uansett hvilken implementasjon som er registrert.

## Databasen

Kjør dette i Package Manager Console før du starter appen første gang:

```
Update-Database
```

Start appen. Tabellen `Customers` fylles med de fem eksempelkundene, med id 1–5, første gang.

Øverst i `Program.cs` står én aktiv linje per interface, med EF som standard. Flytt kommentaren `//` for å bytte implementasjon. Kunder og aktiviteter må ligge i samme lagring når aktivitetene ligger i databasen.

Koble til med SSMS: **Server name** `(localdb)\MSSQLLocalDB`, **Authentication** Windows Authentication.

## MCP i dette repoet

### Slik ble prosjektet gjort klart for MCP

Disse stegene er allerede gjort i dette repoet. De er de samme for et hvilket som helst ASP.NET Core-prosjekt som skal bli en MCP-server.

**1. Pakken.** I `Crm.csproj`, i den samme `ItemGroup` som de andre pakkene:

```xml
<PackageReference Include="ModelContextProtocol.AspNetCore" Version="2.*" />
```

Visual Studio henter pakken når filen lagres. Sjekk under **Dependencies → Packages** at den står der med versjon 2.x.

**2. Registrering i `Program.cs`.** Etter registreringen av tjenestene, før `builder.Build()`:

```csharp
// MCP server: tools are found by the [McpServerToolType] attribute
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();
```

- `AddMcpServer()` registrerer MCP-serveren i DI-containeren.
- `WithHttpTransport()` lar klientene snakke med serveren over HTTP.
- `WithToolsFromAssembly()` leter én gang, når appen starter, etter klasser merket `[McpServerToolType]` og metoder merket `[McpServerTool]`.

**3. Endepunktet.** Rett før `app.Run();`:

```csharp
app.MapMcp("/mcp");
```

**4. Bare localhost.** I `appsettings.json`, på øverste nivå:

```json
"AllowedHosts": "localhost;127.0.0.1;[::1]"
```

**5. Kobling for klientene.** Filen `.mcp.json` i mappen med `Crm.slnx`:

```json
{
  "servers": {
    "crm": { "type": "http", "url": "http://localhost:5080/mcp" }
  },
  "mcpServers": {
    "crm": { "type": "http", "url": "http://localhost:5080/mcp" }
  }
}
```

Visual Studio leser `servers`, og Claude Code leser `mcpServers`.

**6. Verktøyene.** En klasse i mappen `Tools`, med disse `using`-linjene øverst:

```csharp
using System.ComponentModel;
using ModelContextProtocol.Server;
```

`System.ComponentModel` gir `[Description]`, og `ModelContextProtocol.Server` gir `[McpServerToolType]` og `[McpServerTool]`.

### Eksempelverktøyet

`Tools/CustomerTools.cs` inneholder `SearchCustomers`. Det viser mønsteret:

- Verktøyet er en statisk metode i en klasse merket `[McpServerToolType]`.
- Tjenesten (`ICustomerService`) kommer fra DI som parameter, slik som i endepunktene.
- `[Description]` på metoden og parametrene er teksten KI-en leser for å velge verktøy og verdier.

### Test uten KI: MCP Inspector

Start appen, og kjør dette i en terminal:

```
npx.cmd @modelcontextprotocol/inspector
```

I nettleseren som åpnes, velger du **Transport: Streamable HTTP** og **URL: `http://localhost:5080/mcp`**, og trykker **Connect**. Under **Tools → List Tools** ser du verktøyene, og du kan kalle dem med egne verdier.

### Koble til en KI-klient

**GitHub Copilot i Visual Studio**

1. Start appen.
2. Åpne **View → GitHub Copilot Chat** og velg **Agent**.
3. Klikk verktøyikonet i chatfeltet og slå på verktøyene fra `crm`. De er slått av som standard.

**Claude Code**

1. Start appen.
2. Åpne en terminal i mappen med `Crm.slnx` og kjør `claude`.
3. Godkjenn serveren fra `.mcp.json` når du blir spurt, og kjør `/mcp` for å sjekke at `crm` er koblet til.

Appen må kjøre før klientene kobler seg til. Starter du appen på nytt, må du koble til igjen.

## Prosjektstruktur

```
Program.cs          Endepunkter, hjelpefunksjoner, registrering av tjenester (DI), MCP og seeding
appsettings.json    Tilkoblingsstrengen, logging av SQL fra EF og AllowedHosts
.mcp.json           Kobler Copilot og Claude Code til MCP-serveren
Tools/              MCP-verktøyene: CustomerTools med SearchCustomers
Data/               CrmDbContext: tabellene og koblingen mellom dem
Migrations/         EF-migreringen som lager tabellene
Models/             Customer og Activity
Services/           ICustomerService og IActivityService, med EF-, Dapper-, JSON-, XML- og minneimplementasjoner
Templates/          HTML-maler med {{placeholders}}
wwwroot/            CSS og JavaScript
customers.json      Eksempelkunder i JSON-format, også brukt til å fylle databasen
customers.xml       Eksempelkunder i XML-format
Crm.http            De tre første kallene fra API-videoen
Assignment.http     Alle kallene som tester API-et
Log.md              Logg og designnotater som du fører underveis (del av leveransen)
TestResults.md      Resultatene fra testene dine (del av leveransen)
```

## Data

Databasen ligger i LocalDB, utenfor prosjektmappen, og følges ikke av Git. Slik nullstiller du den. Stopp appen først. Neste oppstart fyller inn de fem kundene igjen:

```
Drop-Database
Update-Database
```

Nullstill gjerne før du lager et nytt sett med testdata, så du vet hva du starter med.

## Logg og testresultater

Repoet inneholder to filer som du fyller ut underveis. Begge er en del av leveransen.

- **`Log.md`:** før logg mens du jobber: feil du møter, og korte designnotater om valg du tar. Malene ligger i filen. Commit loggen sammen med koden.
- **`TestResults.md`:** før inn hva du testet og hva du fikk, både med MCP Inspector og med KI-klienten.

## Feilsøking

| Problem | Hva du bør sjekke |
|---|---|
| Feilen `NETSDK1004` (assets file not found) | Kjør `dotnet restore` i mappen med `Crm.csproj`, og bygg på nytt. |
| Feil eller blank side rett etter oppstart | Appen er startet fra feil mappe. Start den fra mappen med `Crm.csproj`. |
| Port 5080 er opptatt | Endre `applicationUrl` i `Properties/launchSettings.json`, og `@host` i `.http`-filene. |
| NuGet prøver å installere versjon 11 av EF-pakkene | Prosjektet bruker .NET 10. Velg nyeste 10.x, eller bruk `Version="10.*"` i `Crm.csproj`. |
| `Add-Migration` finner ikke `CrmDbContext` | `AddDbContext` mangler i `Program.cs`, eller prosjektet bygger ikke. Bygg og prøv igjen. |
| `Cannot open database "Crm"` | Databasen finnes ikke ennå. Kjør `Update-Database`. |
| Appen feiler med at en tjeneste ikke kan løses | Interfacet er ikke registrert med `builder.Services` i `Program.cs`, eller ingen linje for det interfacet er aktiv. |
| `ModelContextProtocol.Server` eller `[McpServerTool]` er understreket med rødt | Pakken `ModelContextProtocol.AspNetCore` mangler eller er ikke hentet. Legg den til i `Crm.csproj`, og velg **Restore NuGet Packages**. |
| `npx` gir feilen «running scripts is disabled» i PowerShell | Bruk `npx.cmd` i stedet for `npx`, eller kjør kommandoen i Command Prompt. |
| MCP Inspector får ikke koblet til | Sjekk at appen kjører, at **Transport** er Streamable HTTP, og at URL-en er `http://localhost:5080/mcp`. |
| Copilot finner ikke verktøyene | Start Visual Studio på nytt, velg **Agent**, og slå på verktøyene fra `crm` under verktøyikonet. |
| Copilot viser verktøy som ikke finnes, eller mangler nye | Copilot har lagret en gammel verktøyliste. Start Visual Studio på nytt, og velg å starte `crm` på nytt under verktøyikonet i Copilot-chatten. Start også en ny chat. |
| Claude Code viser ikke `crm` | Sjekk med `/mcp`. Godkjenn serveren fra `.mcp.json`, og koble til igjen etter at appen er startet. |
| Et nytt verktøy vises ikke | Klassen må være merket `[McpServerToolType]` og metoden `[McpServerTool]`. Start appen på nytt og koble til igjen. |