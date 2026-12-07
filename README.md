# Trønder Leikan

> **Workshop-deltaker?** Start med [WORKSHOP.md](WORKSHOP.md).
>
> **Bare Node.js?** [leikan-template-node](https://github.com/kongebra/leikan-template-node) har samme domene og workshop i ren Node.js, uten .NET, Aspire og Docker.

Intern plattform for turneringsstyring og poengberegning.
Domenet er beskrevet i [docs/TRONDER_LEIKAN.md](docs/TRONDER_LEIKAN.md).

---

## Innhold

- [Teknologistack](#teknologistack)
- [Kom i gang](#kom-i-gang)
- [Lisenser](#lisenser)

---

## Teknologistack

| Lag | Teknologi |
|---|---|
| Backend | .NET 10 (C#) |
| Frontend | Next.js 16, React 19, Tailwind CSS 4, TypeScript |
| Database | PostgreSQL |
| Identity | Zitadel v4 |
| Orkestrering | .NET Aspire |
| Pakkehåndtering (frontend) | npm (Node.js 26+) |

---

## Kom i gang

### Forutsetninger

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) eller [Podman](https://podman.io/docs/installation) (PostgreSQL og Zitadel kjører i containere). Se [Podman](#podman) og [Lisenser](#lisenser) under
- [Aspire CLI 17 eller nyere](https://aspire.dev/get-started/install-cli/). Installer med `curl -sSL https://aspire.dev/install.sh | bash` (macOS og Linux) eller `irm https://aspire.dev/install.ps1 | iex` (Windows)
- [Node.js 26 eller nyere](https://nodejs.org/en/download) med npm (frontend)
- [Git](https://git-scm.com/downloads)
- [PowerShell 7 eller nyere](https://learn.microsoft.com/powershell/scripting/install/installing-powershell-on-windows) på Windows. Windows PowerShell 5.1, som følger med Windows, holder ikke. Installer med `winget install --id Microsoft.PowerShell --source winget`
- [GitHub CLI](https://cli.github.com/) er anbefalt til issues og PR-er, men GitHub MCP eller nettleseren fungerer også

Aspire trenger ingen workload.
Fra Aspire 17 henter AppHost dashboardet og orkestreringen fra Aspire CLI, så CLI-en er påkrevd.

Sjekk at alt er på plass:

```bash
./bootstrap.sh                                    # macOS / Linux
pwsh -ExecutionPolicy Bypass -File .\bootstrap.ps1  # Windows (PowerShell 7)
```

Scriptet installerer ingenting utover `dotnet ef` fra `.config/dotnet-tools.json`, men sier tydelig hva som mangler og hvor du finner det.
Windows-scriptet krever [PowerShell 7 eller nyere](https://learn.microsoft.com/powershell/scripting/install/installing-powershell-on-windows).
`-ExecutionPolicy Bypass` trengs fordi Windows som standard nekter å kjøre script lastet ned fra nettet.

På Windows: klon til en kort sti, for eksempel `C:\src\`, og bruk gjerne Windows Terminal.
Bruker du WSL, klon inne i WSL-filsystemet og ikke under `/mnt/c`.

### Podman

Aspire prøver Docker først og Podman etterpå, så Podman virker uten oppsett når Docker ikke er installert.
Har du begge, eller vil du være sikker, sett runtime i shell-profilen din:

```bash
export ASPIRE_CONTAINER_RUNTIME=podman
```

Et alias som `alias docker=podman` hjelper ikke.
Aspire, scriptene og Testcontainers ser bare programmer som ligger i `PATH`.

Podman-maskinen må kjøre før du starter AppHost:

```bash
podman machine start
```

Gi maskinen minst 4 GB minne, ellers blir Zitadel treg ved første oppstart:

```bash
podman machine stop
podman machine set --memory 8192
podman machine start
```

Integrasjonstestene bruker Testcontainers, som finner Podman via `DOCKER_HOST` eller `/var/run/docker.sock`.
På macOS lager Podman den socketen når hjelpetjenesten `podman-mac-helper` er installert.
Sier `bootstrap.sh` at Testcontainers ikke finner Podman, pek på socketen selv:

```bash
export DOCKER_HOST="unix://$(podman machine inspect --format '{{.ConnectionInfo.PodmanSocket.Path}}')"
```

På Windows tilsvarer det `npipe://` og `podman machine inspect --format '{{.ConnectionInfo.PodmanPipe.Path}}'`.
Det er ikke verifisert på Windows.

### Kjør hele stacken

```bash
dotnet run --project src/TronderLeikan.AppHost   # med .NET SDK
aspire run                                       # med Aspire CLI
```

Aspire starter opp og orkestrerer:

1. **PostgreSQL** - database for TrønderLeikan og Zitadel
2. **Zitadel** - identitetsleverandør (api, login-UI og Traefik-proxy på port 8080)
3. **DbMigrator** - kjører EF Core-migrasjoner og legger inn demodata hvis databasen er tom
4. **API** - venter til migrasjoner er fullført
5. **Frontend** - Next.js via npm. Aspire velger en ledig port, adressen står på `frontend` i dashboardet

Første oppstart tar 2-5 minutter fordi containere lastes ned og Zitadel initialiseres.
Aspire Dashboard åpnes automatisk og viser logger, helse og traces for alle tjenester.

### Innlogging

Admin-panelet på `<frontend-adresse>/admin` krever innlogging via Zitadel.
Zitadel oppretter en admin-bruker ved første oppstart:

| | |
|---|---|
| Bruker | `zitadel-admin@zitadel.localhost` |
| Passord | `Password1!` |

Zitadel-konsollen finnes på <http://localhost:8080/ui/console> med samme bruker.

### Hemmeligheter

Postgres-passord, Zitadel-masterkey og better-auth-secret genereres første gang og lagres i user secrets for AppHost.
OIDC-klienten frontend bruker opprettes automatisk i Zitadel ved første oppstart og lagres i `src/TronderLeikan.AppHost/zitadel-bootstrap/` (gitignored).
Du trenger ikke gjøre noe manuelt.

Vil du overstyre en verdi:

```bash
dotnet user-secrets --project src/TronderLeikan.AppHost \
  set "Parameters:postgres-password" "<passord>"
```

### Porter

Frontend og API får ledige porter av Aspire, så de kolliderer ikke med noe annet som kjører på maskinen.
Zitadel må ha en fast port fordi login-URL-ene lagres i databasen ved første oppstart. Standard er 8080.
Er 8080 opptatt, sett en annen port før første oppstart:

```bash
dotnet user-secrets --project src/TronderLeikan.AppHost set "Zitadel:Port" 8081
```

Bytter du port etter at Zitadel er initialisert, kjør reset-scriptet under først.

### Nullstill lokalt miljø

Vil du starte helt på nytt: stopp AppHost og kjør reset-scriptet.
Det fjerner postgres-containeren, Aspire-nettverket, datavolumet `leikan-postgres-data` og `zitadel-bootstrap/`, og rører ikke andre prosjekter.

```bash
./reset-local.sh      # macOS / Linux
pwsh -ExecutionPolicy Bypass -File .\reset-local.ps1  # Windows (PowerShell 7)
```

### Feilsøking

| Symptom | Årsak | Løsning |
|---|---|---|
| `zitadel-api` stopper med `lookup postgres.dev.internal ... no such host` | Postgres-containeren henger igjen fra en tidligere kjøring og er ikke på Aspire-nettverket | Stopp AppHost, kjør `reset-local`, start igjen |
| `postgres` stopper med melding om `pg_upgrade` eller «database files are incompatible» | Volumet har data fra en eldre Postgres-versjon enn Aspire nå bruker | Samme som over |
| AppHost feiler med `Zitadel er klar, men admin-PAT finnes ikke` | Du kjører AppHost fra en worktree. Zitadel-porten er fast, Postgres-volumet er delt og `zitadel-bootstrap/` ligger bare i hovedklonen | Kjør AppHost fra hovedklonen. Ikke slett volumet, det ødelegger for alt annet som kjører |
| Samme melding, og du kjører fra hovedklonen | Zitadel-databasen er initialisert fra før, men `zitadel-bootstrap/` er slettet | Stopp AppHost, kjør `reset-local`, start igjen |
| Innlogging gir 400 fra Zitadel med `redirect_uri` | Frontend kjører på en annen adresse enn da OIDC-appen ble laget | Start AppHost på nytt, provisioneren oppdaterer redirect-URI |
| AppHost feiler med at port 8080 er i bruk | En annen app bruker porten Zitadel trenger | Sett `Zitadel:Port` som beskrevet under «Porter», kjør `reset-local`, start igjen |
| Innlogging havner på feil port eller gir 404 fra Zitadel | `Zitadel:Port` er endret etter at databasen ble initialisert | Kjør `reset-local` og start igjen |
| Forsiden viser «Ingen turneringer ennå» | Frontend får ikke svar fra API-et | Sjekk at `api` er grønn i dashboardet, se konsolloggen til `frontend` |
| `migrator` eller `api` stopper med `Could not load file or assembly` | Repoet ligger under `/tmp` på macOS, som er en symlink | Klon til en vanlig mappe |
| Frontend starter ikke, `frontend-npm-install` feiler | Node.js/npm mangler eller nettverket blokkerer registry | Kjør `npm install` manuelt i `src/frontend` og se feilen |
| Sesjonen forsvinner etter noen minutter | better-auth kjører uten database og lagrer sesjonen i cookie | Forventet. Cookien fornyes ved aktivitet og varer 7 dager |

### Kjør kun frontend (manuelt)

```bash
cd src/frontend
npm install
npm run dev
```

### Bytte pakkebehandler i frontend

Templaten bruker npm fordi det følger med Node.js og fungerer likt for alle.
Vil du heller bruke pnpm, yarn eller Bun, gjør tre ting:

1. Slett `src/frontend/package-lock.json` og kjør `pnpm install`, `yarn install` eller `bun install` for å få riktig lockfil.
2. I `src/TronderLeikan.AppHost/AppHost.cs`, legg til `.WithPnpm()`, `.WithYarn()` eller `.WithBun()` etter `AddJavaScriptApp(...)`.
3. I `.github/workflows/ci.yml`, bytt `setup-node` og `npm`-stegene i `frontend`-jobben til tilsvarende for verktøyet ditt.

### Kjør kun API (uten Aspire)

Sett environment-variabel `ConnectionStrings__tronderleikan` til en PostgreSQL-connection string og:

```bash
dotnet run --project src/TronderLeikan.API
```

---

## Lisenser

Alle .NET- og npm-avhengighetene har permissive lisenser som MIT, Apache-2.0, BSD og ISC.
Noen få npm-pakker som følger med Next.js og Tailwind, har MPL-2.0 eller LGPL-3.0.
De brukes uendret, og det krever ingenting så lenge du kjører appen lokalt.

To ting er verdt å vite:

- **Docker Desktop** krever betalt abonnement når selskapet har flere enn 250 ansatte eller mer enn 10 millioner dollar i årlig omsetning.
  Se [Docker sin FAQ](https://www.docker.com/pricing/faq).
  [Podman](#podman) er gratis og virker like godt her.
- **Zitadel** er AGPL-3.0.
  Vi kjører det offisielle imaget uendret og lokalt, og bruker det bare via OIDC.
  Det gir ingen plikter for koden din.
  Endrer du Zitadel selv og tilbyr det til andre over nett, gjelder AGPL.

