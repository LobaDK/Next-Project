# NextQuestionnaire-backenddokumentation

**Sprog:** Dansk | [English](../../backend/index.md)

## Introduktion

Velkommen til dokumentationen for NextQuestionnaire-backend. Projektet indeholder en omfattende ASP.NET Core Web API-backendløsning til håndtering af spørgeskemaer, brugergodkendelse og datalagring. Backenden er bygget med .NET 10, følger moderne arkitekturmønstre og udgør et robust grundlag for programmer til håndtering af spørgeskemaer.

## Projektoversigt

NextQuestionnaire-backend er en ASP.NET Core-applikation med flere lag, der håndterer:

- **Håndtering af spørgeskemaer**: Opret, administrer og udrul spørgeskemaer med fleksible skabeloner
- **Brugergodkendelse og -autorisation**: LDAP-baseret godkendelse med håndtering af JWT-tokens
- **Omfattende logning**: Logningssystem med flere mål (fil, database, konsol)
- **Konfigurationshåndtering**: Fleksibelt indstillingssystem med standardkonfigurationer
- **Datalagring**: Entity Framework Core med SQL Server-integration

## Arkitektur

Backenden følger et clean architecture-mønster med tydelig ansvarsadskillelse på tværs af flere projekter:

### Kernekomponenter

#### API-lag (`API/`)
Det primære Web API-projekt, der fungerer som indgangspunkt for alle HTTP-anmodninger. Det er bygget med ASP.NET Core 8.0 og omfatter:

- **Controllere**: RESTful API-endpoints til al væsentlig funktionalitet
  - `ActiveQuestionnaireController` - Håndter aktive spørgeskemasessioner
  - `AuthController` - Håndter brugergodkendelse og -autorisation
  - `QuestionnaireTemplateController` - Håndter spørgeskemaskabeloner
  - `UserController` - Handlinger til brugeradministration
  - `SystemController` - Systemtilstand og konfiguration
  - `LogsController` - Endpoints til applikationslogning
  - `SocketController` - Håndtering af WebSocket-forbindelser

- **Tjenester**: Forretningslogiklag med centrale applikationstjenester
- **Godkendelse**: JWT-baseret godkendelse med LDAP-integration
- **Middleware**: Brugerdefineret middleware til behandling af anmodninger og fejlhåndtering

#### Databaselag (`Database/`)
Et datatilgangslag baseret på Entity Framework Core, der leverer:

- **Modeller**: Entitetsdefinitioner for alle databasetabeller
- **Repository-mønster**: Abstraktion af datatilgang med grænseflader
- **Migrationer**: Versionsstyring og opdateringer af databaseskemaet
- **Kontekst**: Konfiguration af DbContext og håndtering af databaseforbindelser
- **Udvidelser**: Brugerdefinerede forespørgselsmetoder og værktøjer til datamapping

#### Logningssystem (`Logging/`)
Omfattende logningsinfrastruktur med understøttelse af flere mål:

- **Fillogning**: Struktureret fillogning med rotation
- **Databaselogning**: Applikationshændelser gemt i databasen
- **Konsollogning**: Output til udvikling og fejlsøgning
- **Brugerdefinerede loghændelser**: Typede loghændelser til forskellige scenarier

#### Indstillingshåndtering (`Settings/`)
Centraliseret system til konfigurationshåndtering:

- **Konfigurationsmodeller**: Stærkt typede indstillingsklasser
- **Standardkonfigurationer**: Automatisk generering af standardindstillinger
- **Runtime-konfiguration**: Dynamiske konfigurationsopdateringer
- **Validering**: Konfigurationsvalidering og fejlhåndtering

#### Test (`UnitTests/`)
Omfattende testpakke, der dækker:

> [!INFO]
> 🚧 Under udarbejdelse 🚧

## Vigtige funktioner

### Godkendelse og sikkerhed
- **LDAP-integration**: Godkendelse via virksomhedens katalogtjeneste
- **JWT-tokens**: Sikker, tilstandsløs godkendelse med understøttelse af refresh-tokens
- **Rollebaseret autorisation**: Finkornet tilladelsessystem
- **Sikkerhedsheadere**: CORS, HTTPS-omdirigering og sikkerhedspolitikker

### Håndtering af spørgeskemaer
- **Skabelonsystem**: Fleksibel oprettelse og håndtering af spørgeskemaskabeloner
- **Svarsporing**: Omfattende indsamling og analyse af svar
- **Statushåndtering**: Fuldstændig håndtering af spørgeskemaers livscyklus

### Datahåndtering
- **Entity Framework Core**: Moderne ORM med LINQ-understøttelse
- **Repository-mønster**: Ren abstraktion af datatilgang
- **Migrationer**: Automatisk håndtering af databaseskema
- **Seed-data**: Standardskabeloner og -konfigurationer til spørgeskemaer

### Overvågning og diagnostik
- **Struktureret logning**: Omfattende sporing af applikationshændelser
- **Tilstandskontroller**: Overvågning af systemtilstand
- **Fejlhåndtering**: Global undtagelseshåndtering med detaljerede fejlsvar

## Teknologistak

- **.NET 10**: Nyeste .NET-framework med forbedret ydeevne
- **ASP.NET Core 8**: Moderne webframework til opbygning af API'er
- **Entity Framework Core 9**: Objekt-relationel mapping (ORM)
- **SQL Server**: Primær databasemotor
- **JWT Authentication**: Implementering af JSON Web Token
- **LDAP**: Lightweight Directory Access Protocol til godkendelse
- **Swagger/OpenAPI**: API-dokumentation og -test
- **Newtonsoft.Json**: JSON-serialisering og -deserialisering

## Kom godt i gang

Backenden er designet til nem udrulning og konfiguration. Ved første kørsel udfører den automatisk følgende:

1. Opretter standardkonfigurationsfiler, hvis de ikke findes
2. Opretter databaseskemaet via Entity Framework-migrationer
3. Indlæser standardskabeloner til spørgeskemaer
4. Konfigurerer logningsmål ud fra indstillingerne

## Dokumentationens struktur

Dokumentationen dækker:

- **API-reference**: Detaljeret dokumentation af endpoints med eksempler
- **Databaseskema**: Entitetsrelationer og datamodeller
- **Konfigurationsvejledning**: Indstillinger og udrulningsmuligheder
- **Udviklingsvejledning**: Opsætningsinstruktioner til bidragydere
- **Arkitekturdetaljer**: Uddybende tekniske implementeringsdetaljer

Uanset om du integrerer med API'et, bidrager til kodebasen eller udruller applikationen, giver denne dokumentation en omfattende vejledning til arbejdet med NextQuestionnaire-backend.
