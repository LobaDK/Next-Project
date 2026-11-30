# Design

> [!TIP]
> Hvis det er svært at planlægge fremad og designe controlleren/endpointet først, kan du prøve at vende rækkefølgen helt om. Start med at designe det sidste led, der bliver kaldt eller brugt i kæden, og arbejd baglæns derfra. Hvis du allerede ved, hvordan databasen, tjenesten eller andre komponenter skal se ud, kan det være nemmere at designe controlleren/endpointet omkring dem.

## Controller
**Placering: `Backend/API/Controllers/`**

Følg navngivningskonventionen, hvor controllerens navn slutter med "Controller" (f.eks. `UserController.cs`). Det bidrager til ensartethed og tydelighed i kodebasen.

## DTO
**Placering: `Backend/API/DTO/`**

Når du designer en ny controller eller et endpoint, skal du begynde med at definere de nødvendige Data Transfer Objects (DTO'er). DTO'er indkapsler de data, der sendes til og fra API'et. De sikrer, at kun de nødvendige data eksponeres, og kan også hjælpe med validering. Swagger bruger desuden DTO'erne til at generere præcis API-dokumentation, hvilket understøtter udvikling og klientintegration.
> [!NOTE]
> DTO'er skal stadig følge C#'s navngivningskonventioner, dvs. PascalCase for klassenavne og egenskaber. De konverteres automatisk til camelCase i JSON-svaret.

> [!NOTE]
> Disse DTO'er behøver ikke nødvendigvis at blive brugt eller eksponeret via API'et. DTO'er kan også bruges til data, der sendes mellem API'et og andre lag (f.eks. tjenester eller repositories), for at sikre dataintegritet og adskillelse af ansvar.

### Anmodnings-DTO
**Placering: `Backend/API/DTO/Requests/`**

Anmodnings-DTO'en definerer datastrukturen, som klienten skal sende til API'et ved en anmodning. Det omfatter de parametre, body-data eller query strings, som endpointet kræver for at fungere korrekt.

### Svar-DTO
**Placering: `Backend/API/DTO/Responses/`**

Svar-DTO'en definerer datastrukturen, som API'et returnerer til klienten. Den indeholder de data, klienten skal modtage efter en anmodning. Medmindre det specifikt ønskes, er det ikke nødvendigt at oprette status-/fejlsvar, da disse håndteres globalt.

> [!TIP]
> Hvis du får brug for flere svar-DTO'er med forskellig datamængde, kan du overveje at bruge arv til at oprette en grundlæggende svar-DTO og udvide den til mere specifikke anvendelser. Det kan mindske kodeduplikering og forbedre vedligeholdelsen.

## Tjeneste

**Placering: `Backend/API/Services/`**

Tjenestelaget indeholder applikationens forretningslogik. Når du designer en ny controller eller et endpoint, skal du overveje, hvilke tjenester der skal håndtere anmodningen og svaret. Tjenester bør være genanvendelige og modulære, så de er nemme at teste og vedligeholde.

> [!TIP]
> Overvej at designe en grænseflade til tjenesten i mappen `Interfaces`. Det kan abstrahere implementeringsdetaljer yderligere og gøre det nemmere at udskifte implementeringen efter behov.
