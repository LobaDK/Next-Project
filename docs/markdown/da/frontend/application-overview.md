# Applikationsoversigt

**Sprog:** [English](../../frontend/application-overview.md) | Dansk

## Introduktion

NextQuestionnaire er et spørgeskemasystem til uddannelsesinstitutioner. Elever og lærere besvarer spørgeskemaer, mens administratorer administrerer data og skabeloner uden selv at besvare spørgeskemaer.

## Centrale begreber

### Spørgeskemaskabeloner

En skabelon indeholder spørgsmål og svarmuligheder. Spørgsmål kan tillade brugerdefinerede svar, så brugerne kan skrive deres egne svar. En skabelon skal færdiggøres, før den kan bruges. Når den er færdiggjort, kan den ikke redigeres. Hvis den skal ændres, skal den kopieres; kopien indeholder alle spørgsmål og svarmuligheder.

### Aktive spørgeskemaer og grupper

Et aktivt spørgeskema er en instans af en skabelon, der tildeles både en elev og en lærer. Flere aktive spørgeskemaer kan samles i en gruppe og oprettes på én gang. De tæller dog stadig som separate spørgeskemaer ved besvarelse og resultatvisning.

## Brugerroller og rettigheder

- **Elev**: Kan kun besvare tildelte spørgeskemaer og kan ikke se sine egne indsendte svar.
- **Lærer**: Kan besvare tildelte spørgeskemaer og se resultaterne.
- **Administrator**: Kan oprette, redigere og slette skabeloner samt tildele aktive spørgeskemaer og grupper. Administratorer besvarer ikke spørgeskemaer.

## Arbejdsgang

1. **Opret skabelon**: Administratoren opretter spørgsmål og svarmuligheder og færdiggør skabelonen.
2. **Tildel spørgeskema**: Administratoren tildeler en skabelon til en elev og en lærer. Flere spørgeskemaer kan grupperes.
3. **Indsaml svar**: Elever og lærere besvarer deres tildelte spørgeskemaer.
4. **Gennemgå resultater**: Lærere kan se og analysere svar fra de spørgeskemaer, de deltager i.

## Centrale funktioner

- **Skabelonadministration**: Opret, rediger og færdiggør skabeloner.
- **Brugerdefinerede svar**: Tillad svar ud over de foruddefinerede muligheder.
- **Gruppetildeling**: Udgiv flere spørgeskemaer samlet.
- **Rollebaseret adgang**: Forskellige funktioner for elever, lærere og administratorer.
- **Svaranalyse**: Lærere kan gennemgå resultater.

## Navigation

- **Alle brugere**: Hjem
- **Elever**: Aktive spørgeskemaer
- **Lærere**: Oversigt (lærerdashboard), Aktive spørgeskemaer, Datasammenligning
- **Administratorer**: Skabeloner, Aktive spørgeskemaer
