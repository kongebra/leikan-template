# Plan: Tenk deg om før du sletter

**Mål:** en person som er registrert i et spill kan ikke slettes, og før sletting ser du hva personen er med i.

**Spec:** `SPEC.md` (eksemplet ligger i `examples/SPEC.eksempel.md`).
Planen er for agenten som implementerer, og kastes når jobben er gjort.

**Endepunktene planen bygger:**

- `GET /api/v1/persons/{id}/deletion-impact` gir `200` med `gameCount` og `tournaments` (`tournamentId`, `name`, `points`), og `404` hvis personen ikke finnes.
- `DELETE /api/v1/persons/{id}` gir `204` når personen ikke er i noe spill, `409` med `title: "Person.HasHistory"` når personen er i minst ett spill, og `404` som i dag.

## Felles regler

Implementeren får bare planen, så reglene som gjelder alle steg står her.

- Branch `story-9`. Commit etter hvert steg.
- Rask sjekk: `dotnet test --filter <Testklasse>`. Før PR: `dotnet test` (API-testene krever Docker eller Podman).
- Handlere returnerer `Result`, ikke exceptions.
- Ikke endre en test for å få den grønn, og ikke endre en migrasjon som er committet.

## Steg 1: Blokker sletting med historikk

**Filer:** `src/TronderLeikan.Application/Persons/Commands/DeletePerson/`, `src/TronderLeikan.Application/Common/Errors/PersonErrors.cs`, `tests/TronderLeikan.Application.Tests/Persons/PersonCommandHandlerTests.cs`

- [ ] Skriv en test i `PersonCommandHandlerTests` for at `DeletePerson` gir `PersonErrors.HasHistory` når personen er deltaker i et spill.
  Lag tilsvarende tester for arrangør, tilskuer og plassering.
- [ ] Kjør `dotnet test --filter PersonCommandHandlerTests`.
  Forventet: de nye testene feiler.
- [ ] Legg til `PersonErrors.HasHistory` som `Error.Conflict`, og sjekk alle seks listene på `Game` i `DeletePersonCommandHandler`.
  Listene er private felt (`_participants` og de andre), lagret som `uuid[]`.
  Spør mot dem med `EF.Property<List<Guid>>(g, "_participants")`, for `g.Participants.Contains(id)` kan ikke EF oversette.
- [ ] Kjør samme kommando.
  Forventet: grønn.
  Testene kjører mot InMemory, så Postgres-oversettelsen bevises først av API-testene i steg 3.
- [ ] **Stoppunkt:** vis diffen og testresultatet, og vent på godkjenning før steg 2.

## Steg 2: Vis hva personen er med i

**Filer:** `src/TronderLeikan.Application/Persons/Queries/GetPersonDeletionImpact/`, `tests/TronderLeikan.Application.Tests/Persons/PersonQueryHandlerTests.cs`

- [ ] Skriv en test i `PersonQueryHandlerTests` for `GetPersonDeletionImpact` med to turneringer.
  Sjekk antall spill og poeng per turnering.
- [ ] Kjør `dotnet test --filter PersonQueryHandlerTests`.
  Forventet: testen feiler.
- [ ] Lag query, handler og response.
  Regn poeng med `PointCalculator` i `src/TronderLeikan.Domain/Tournaments/`, så poengreglene bare finnes ett sted.
  Handleren kaller ikke `GetScoreboardQuery`, for ingen handler bruker `ISender`.
- [ ] Kjør samme kommando.
  Forventet: grønn.

## Steg 3: Endepunktet

**Filer:** `src/TronderLeikan.API/Controllers/PersonsController.cs`, `tests/TronderLeikan.Api.Tests/Persons/PersonsApiTests.cs`

- [ ] Skriv API-tester i `PersonsApiTests` for `409` ved sletting og for `deletion-impact`.
- [ ] Legg til `deletion-impact` i `PersonsController`.
- [ ] Kjør `dotnet test`.
  Forventet: grønn.
- [ ] Start AppHost, og kall API-et med `curl`.
  Forventet: `409` for en person fra demodataene, og `204` for en ny person.

## Steg 4: Bekreftelse i frontend

**Filer:** `src/frontend/src/app/(admin)/admin/persons/`

- [ ] Legg til en server action som henter `deletion-impact`.
- [ ] Bytt den direkte slettingen med en bekreftelsesdialog som viser antall spill og poeng per turnering.
  Bruk `<dialog>` med `showModal()`, så fokus og `Escape` virker uten eget bibliotek.
- [ ] Vis meldingen fra API-et når slettingen gir `409`, og la listen stå uendret.
- [ ] Kjør `npm run lint` og `npm run build` i `src/frontend`.
  Forventet: grønn.
- [ ] Bevis i nettleseren med Playwright: avbryt med `Escape`, slett en ny person, og bli nektet for en person med spill.

## Kanter ingen test dekker ennå

Hver linje får en test i steget som eier koden.

- Personen legges til i et spill mellom sjekken og slettingen (steg 1).
- Personen har simracing-resultater i et spill som ikke er ferdig, og står derfor ikke i noen av plasseringslistene på `Game` ennå (steg 1 og 2).
- Et spill som ikke er ferdig, gir ingen poeng (steg 2).
