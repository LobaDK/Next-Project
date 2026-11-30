# Godkendelsessystem

**Sprog:** [English](../../frontend/authentication.md) | Dansk

## Oversigt

NextQuestionnaire-frontend bruger JWT-baseret godkendelse.

## Teknologi

- **JWT-tokens**: Gemmes i `localStorage` til håndtering af sessioner.
- **HTTP-interceptors**: Tilføjer automatisk tokens til API-forespørgsler.
- **Route guards**: Beskytter mod uautoriseret adgang.

## Godkendelsesforløb

1. Brugeren indsender sine loginoplysninger på loginsiden.
2. Backenden validerer loginoplysningerne og returnerer et JWT-token.
3. Tokenet gemmes i `localStorage`.
4. Guards beskytter ruter ud fra godkendelsesstatus.
5. Interceptors tilføjer automatisk tokenet til API-forespørgsler.

## Håndtering af tokens

- **Lagring**: JWT-tokens gemmes i browserens `localStorage`.
- **Automatisk tilføjelse**: HTTP-interceptors tilføjer headeren `Authorization: Bearer <token>`.
- **Udløb**: Ugyldige tokens medfører viderestilling til start- eller loginsiden.

## Rutebeskyttelse

Guards kontrollerer:

- Om brugeren er logget ind
- Brugerens rolle og rettigheder
- Tokenets gyldighed

### Brugerroller

- **Elever**: Adgang til tildelte spørgeskemaer. Kan besvare spørgeskemaer og se deres svarhistorik.
- **Lærere**: Kan tildele spørgeskemaer til grupper, se svar fra tildelte spørgeskemaer og administrere brugergrupper. Har også elevens funktioner, når de er tildelt spørgeskemaer.
- **Administratorer**: Kan oprette, redigere og slette skabeloner, administrere applikationsindstillinger og se systemlogge. Har også lærerens funktioner.
- **Superadministratorer**: Har alle administratorrettigheder samt mulighed for at ændre brugeres roller og rettigheder og administrere hele systemet.

## Centrale funktioner

- **Automatisk loginstatus**: Guards kontrollerer godkendelse ved rutenavigation.
- **Vedvarende token**: Loginstatus bevares på tværs af browsersessioner.
- **Fejlhåndtering**: Mislykket godkendelse sender brugeren til login med en fejlmeddelelse.
- **Viderestilling efter login**: Brugeren sendes tilbage til den ønskede side efter login.
- **Sikkert logout**: Token fjernes, og sessionen afsluttes.
