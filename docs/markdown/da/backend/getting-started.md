# Kom godt i gang

**Sprog:** Dansk | [English](../../backend/getting-started.md)

Denne vejledning hjælper dig med at konfigurere NextQuestionnaire-backendprojektet til udvikling, test eller produktionsudrulning. Uanset om du er udvikler, bidragyder eller slutbruger, gennemgår vejledningen alle nødvendige trin.

## Forudsætninger

### Påkrævet software

Før du begynder, skal du sikre dig, at følgende er installeret på dit system:

#### Til udvikling og udrulning
- **.NET 10 SDK eller nyere** - [Download fra Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0)
- **SQL Server** (LocalDB, Express eller fuld version)
  - **Windows**: SQL Server Express eller SQL Server Developer Edition
  - **Linux/macOS**: SQL Server i Docker eller SQL Server Express
- **Git** - [Download fra git-scm.com](https://git-scm.com/)

#### Til dokumentation (valgfrit)
- **DocFX** - Til generering af dokumentation
  ```bash
  dotnet tool install -g docfx
  ```

#### Udviklingsværktøjer (anbefalet)
- **Visual Studio 2022** (Windows) eller **Visual Studio Code** (på tværs af platforme)
- **SQL Server Management Studio (SSMS)** eller **Azure Data Studio**
- **Postman** eller et lignende API-testværktøj. Swagger er også tilgængelig i udviklingstilstand.

### Systemkrav

- **OS**: Windows 10/11, macOS 10.15+ eller Linux (Ubuntu 18.04+, CentOS 7+)
- **RAM**: Minimum 4 GB, anbefalet 8 GB+
- **Lagerplads**: Mindst 2 GB ledig plads
- **Netværk**: Internetforbindelse til download af pakker

## Hurtig start

### 1. Klon repository'et

```bash
git clone https://github.com/LobaDK/Next-Project.git
cd Next-Project/Backend
```

### 2. Opsætning af database

#### Mulighed A: SQL Server LocalDB (Windows)
LocalDB installeres automatisk sammen med Visual Studio og .NET SDK på Windows.

#### Mulighed B: SQL Server i Docker (på tværs af platforme)
```bash
# Pull and run SQL Server container
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrongPassword123" \
   -p 1433:1433 --name sqlserver \
   -d mcr.microsoft.com/mssql/server:2022-latest
```

#### Mulighed C: SQL Server Express (Windows)
Download og installer SQL Server Express fra Microsofts websted.

### 3. Konfigurer forbindelsesstrengen

Applikationen opretter automatisk en `config.json`-fil med standardindstillinger ved første kørsel. Du kan også oprette den manuelt:

```json
{
  "Database": {
    "ConnectionString": "Server=localhost,1433;Database=QuestionnaireDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True"
  },
  "JWT": {
    "AccessTokenSecret": "your-secure-access-token-secret-key-here-minimum-32-characters",
    "RefreshTokenSecret": "your-secure-refresh-token-secret-key-here-minimum-32-characters",
    "TokenTTLMinutes": 30,
    "RenewTokenTTLDays": 30,
    "Issuer": "next.dev",
    "Audience": "next.dev"
  },
  "LDAP": {
    "Host": "your-ldap-server",
    "Port": 389,
    "SSLPort": 636,
    "UseSSL": true,
    "FQDN": "your.domain.com",
    "BaseDN": "OU=Users,DC=your,DC=domain,DC=com",
    "SA": "admin-user",
    "SAPassword": "admin-password"
  },
  "CORS": {
    "AllowedOrigins": [
      "https://questionnaire.domain.com"
    ]
  },
  "Logging": {
    "LogLevel": {
      "Default": "error",
      "Microsoft": "warning"
    },
    "Console": {
      "IsEnabled": true,
      "LogLevel": {
        "Default": "warning",
        "Microsoft.Hosting.Lifetime": "information"
      }
    },
    "FileLogger": {
      "IsEnabled": true,
      "LogLevel": {
        "Default": "warning",
        "API": "information",
        "Database": "information",
        "Microsoft.EntityFrameworkCore.Migrations": "information"
      },
      "Path": "./app.log"
    },
    "DBLogger": {
      "IsEnabled": true,
      "LogLevel": {
        "Default": "warning",
        "API": "information",
        "Database": "information",
        "Microsoft.EntityFrameworkCore.Migrations": "information"
      }
    }
  }
}
```

### 4. Byg og kør

```bash
# Navigate to the API project
cd API

# Restore packages
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

API'et er tilgængeligt på:
- **HTTPS**: https://localhost:7135
- **HTTP**: http://localhost:5284
- **Swagger UI**: https://localhost:7135 (i Development-tilstand)

## Detaljerede opsætningsinstruktioner

### Opsætning af udviklingsmiljø

#### 1. Oversigt over projektstrukturen
```
Backend/
├── API/                   # Main Web API project
├── Database/              # Entity Framework Core data layer
├── Logging/               # Custom logging infrastructure
├── Settings/              # Configuration management
├── UnitTests/             # Test projects
docs/                      # Documentation (DocFX)
```

#### 2. Bygning af løsningen

Brug af Visual Studio:
1. Åbn `Backend.sln` i Visual Studio
2. Angiv `API` som startprojekt
3. Build → Build Solution (Ctrl+Shift+B)
4. Debug → Start Debugging (F5)

Brug af kommandolinjen:
```bash
# From the Backend directory
dotnet build Backend.sln

# Run the API project
cd API
dotnet run
```

#### 3. Databaseinitialisering
Applikationen bruger Entity Framework Core med automatiske migrationer. Ved første kørsel:

1. Applikationen opretter automatisk databasen, hvis den ikke findes
2. Alle ventende migrationer anvendes
3. Standarddata seedes

Sådan køres migrationer manuelt:
> [!NOTE]
> Sørg for, at den ønskede databaseplacering er konfigureret i filen `config.json` på forhånd.
```bash
cd Database
dotnet ef database update --startup-project ../API
```

### Konfigurationsvejledning

#### Applikationsindstillinger

Applikationen bruger `config.json` til al konfiguration under kørsel. Hvis filen ikke findes, genereres den automatisk med standardværdier ved første kørsel. Applikationen læser alle indstillinger udelukkende fra denne fil, hvilket gør konfigurationshåndteringen enkel og centraliseret.

##### CORS-konfiguration
```json
{
  "CORS": {
    "AllowedOrigins": [
      "https://questionnaire.domain.com"
    ]
  }
}
```
`AllowedOrigins` er en liste over origins, der må foretage cross-origin-anmodninger. Når frontend og API hostes på samme origin, hvor API'et ligger under `/api`, behandler browsere deres anmodninger som same-origin, og CORS er ikke nødvendigt. Tilføj kun frontendens origin her, hvis den hostes på en anden origin.

#### Vigtige konfigurationsafsnit

##### Databasekonfiguration
```json
{
  "Database": {
    "ConnectionString": "Your SQL Server connection string"
  }
}
```

##### Godkendelseskonfiguration
> </details>
```json
{
  "JWT": {
    "AccessTokenSecret": "32+ character secret key",
    "RefreshTokenSecret": "32+ character secret key",
    "TokenTTLMinutes": 30,
    "RenewTokenTTLDays": 30,
    "Issuer": "your-issuer",
    "Audience": "your-audience"
  }
}
```
> [!NOTE]
> `TokenTTLMinutes` bestemmer, hvor længe access-tokenet er gyldigt. Varigheden er typisk kort, f.eks. 30 minutter. Den angiver ikke, hvor længe brugeren forbliver logget på.
>
> `RenewTokenTTLDays` bestemmer, hvor længe refresh-tokenet er gyldigt. Varigheden er typisk længere, f.eks. 30 dage. Refresh-tokenet angiver i sidste ende den maksimale periode, en bruger kan forblive logget på uden aktivitet.
> <details>
> <summary>Hvorfor?</Summary>
> Access-tokens har kort levetid for at minimere risikoen, hvis de kompromitteres. Hvis et access-token stjæles, kan en angriber kun bruge det i en begrænset periode (f.eks. 30 minutter). Derefter udløber tokenet, og angriberen skal skaffe et nyt.<br /><br />
>Refresh-tokens har derimod lang levetid og kan bruges til at få nye access-tokens uden at kræve, at brugeren logger på igen. Dermed kan brugere forblive logget på i længere perioder (f.eks. 30 dage) uden hyppige afbrydelser, samtidig med at sikkerheden bevares ved at begrænse access-tokenets levetid. Der udstedes også et nyt refresh-token ved hver fornyelse, så brugeren får en længere frist (f.eks. 30 dage) uden aktivitet, før vedkommende logges ud.


##### LDAP-konfiguration
```json
{
  "LDAP": {
    "Host": "ldap-server-address",
    "Port": 389,
    "SSLPort": 636,
    "UseSSL": true,
    "FQDN": "domain.com",
    "BaseDN": "OU=Users,DC=domain,DC=com",
    "SA": "service-account",
    "SAPassword": "service-account-password"
  }
}
```
> [!NOTE]
> `Host` kan være et domænenavn eller en IP-adresse.
>
> `Port` er LDAP-standardporten (typisk 389 for ukrypterede forbindelser).
>
> `SSLPort` er den port, der bruges til SSL/TLS-krypterede LDAP-forbindelser (typisk 636 for LDAPS).
>
> `UseSSL` aktiverer SSL/TLS-kryptering for LDAP-forbindelser. Når værdien er `true`, bruges `SSLPort` i stedet for standardporten `Port`.
>
> `FQDN` er maskinens fuldt kvalificerede domænenavn. Hvis serveren er en Active Directory-server, er det sandsynligvis navnet på den maskine, der hoster AD- og forest-domænet (f.eks. `adserver.domain.com`).
>
> `BaseDN` er basis-DN'et for LDAP-søgninger. Det er typisk den organisatoriske enhed (OU), hvor brugerkonti findes, sammen med domænekomponenterne (DC). Hvis brugerne f.eks. ligger i en OU kaldet "Users" i domænet "domain.com", vil BaseDN være `OU=Users,DC=domain,DC=com`.
>
> `SA`/`SAPassword` er tjenestekontoens brugernavn og adgangskode, der bruges til at oprette binding til LDAP-serveren ved søgninger. Kontoen bør have læseadgang til brugerobjekterne i den angivne BaseDN.

##### Logningskonfiguration
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "error",
      "Microsoft": "warning"
    },
    "Console": {
      "IsEnabled": true,
      "LogLevel": {
        "Default": "warning",
        "Microsoft.Hosting.Lifetime": "information"
      }
    },
    "FileLogger": {
      "IsEnabled": true,
      "LogLevel": {
        "Default": "warning",
        "API": "information",
        "Database": "information",
        "Microsoft.EntityFrameworkCore.Migrations": "information"
      },
      "Path": "./app.log"
    },
    "DBLogger": {
      "IsEnabled": true,
      "LogLevel": {
        "Default": "warning",
        "API": "information",
        "Database": "information",
        "Microsoft.EntityFrameworkCore.Migrations": "information"
      }
    }
  }
}
```
> [!NOTE]
> Logningskonfigurationen giver mulighed for at aktivere eller deaktivere forskellige logningsmål (Console, File, Database) og angive logniveauer for forskellige komponenter. Tilpas indstillingerne til miljøet (Development eller Production) for at styre logmeddelelsernes detaljeringsgrad og destination.
>
> `LogLevel` kan bruges til at angive logniveauet for en bestemt komponent (namespace). Hvis `API` f.eks. sættes til `Information`, logges alle informationsmeddelelser og højere niveauer (Warning, Error, Critical) fra API-projektet. Hvis `Default` sættes til `Error`, logges kun fejl- og kritiske meddelelser fra alle andre komponenter.

### Produktionsudrulning

#### IIS-udrulning (Windows)

Produktionsopsætningen bruger ét IIS-websted til Angular-frontend og en indlejret IIS-applikation til API'et:

```text
https://questionnaire.domain.com/       -> Angular frontend (website root)
https://questionnaire.domain.com/api/    -> ASP.NET Core API (child application)
```

1. **Installer forudsætninger:** Installer IIS, .NET 10 ASP.NET Core Hosting Bundle og IIS URL Rewrite-modulet (påkrævet af Angular SPA-fallbackreglen).
2. **Publicer API'et:**
   ```bash
   dotnet publish Backend/API/API.csproj -c Release -o ./publish/api
   ```
3. **Byg frontend** fra `angular-src` med `npm ci` og `npm run build -- --configuration production`. Kopiér indholdet af `dist/browser/` til en separat frontendmappe.
4. **Opret IIS-webstedet:** Peg webstedets rod på frontendmappen, og konfigurer dets HTTPS-binding/certifikat til `questionnaire.domain.com`.
5. **Tilføj API-underapplikationen:** Tilføj en applikation med aliaset `api` under frontendwebstedet i IIS Manager, og peg den på API'ets publiceringsmappe. Tildel en separat application pool, der er konfigureret til **No Managed Code**. Konfigurer ikke en reverse proxy; IIS-applikationens indlejring leverer URL-præfikset `/api`.
6. **Konfigurer API'et:** Angiv `ASPNETCORE_ENVIRONMENT` til `Production` for API-applikationen, og konfigurer dens `config.json` i publiceringsmappen. Giv kontoen `IIS AppPool\<pool name>` **læse- og skriverettigheder** (Modify) til API'ets publiceringsmappe via mappens sikkerhedsindstillinger i Windows; erstat `<pool name>` med navnet på API-applikationens application pool. Giv også app-pool-identiteten adgang til andre nødvendige filer og tjenester.

Frontendens `src/web.config` omskriver Angular-ruter til `index.html`, mens `/api`-anmodninger sendes videre til den indlejrede applikation. API'ets controllere bruger applikationsrelative ruter, så IIS eksponerer dem under underapplikationens sti `/api`. API'ets interne rute `/system/health` er f.eks. tilgængelig eksternt på `/api/system/health`.

#### Docker-udrulning

Opret en `Dockerfile` i API-mappen:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["API/API.csproj", "API/"]
COPY ["Database/Database.csproj", "Database/"]
COPY ["Logging/Logging.csproj", "Logging/"]
COPY ["Settings/Settings.csproj", "Settings/"]
RUN dotnet restore "API/API.csproj"
COPY . .
WORKDIR "/src/API"
RUN dotnet build "API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "API.dll"]
```

Byg og kør:
```bash
docker build -t nextquestionnaire-api .
docker run -p 8080:80 nextquestionnaire-api
```

#### Udrulning som Linux-tjeneste

1. **Publicer applikationen:**
   ```bash
   dotnet publish -c Release -o /var/www/nextquestionnaire
   ```

2. **Opret systemd-tjenestefilen** (`/etc/systemd/system/nextquestionnaire.service`):
   ```ini
   [Unit]
   Description=NextQuestionnaire API
   After=network.target

   [Service]
   Type=notify
   ExecStart=/usr/bin/dotnet /var/www/nextquestionnaire/API.dll
   Restart=always
   RestartSec=10
   KillSignal=SIGINT
   SyslogIdentifier=nextquestionnaire
   User=www-data
   Environment=ASPNETCORE_ENVIRONMENT=Production

   [Install]
   WantedBy=multi-user.target
   ```

3. **Aktivér og start tjenesten:**
   ```bash
   sudo systemctl enable nextquestionnaire
   sudo systemctl start nextquestionnaire
   ```

### Test

#### Kørsel af enhedstests
> [!INFO]
> 🚧 WIP 🚧

#### API-test

Applikationen indeholder Swagger UI til interaktiv API-test:
- **Development**: Available at the root URL (https://localhost:7135)
- **Production**: Disabled by default for security

Eksempler på API-endpoints:
- `GET /system/health` - Health check when running the API directly in development
- `POST /auth/login` - User authentication when running the API directly in development
- `GET /questionnaire-template` - List questionnaire templates when running the API directly in development

Når API'et hostes som en IIS-underapplikation, skal `/api` tilføjes foran disse stier (f.eks. `GET https://questionnaire.domain.com/api/system/health`).

### Fejlfinding

#### Almindelige problemer

**Fejl ved databaseforbindelse:**
- Kontrollér, at SQL Server kører
- Kontrollér forbindelsesstrengen i `config.json`
- Sørg for, at databasebrugeren har de nødvendige tilladelser

**Problemer med godkendelse:**
- Kontrollér, at JWT-hemmelighederne er konfigureret korrekt
- Kontrollér LDAP-indstillingerne, hvis LDAP-godkendelse bruges
- Sørg for, at indstillingerne for tokenudløb er passende

**Portkonflikter:**
- Standardporte: 7135 (HTTPS), 5284 (HTTP)
- Rediger portene i `launchSettings.json` efter behov

**Manglende afhængigheder:**
```bash
# Clear NuGet cache and restore
dotnet nuget locals all --clear
dotnet restore
```

#### Logning og diagnostik

Applikationen leverer omfattende logning:
- **Konsollogge** under udvikling
- **Fillogge** i mappen `logs`
- **Databaselogge** i tabellen ApplicationLogs
- **Tilstandskontrol-endpoint** på `/system/health`, når API'et køres direkte, eller `/api/system/health` under IIS-underapplikationen

#### Få hjælp

- **Issues**: Opret et issue i GitHub-repository'et
- **Dokumentation**: Se API-dokumentationen, der er genereret af DocFX
- **Logge**: Se applikationsloggene for detaljerede fejl oplysninger

### Næste trin

Efter en vellykket opsætning:

1. **Udforsk API'et** med Swagger UI
2. **Gennemgå dokumentationen** for en detaljeret API-reference
3. **Konfigurer frontendapplikationen** (hvis relevant)
4. **Konfigurer overvågning** og alarmering til produktionsudrulninger
5. **Konfigurer automatiske sikkerhedskopier** af databasen

### Udviklingsarbejdsgang

For bidragydere og udviklere:

1. **Opret en feature-branch** fra main-branchen
2. **Foretag dine ændringer** i overensstemmelse med kodningsstandarderne
3. **Kør testene** for at sikre, at intet er gået i stykker
4. **Opdater dokumentationen** efter behov
5. **Send en pull request** til gennemgang

Projektet følger almindelig .NET-udviklingspraksis og indeholder omfattende enhedstests, der sikrer kodekvaliteten.