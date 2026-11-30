# Kom godt i gang med frontendudvikling

**Sprog:** [English](../../frontend/getting-started.md) | Dansk

## Forudsætninger

- **Node.js** (version 18 eller nyere)
- **Angular CLI** (seneste version)
- **npm**

## Udviklingsopsætning

### 1. Installer afhængigheder

Kør kommandoen fra mappen `angular-src`:

```bash
npm install
```

### 2. Start udviklingsserveren

```bash
ng serve
```

Applikationen er tilgængelig på `http://localhost:4200`.

## Konfiguration

### Miljøfiler

- `src/environments/environment.ts`: produktionsindstillinger
- `src/environments/environment.development.ts`: udviklingsindstillinger

### Testservices

> **Advarsel:** Testservice-funktionaliteten er forældet. Det anbefales kraftigt at bruge de rigtige API-services i stedet.

Testservices kan vælges ved at sætte flaget `useMock` i miljøfilen:

```typescript
// environment.development.ts
export const environment = {
    production: false,
    useMock: true,  // Brug testservices i stedet for det rigtige API
    apiUrl: "/api"
};
```

Når `useMock: true`, skifter providers i `app.config.ts` automatisk til testimplementationerne:

- AuthService → MockAuthService
- HomeService → MockHomeService
- TemplateService → MockTemplateService
- osv.

**Bemærk:** Forældede testfiler, der ikke længere er synkroniseret med applikationen, kan forårsage uventede fejl.

### API-proxy

Når backenden anvendes (`useMock: false`), videresender udviklingsproxyen `/api`-forespørgsler til `https://127.0.0.1:7135` og fjerner `/api`-præfikset. API'et kører ved sin rod lokalt; i produktion tilføjer IIS præfikset `/api` via den underordnede applikation.

```bash
ng serve --configuration development
```

## Byg

### Udviklingsbuild

```bash
ng build
```

### Produktionsbuild

```bash
ng build --configuration production
```

Produktionsbuildet minimerer og optimerer pakker, fjerner ubrugt kode og placerer resultatet i `dist/browser/`. Grænser for pakkestørrelse: advarsel ved 500 KB og fejl ved 1 MB for den indledende pakke.

### Udrulning

Efter et vellykket produktionsbuild skal indholdet af `dist/browser/` placeres i frontend-webstedets IIS-rod.

Angular bruger den medfølgende `src/web.config` (kopieres til buildmappen) til klientbaseret ruteføring. Installer IIS URL Rewrite, og udrul filen sammen med frontenden. Konfigurer API'et som en underordnet IIS-applikation med aliaset `api` under frontend-webstedet, og peg den på API'ets `dotnet publish`-output. Frontend og API deler dermed samme origin, for eksempel `https://questionnaire.domain.com` og `https://questionnaire.domain.com/api`.

Frontendens IIS-regel udelader `/api`-forespørgsler, så de når den underordnede applikation. Der kræves ingen reverse proxy-regel. Sørg for, at API-applikationens app-pool-identitet (`IIS AppPool\<pool name>`) har læse- og skriverettigheder (Modify) til API'ets publiceringsmappe; se [backendens IIS-vejledning](../backend/getting-started.md#iis-udrulning-windows).

## Almindelige problemer

- **Port 4200 er optaget**: Brug `ng serve --port 4201`.
- **Proxyfejl**: Kontrollér, at backenden kører på `https://127.0.0.1:7135`. Udviklingsproxyen fjerner `/api` før videresendelse.
- **Buildfejl**: Kontrollér TypeScript-fejl med `npx tsc --noEmit`.
- **Advarsler om pakkestørrelse**: Undersøg og optimer store afhængigheder.
