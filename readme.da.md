# Spørgeskemaprojekt

**Sprog:** [English](readme.md) | Dansk

## Projektoversigt

En spørgeskemaapplikation til elever og lærere. Brugerne får tildelt spørgeskemaer, og lærere kan sammenligne resultater.

## Teknologistak

- **Frontend**: Angular 21, Angular Material og Tailwind CSS
- **Backend**: ASP.NET Core Web API (.NET 10)
- **Database**: SQL Server med Entity Framework Core 9
- **Logning**: Serilog med brugerdefineret databaselogger
- **Dokumentation**: DocFX
- **Tests**: xUnit (projektet UnitTests)

## Kør applikationen

### Backend

1. Gå til `Backend/API`.
2. Gendan pakker: `dotnet restore`
3. Byg projektet: `dotnet build`
4. Start applikationen: `dotnet run`

> **Bemærk:** Databasen oprettes, og migreringer anvendes automatisk ved første start. Opdatér om nødvendigt `config.json` inden start.

### Backend-konfiguration

Ved første start oprettes filen `config.json` i `Backend/API` med standardindstillinger. Tilpas filen til dit miljø:

- **ConnectionString**: Databaseforbindelse, herunder SQL Server og loginoplysninger
- **JWT**: Sikre hemmeligheder til adgangs- og fornyelsestokens (mindst 32 tegn)
- **LDAP**: Indstillinger for LDAP-serveren til godkendelse

Se den [detaljerede backend-opsætningsvejledning](docs/markdown/da/backend/getting-started.md).

### Frontend

#### Udvikling

1. Gå til mappen `angular-src`.
2. Installer afhængigheder: `npm install`
3. Start udviklingsserveren: `ng serve`
4. Åbn `http://localhost:4200` i en browser.

#### Produktion

1. Gå til mappen `angular-src`.
2. Installer afhængigheder: `npm install`
3. Byg projektet: `ng build --configuration production`
4. Kopiér indholdet af `dist/browser/` til IIS-webstedets rod.
5. Udgiv API'et, og konfigurér det som en underordnet IIS-applikation med aliaset `api` under webstedet. Giv `IIS AppPool\<pool name>` (erstat `<pool name>` med API-applikationens poolnavn) læse- og skriverettigheder (Modify) til API'ets publiceringsmappe. Frontenden bruger samme origin via `/api`; der kræves ingen produktions-URL-override eller reverse proxy.

Se den [detaljerede frontend-opsætningsvejledning](docs/markdown/da/frontend/getting-started.md).

## Dokumentation

Dokumentationen bygges med DocFX fra mappen `docs/`. Installér DocFX som et globalt .NET-værktøj, og byg webstedet:

```bash
dotnet tool install -g docfx
docfx docs/docfx.json
```

Åbn `docs/_site/index.html` for at læse dokumentationen lokalt. Hvis du vil bruge en lokal webserver:

```bash
docfx serve docs/_site
```

Dokumentationswebstedet har en dansk og en engelsk sektion. Brug sproglinkene øverst på siderne eller sektionerne **English** og **Dansk** i navigationen til at skifte sprog.
