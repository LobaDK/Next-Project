# Frontend-dokumentation

**Sprog:** [English](../../frontend/index.md) | Dansk

## Projektoversigt

NextQuestionnaire-frontend er en moderne Angular-applikation, der giver en intuitiv brugerflade til administration af spørgeskemaer. Den er bygget med Angular og Tailwind CSS og giver en responsiv oplevelse for administratorer og øvrige brugere.

## Projektstruktur

Mappen `angular-src` indeholder hele Angular-applikationens kildekode og konfigurationsfiler.

### Mappestruktur for `src/app`

Mappen `src/app` indeholder applikationens komponenter, services, modeller og konfiguration.

#### Centrale konfigurationsfiler

- **`app.config.ts`**: Indeholder globale indstillinger og konstanter, som indlæses ved opstart i `main.ts`. Filen indeholder også logik til at skifte mellem testdata og rigtige services.

  > **Advarsel:** Testservice-funktionaliteten er forældet. Det anbefales ikke at bruge testservices i den nuværende version.
  >
  > **Bemærk:** Hvis du bruger testservices, skal deres navne og returtyper stemme overens med de rigtige services. Skiftet styres via `useClass` i denne fil ud fra indstillingerne i `environment.development.ts` eller `environment.ts`.

- **`app.routes.ts`**: Knytter URL'er til de tilsvarende komponenter.

#### `src/app/Core`

Indeholder kernefunktionalitet, herunder godkendelse og konfiguration af sidehovedet.

##### Guards og interceptors

- **Interceptors**: Tilføjer automatisk JWT-tokenet fra browserens lokale lager til udgående HTTP-forespørgsler.
- **Guards**: Beskytter ruter mod uautoriseret adgang. En guard kan eksempelvis kontrollere en elevs forbindelse og rolle, før eleven får adgang til et dashboard.

#### `src/app/Features`

Indeholder funktionalitet for de enkelte sider og funktioner:

- Hjemme- og login-side
- Sider til skabeloner
- Administration af spørgeskemaer
- Andre funktionsspecifikke komponenter

#### `src/app/Shared`

Indeholder genanvendelige komponenter og modeller, såsom bruger- og skabelonmodeller, indlæsningskomponenter, paginering og fælles brugerfladekomponenter.

## Centrale funktioner

### Godkendelse og sikkerhed

- **JWT-tokenhåndtering**: Tokens lagres lokalt og tilføjes automatisk til API-forespørgsler.
- **Rutebeskyttelse**: Guards begrænser adgang til beskyttede ruter.
- **Rollebaseret adgang**: Brugere har forskellige rettigheder efter deres rolle.

### API-integration

- **Miljøbaseret konfiguration**: API-URL'er læses fra miljøfiler.
- **Proxy**: Udviklingsproxy gør integration med backenden enkel.
- **Testservices**: Kan vælges i udviklings- og testmiljøer, men er forældede.

### Internationalisering (i18n)

Applikationen har danske og engelske oversættelser i `assets`:

- `da.json`: danske oversættelser
- `en.json`: engelske oversættelser

### API og proxy under udvikling

Frontend kalder den relative sti `/api` under udvikling. Angular-proxyen fjerner præfikset og videresender forespørgslen til API'ets rod:

- Frontend-forespørgsel: `http://localhost:4200/api/active-questionnaire`
- Proxyens mål: `https://127.0.0.1:7135/active-questionnaire`

I produktion hoster IIS frontenden på webstedets rod og API'et som en underordnet applikation med aliaset `api`.

## Teknologistak

- **Angular**: Webframework
- **Tailwind CSS**: CSS-framework til responsivt design
- **TypeScript**: Typesikkert JavaScript
- **ngx-translate**: Bibliotek til oversættelser
- **JWT**: JSON Web Token til godkendelse

## Kom godt i gang

- Node.js (seneste LTS-version)
- Angular CLI
- npm

Se [udviklingsopsætningen](getting-started.md) for installations- og startvejledningen.

## Arkitektur

Frontend følger Angular-praksis med tydelig opdeling:

- **Core**: Godkendelse, guards, interceptors og centrale services
- **Features**: Side- og funktionsspecifik logik
- **Shared**: Genanvendelige komponenter, modeller og hjælpefunktioner

Opdelingen understøtter vedligeholdelse, test og videreudvikling.
