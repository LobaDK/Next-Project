# Strukturel oversigt
Dette dokument giver et overordnet indblik i arkitekturen og nøglekomponenterne i NextQuestionnaire-backend. Det beskriver hovedprojekterne, deres ansvarsområder, og hvordan de samarbejder om en samlet backendløsning.

> [!NOTE]
> API-projektet har projektreferencer til alle andre projekter. For at mindske kodeduplikering bør projektspecifik kode placeres i de respektive projekter, så API-projektet kan genbruge den.
>
> Hvis du eksempelvis har brug for en brugerdefineret undtagelse, skal den placeres i det mest relevante projekt (f.eks. Database-projektet for databaseundtagelser), hvorefter den også kan bruges i API-projektet efter behov.

## API
- **`Backend/API/Attributes/`** - Indeholder brugerdefinerede attributter.
- **`Backend/API/Controllers/`** - Indeholder API-controllerne, som håndterer indgående HTTP-anmodninger og sender dem videre til de relevante tjenester.
- **`Backend/API/DTO/`** - Indeholder Data Transfer Objects, der bruges til kommunikation mellem API'et og andre lag.
- **`Backend/API/Enums`** - Indeholder enums, der bruges i API-laget.
- **`Backend/API/Exceptions/`** - Indeholder brugerdefinerede undtagelser til fejlhåndtering.
- **`Backend/API/Extensions/`** - Indeholder udvidelsesmetoder, der forbedrer funktionaliteten.
- **`Backend/API/Interfaces/`** - Indeholder grænseflader, der definerer kontrakter for tjenester eller andre komponenter.
- **`Backend/API/Services/`** - Indeholder tjenesteklasser, der implementerer forretningslogik og kommunikerer med datalaget.
- **`Backend/API/Utils/`** - Indeholder hjælpeklasser og hjælpefunktioner.

## Database
- **`Backend/Database/Attributes/`** - Indeholder brugerdefinerede attributter.
- **`Backend/Database/Defaults/`** - Indeholder seed-data formateret som JSON.
- **`Backend/Database/DTO/`** - Indeholder Data Transfer Objects til sikker eksponering af data fra databaselaget.
- **`Backend/Database/Enums/`** - Indeholder enums, der bruges i databasen.
- **`Backend/Database/Extensions/`** - Indeholder udvidelsesmetoder, der forbedrer funktionaliteten.
- **`Backend/Database/Interfaces/`** - Indeholder grænseflader, der definerer kontrakter for repositories eller andre komponenter.
- **`Backend/Database/Migrations/`** - Indeholder Entity Framework Core-migrationsfiler til håndtering af ændringer i databaseskemaet.
- **`Backend/Database/Models/`** - Indeholder entitetsmodeller, der repræsenterer databasetabeller.
- **`Backend/Database/Repositories/`** - Indeholder repository-klasser, der håndterer datatilgang og -manipulation.
- **`Backend/Database/Utils/`** - Indeholder hjælpeklasser og hjælpefunktioner.

## Logging
- **`Backend/Logging/DBLogger/`** - Indeholder implementeringen af databaseloggeren.
- **`Backend/Logging/Extensions/`** - Indeholder udvidelsesmetoder, der forbedrer funktionaliteten.
- **`Backend/Logging/FileLogger/`** - Indeholder implementeringen af filloggeren.
- **`Backend/Logging/LogEvents/`** - Indeholder definitioner af loghændelser.

## Settings
- **`Backend/Settings/Defaults/`** - Indeholder klasser med standardværdier for indstillinger.
- **`Backend/Settings/Interfaces/`** - Indeholder grænseflader, der definerer kontrakter for indstillingslayout.
- **`Backend/Settings/Models/`** - Indeholder modeller, der repræsenterer indstillingsstrukturen.

## UnitTests
- **`Backend/API/`** - Indeholder enhedstests for API-projektet.
