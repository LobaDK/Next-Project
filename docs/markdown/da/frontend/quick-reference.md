# Hurtig reference

**Sprog:** [English](../../frontend/quick-reference.md) | Dansk

Denne vejledning giver hurtig adgang til almindelige opgaver og vigtig information for alle brugere af NextQuestionnaire.

## Hurtige handlinger efter rolle

### Elever

| Opgave | Placering | Trin |
|---|---|---|
| Se tildelte spørgeskemaer | Aktive spørgeskemaer | Log ind → Aktive spørgeskemaer |
| Besvare et spørgeskema | Aktive spørgeskemaer | Vælg spørgeskema → Besvar spørgsmål → Indsend |

Bemærk: Elever kan ikke se deres indsendte svar.

### Lærere

| Opgave | Placering | Trin |
|---|---|---|
| Åbn lærerdashboard | Oversigt | Log ind → Oversigt |
| Se tildelte spørgeskemaer | Aktive spørgeskemaer | Log ind → Aktive spørgeskemaer |
| Besvare spørgeskemaer | Aktive spørgeskemaer | Vælg spørgeskema → Besvar spørgsmål → Indsend |
| Se spørgeskemasvar | Oversigt eller Datasammenligning | Oversigt → Vælg spørgeskema eller Datasammenligning |
| Analysere svar | Datasammenligning | Vælg spørgeskema → Se analyse |

### Administratorer

| Opgave | Placering | Trin |
|---|---|---|
| Opret skabelon | Skabeloner | Ny skabelon → Tilføj spørgsmål → Gem/færdiggør |
| Kopiér skabelon til redigering | Skabeloner | Vælg skabelon → Kopiér → Rediger → Færdiggør |
| Opret aktivt spørgeskema | Aktive spørgeskemaer | Vælg skabelon → Tildel elev og lærer |
| Opret spørgeskemagrupper | Aktive spørgeskemaer | Gruppér flere spørgeskemaer |

## Vigtige URL'er

### Hovedafsnit

- **Hjem**: `/`
- **Skabeloner**: `/templates` (kun administratorer)
- **Aktive spørgeskemaer**: `/active-questionnaire` (administratorer) eller `/show-active-questionnaires` (elever og lærere)

### Lærerruter

- **Oversigt (lærerdashboard)**: `/teacher-dashboard`
- **Datasammenligning**: `/data-compare`

## Spørgsmålstyper

| Type | Beskrivelse | Anvendelse |
|---|---|---|
| **Multiple choice** | Kun foruddefinerede svar | Brugeren vælger blandt svarmuligheder |
| **Kun brugerdefineret svar** | Kun svar skrevet af brugeren | Brugeren skriver sit eget svar |
| **Blandet** | Foruddefinerede svar og egne svar | Brugeren vælger en mulighed eller skriver et svar |

## Almindelige fejl og løsninger

### Godkendelsesfejl

| Fejl | Årsag | Løsning |
|---|---|---|
| "Invalid credentials" | Forkert brugernavn eller adgangskode | Kontrollér loginoplysningerne, og kontakt om nødvendigt en administrator |
| "Access denied" | Utilstrækkelige rettigheder | Bed administratoren kontrollere din rolle |
| "Session expired" | JWT-tokenet er udløbet | Log ud, og log ind igen |
| "Unauthorized" | Ingen gyldig godkendelse | Kontrollér, at du er logget ind |

### Applikationsfejl

| Fejl | Årsag | Løsning |
|---|---|---|
| "Template not found" | Skabelonen er slettet eller ugyldig | Opdater siden, eller kontakt administratoren |
| "Template not finalized" | En kladde forsøges brugt | Administratoren skal færdiggøre skabelonen |
| "Questionnaire expired" | Fristen er overskredet | Kontakt administratoren |
| "Response already submitted" | Svaret er allerede indsendt | Svaret kan ikke indsendes igen |
| "Missing assignment" | Elev eller lærer mangler tildeling | Bed administratoren kontrollere tildelingen |
