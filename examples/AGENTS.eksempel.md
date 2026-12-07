# AGENTS.md

Trønder Leikan er et poengsystem for uformelle konkurranser mellom kollegaer.
Domenet og poengreglene står i `docs/TRONDER_LEIKAN.md`.
Les den før du endrer poeng, scoreboard eller historikk.

## Kommandoer

- Kjør hele stacken: `dotnet run --project src/TronderLeikan.AppHost`
- Kjør alle .NET-tester: `dotnet test`
  `TronderLeikan.Api.Tests` og `TronderLeikan.Infrastructure.Tests` bruker Testcontainers og krever at Docker eller Podman kjører.
- Frontend, fra `src/frontend`: `npm run lint` og `npm run build`

## Arkitektur

- Clean Architecture: `Domain` <- `Application` <- `Infrastructure` og `API`.
  `Domain` refererer ingen andre prosjekter.
- Én mappe per use case i `Application`, for eksempel `Persons/Commands/DeletePerson/`.
  Kommando og handler ligger sammen, og en validator der input må sjekkes, som i `Persons/Commands/CreatePerson/`.
- Handlere returnerer `Result`.
  Feil er definert i `Application/Common/Errors/`, ikke som exceptions.
- Kontrollere i `API/Controllers` sender kommandoer og spørringer via `ISender`, og har ingen logikk.
- Et spill lagrer deltakere, arrangører, tilskuere og plasseringer som lister med person-ID-er, ikke som relasjoner.
  Sletter du en person, ligger ID-en igjen i spillene.

## Regler

- Skriv testen først, og se den feile før du endrer koden.
- Ikke endre en test for å få den grønn.
- Nye databaseendringer trenger en EF Core-migrasjon i `src/TronderLeikan.Infrastructure/Migrations`.
  Ikke endre en migrasjon som allerede er committet.
- Ikke kjør AppHost fra en worktree, se «Feilsøking» i `README.md`.
- Bevis at endringen virker mot kjørende system, med Playwright eller et kall mot API-et.
