# Dokumentation til NextQuestionnaire

**Sprog:** [English](../index.md) | Dansk

## Introduktion

Velkommen til dokumentationen for NextQuestionnaire. Projektet er en full-stack-applikation til administration af spørgeskemaer med en moderne Angular-frontend og en ASP.NET Core-backend. Applikationen understøtter oprettelse og administration af spørgeskemaer, brugerlogin og lagring af data.

## Projektoversigt

Projektet består af to hoveddele:

### Frontend (Angular)

En moderne, responsiv webapplikation med blandt andet:

- Interaktive spørgeskemaer
- Administrationsværktøjer
- Visualisering af data
- Mobilvenligt design

### Backend (ASP.NET Core)

Et API bygget med .NET, der håndterer:

- **Administration af spørgeskemaer**: Opret, administrer og udgiv spørgeskemaer med fleksible skabeloner.
- **Godkendelse og adgangskontrol**: LDAP-baseret godkendelse og håndtering af JWT-tokens.
- **Logning**: Logning til filer, database og konsol.
- **Konfiguration**: Fleksibelt indstillingssystem med standardkonfiguration.
- **Lagring af data**: Entity Framework Core med SQL Server.

## Teknologier

### Frontend

- **Angular**: TypeScript-baseret webframework
- **Tailwind CSS**: Utility-first CSS-framework
- **TypeScript**: Typesikkert JavaScript

### Backend

- **.NET 10**: .NET-platformen
- **ASP.NET Core**: Framework til web-API'er
- **Entity Framework Core 9**: ORM til dataadgang
- **SQL Server**: Primær database
- **JWT**: JSON Web Token-godkendelse
- **LDAP**: Lightweight Directory Access Protocol til godkendelse

## Dokumentation

### [Frontend](../markdown/da/frontend/index.md)

Læs om Angular-applikationen, dens arkitektur og opsætning.

### [Backend](../markdown/da/backend/index.md)

Læs om ASP.NET Core-backenden, API'et, databasen og konfigurationen.

### [API-dokumentation](../markdown/da/backend/API/controller-design.md)

Læs om API'ets design og dets komponenter.

## Kom godt i gang

Vælg den relevante vejledning for at sætte udviklingsmiljøet op:

- [Opsætning af frontend](../markdown/da/frontend/getting-started.md)
- [Opsætning af backend](../markdown/da/backend/getting-started.md)

## Projektstruktur

```text
NextQuestionnaire/
├── angular-src/          # Angular-frontend
├── Backend/              # ASP.NET Core-backend
│   ├── API/              # Web-API
│   ├── Database/         # Dataadgangslag
│   ├── Logging/          # Logningsinfrastruktur
│   ├── Settings/         # Konfiguration
│   └── UnitTests/        # Tests
└── docs/                 # Dokumentation (dette websted)
```

Dokumentationen hjælper dig med at forstå, udvikle, udrulle og integrere med NextQuestionnaire.
