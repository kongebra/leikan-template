# Plan: Tenk deg om før du sletter

Spec: `SPEC.md` (eksemplet ligger i `examples/SPEC.eksempel.md`).
Planen er for agenten som implementerer, og kastes når jobben er gjort.

## Kontrakt mellom slicene

Begge slicene bygger mot denne kontrakten.
Ingen av dem endrer den uten å stoppe og spørre.

`GET /api/v1/persons/{id}/deletion-impact`

- `200` med:

  ```json
  {
    "gameCount": 4,
    "tournaments": [
      { "tournamentId": "…", "name": "Fredagspils 2026", "points": 11 }
    ]
  }
  ```

- `404` hvis personen ikke finnes.

`DELETE /api/v1/persons/{id}`

- `204` når personen ikke er registrert i noe spill.
- `409` med `title: "Person.HasHistory"` når personen er registrert i minst ett spill.
- `404` som i dag.

## Slice A: API

**Eier:** `src/TronderLeikan.Application/Persons/`, `src/TronderLeikan.Application/Common/Errors/PersonErrors.cs`, `src/TronderLeikan.API/Controllers/PersonsController.cs`, `tests/TronderLeikan.Application.Tests/Persons/`, `tests/TronderLeikan.Api.Tests/Persons/`.

**Rører ikke:** `src/frontend/`, `Domain`, migrasjoner.
Endringen trenger ingen databaseendring.

1. Skriv en test i `PersonCommandHandlerTests` for at `DeletePerson` gir `PersonErrors.HasHistory` når personen står i et spill som deltaker.
   Lag tilsvarende tester for arrangør, tilskuer og plassering.
   Se testene feile.
2. Legg til `PersonErrors.HasHistory` som `Error.Conflict`, og sjekk alle seks listene på `Game` i `DeletePersonCommandHandler`.
   Testene i steg 1 skal bli grønne.
3. Skriv en test i `PersonQueryHandlerTests` for den nye spørringen `GetPersonDeletionImpact`.
   Bruk to turneringer, og sjekk antall spill og poeng per turnering.
   Se testen feile.
4. Lag `Persons/Queries/GetPersonDeletionImpact/` med query, handler og response.
   Hent spillene og poengreglene til hver turnering personen er med i, og regn poeng med `PointCalculator`, så poengreglene bare finnes ett sted.
   Handleren kaller ikke `GetScoreboardQuery`, for ingen handler bruker `ISender`.
5. Legg til endepunktet i `PersonsController`.
6. Skriv API-tester i `PersonsApiTests` for `409` og for `deletion-impact`.

**Sjekk:** `dotnet test` er grønn.
`curl` mot kjørende API gir `409` for en person fra demodataene, og `204` for en ny person.

## Slice B: frontend

**Eier:** `src/frontend/src/app/(admin)/admin/persons/`.

**Rører ikke:** alt under `src/TronderLeikan.*` og `tests/`.

1. Legg til en server action som henter `deletion-impact`.
2. Bytt den direkte slettingen med en bekreftelsesdialog.
   Dialogen viser antall spill og poeng per turnering.
   Bruk `<dialog>` med `showModal()`, så fokus og `Escape` virker uten eget bibliotek.
3. Vis meldingen fra API-et når slettingen gir `409`, og la listen stå uendret.

**Sjekk:** `npm run lint` og `npm run build` i `src/frontend` er grønne.
Bevis i nettleseren med Playwright: avbryt med `Escape`, slett en ny person, og bli nektet for en person med spill.

## Rekkefølge

Slice A og B har ingen felles filer og kan kjøre samtidig.
Slice B kan ikke bevises mot kjørende system før slice A er ferdig.
