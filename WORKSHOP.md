# Workshop: Agentisk utvikling

Dette er styringsdokumentet for begge dagene.
Ha det oppe på egen maskin, så jobber du i eget tempo.
Fasilitator roper opp til teori og recap.
Klokkeslett får du på stedet.

Oppgavene bruker user stories fra [docs/backlog.md](docs/backlog.md).
Domenet er beskrevet i [docs/TRONDER_LEIKAN.md](docs/TRONDER_LEIKAN.md).
Teknisk oppsett står i [README.md](README.md).

## Forberedelser

Gjør dette hjemme, minst tre dager før workshopen.
Vi bruker ikke workshoptid på oppstartsfeil.

**Påkrevd**

1. Lag ditt eget repo fra templaten: åpne `github.com/kongebra/leikan-template` og klikk «Use this template».
2. Klon repoet ditt.
   Laget du repoet før materialet ble oppdatert? Hent de nye versjonene:

   ```
   git remote add template https://github.com/kongebra/leikan-template.git
   git fetch template
   git checkout template/main -- WORKSHOP.md docs/backlog.md
   git commit -m "Oppdater workshopmateriell fra templaten"
   ```

3. Kjør `./bootstrap.sh` (macOS/Linux) eller `pwsh -ExecutionPolicy Bypass -File .\bootstrap.ps1` (Windows). Alt påkrevd skal være grønt.
   Windows-scriptet krever PowerShell 7 eller nyere. Windows PowerShell 5.1, som følger med Windows, holder ikke.
   Sier Windows at `pwsh` ikke finnes, installer det og åpne en ny terminal:

   ```
   winget install --id Microsoft.PowerShell --source winget
   ```

4. Kjør `dotnet run --project src/TronderLeikan.AppHost`. Første gang tar 2-5 minutter.
5. Åpne Aspire-dashboardet fra lenken i terminalen. Alle ressurser skal bli grønne.
6. Klikk på lenken til `frontend`. Du skal se to turneringer med scoreboard.
7. Legg til `/admin` på samme adresse, logg inn med `zitadel-admin@zitadel.localhost` og `Password1!`.
8. Du har lisens. De fleste har Claude Code via Enterprise og GitHub Copilot via Enterprise. Mangler du lisens, si fra i Slack-tråden før helgen.
9. Harnessen din er installert og innlogget. Fasilitator kjører Claude Code, men alle harnesser kan brukes, se «Andre harnesser» bakerst. Bruker du Claude Code, skal `claude --version` vise 2.1.281 eller nyere. Start og avslutt én sesjon etter oppgraderingen, før workshopen.

**Anbefalt**

- GitHub CLI, innlogget med `gh auth login`. Brukes til issues og PR-er.
- Aspire MCP, så agenten kan lese logger og ressursstatus selv. Sjekk med `claude mcp list`.
- Playwright MCP med `npx playwright install chromium`, så agenten kan bevise ting i nettleseren.

**Ta med**

- Din personlige instruksfil slik den er i dag, hvis du har en. For Claude Code er det `~/.claude/CLAUDE.md`.

Hvis noe stopper: sjekk «Feilsøking» i [README.md](README.md#feilsøking) først, og skriv så i Slack-tråden med feilmeldingen.

## Modulene

Hver modul har navn etter det vi jobber med.
Navnet er ikke nødvendigvis en fil du skal lage.

| Modul | Hva vi jobber med |
|---|---|
| `AGENTS.md` | Instruksene agenten får hver gang |
| `PLAN.md` | Å planlegge og utføre en oppgave med en agent |
| `SKILL.md` | Å gjøre gjentakelser om til noe gjenbrukbart |
| `hooks.json` | Det som aldri skal skje: hooks, deny-regler og sandkasse |
| `SUBAGENTS.md` | Å delegere, og review før PR |
| `SUMMARY.md` | Å bruke alt, og oppsummere |

Dag 1 er mest mulig hands-on.
Bruk agenten til alt, og start en fersk økt per oppgave.
Dag 2 starter med `/insights`, som leser øktene dine fra dag 1.

I `AGENTS.md` velger du én story, og den tar du med deg videre.
Ingen feiler workshopen fordi storyen ikke ble ferdig.
Det som ikke gikk, er også læring.

## Hva du sitter igjen med

1. Hva som hører hjemme i `AGENTS.md`.
2. Når en `SKILL.md` lønner seg.
3. Hvordan hooks og sandkasse stopper det som aldri skal skje.
4. Erfaring med review med subagent før PR.
5. Kunnskap til å foreslå et oppsett hos kunden din.

## Slik leser du en modul

- **Mål:** hva du kan etterpå.
- **Start:** det første alle gjør.
- **Utforsk:** retninger og spørsmål, ikke oppskrifter.
- **Ferdig tidlig:** for deg som har tid til overs.
- **Ferdig når:** hva som skal være sant når modulen er slutt.
- **Recap:** spørsmålene vi tar i smågrupper og plenum.

Oppgavene er bevisst åpne.
Den som limer inn en story og trykker enter lærer ingenting.
Tolk, utforsk koden og gi agenten kontekst, gjerne sammen med andre.

## Dag 1

### `AGENTS.md`

**Mål:** du forstår storyen din og domenet rundt den, og en fersk agent klarer seg i repoet uten at du må forklare det.

Tenk deg at det er første dag i et nytt oppdrag.
Du kjenner ikke kodebasen, kanskje ikke domenet, og kanskje ikke verktøyet heller.
`/init` skriver et utkast, og du er redaktøren.
Agenten lærer deg domenet, og fila vokser mens du lærer.

**Start**

1. Start en fersk sesjon og kjør `/init`. Gi fila navnet `AGENTS.md` (`mv CLAUDE.md AGENTS.md`), og commit den urørt. Da viser `git diff` senere hva du har endret.
2. Les hver linje og spør: trenger vi dette? Kutt det agenten finner selv, som mappestrukturen.
3. Velg en story fra [docs/backlog.md](docs/backlog.md). Den tar du med deg resten av workshopen. La agenten lære deg domenet og vise hvor storyen treffer koden. Ikke bygg ennå, det gjør vi i `PLAN.md`.
4. Legg inn det du måtte forklare agenten, og det den brukte lang tid på å finne. Start en fersk sesjon og spør om noe i storyen din. Klarer agenten seg?

**Utforsk**

- For hver linje: gjør agenten feil uten den? Hvis ikke, kutt den.
- Hold fila under omtrent 100 linjer. Det er vårt eget mål; Anthropic anbefaler under 200.
- Repoet har allerede en `AGENTS.md` i `src/frontend`, som lastes når agenten leser filer der. Det som står der, trenger ikke stå i rota.
- Mye som bare gjelder én del av repoet, kan ligge i en egen `AGENTS.md` i den mappa. Claude Code, opencode og Copilot CLI laster den når de leser filer der. Codex og pi laster den bare hvis du starter agenten i mappa.
- Pek til detaljer i stedet for å lime dem inn, for eksempel «Detaljer om migrasjoner: docs/migrations.md». En `@`-import lastes alltid, en vanlig sti leses bare ved behov.

Claude Code leser `AGENTS.md` direkte fra versjon 2.1.281, så lenge det ikke finnes noen `CLAUDE.md` eller `CLAUDE.local.md` i prosjektet.
Derfor gir du `/init`-fila nytt navn i stedet for å beholde den.
Eldre versjoner trenger en `CLAUDE.md` med én linje: `@AGENTS.md`.

Når konteksten er forgiftet, gjentar agenten feil du har rettet, følger noe du limte inn i stedet for kodebasen, eller glemmer krav fra tidlig i sesjonen.
Bruk `/clear` for en ny oppgave eller en forgiftet kontekst.
Bruk `/compact` når du fortsatt jobber med samme oppgave, men konteksten er full.

Noter prompter du skriver flere ganger. Du trenger dem i `SKILL.md` i ettermiddag.

Ferdig tidlig:

- Hjelp sidemann, særlig den som er ny i verktøyet.
- Kjør `/init` med Sonnet 5 i en fersk klone av templaten, så den ikke ser fila di. Sammenlign med det Opus 5.5 lagde.
- Flytt det som gjelder alle prosjektene dine til din personlige instruksfil. Har du en fra før, gjør den bedre.
- Sammenlign din `git diff` mot `/init`-commiten med naboens.
- Kjør `/context` og `/memory` før og etter. Stemmer det med det du trodde?
- Legg regler for én del av repoet i `.claude/rules/` med `paths:`.
- Se hva auto memory har skrevet om deg.
- Jobber du i store repoer hos kunde: les [Claude Code i store kodebaser](https://code.claude.com/docs/en/large-codebases).

**Ferdig når:** `AGENTS.md` er committet, under omtrent 100 linjer, og du kan forklare storyen din.

**Recap:**

1. Hva kuttet du fra `/init`, og hvorfor?
2. Hva lærte agenten deg om domenet som du la inn i fila?
3. Hva gjør du første dag i et nytt oppdrag hos kunden?

### `PLAN.md`

**Mål:** du lar agenten utforske og planlegge før den bygger, du gir den et mål den kan sjekke selv, og du vet hva det gir at agenten intervjuer deg først.

**Start**

1. Skriv en brief for storyen du valgte i `AGENTS.md`: hva som skal være sant etterpå, hva som ikke skal røres (hvis du vet det, ellers finner du det ut underveis), og en sjekk agenten kan kjøre selv for å vite at det virker. Et verifiserbart mål er den viktigste linja i briefen.
2. Start en fersk sesjon og be agenten intervjue deg om storyen før den planlegger. Gå så i plan mode: skriv `/plan` foran prompten, eller trykk `Shift+Tab` til statuslinja viser plan mode. Ikke godkjenn planen før du faktisk er enig i den.
3. Bygg første skive, test først.

Hvor mye du briefer, er opp til deg. Det kommer til å variere, og det er noe av det vi snakker om i recap.

**Utforsk**

- La agenten utforske koden før den planlegger. Hva fant den som du ikke visste?
- Hva måtte du forklare agenten som den burde visst om repoet? Legg det inn i `AGENTS.md`.
- Agenten skal bevise at det virker. Test først, rød før grønn, og agenten endrer ikke testen for å bestå. Bevis mot kjørende system, med Playwright eller kall mot API-et. Grønne tester er ikke nok.
- Vil du ha mer struktur på intervjuet, finnes det ferdige skills, for eksempel `grill-me` fra [mattpocock/skills](https://github.com/mattpocock/skills) og `brainstorming` fra [obra/superpowers](https://github.com/obra/superpowers).

Ferdig tidlig:

- Hjelp sidemann.
- Kjør samme brief rett i plan mode uten intervju, i en ny fersk sesjon. Legg planene side om side. Hva ble annerledes?
- Kjør samme brief uten plan mode i en ny sesjon. Hva ble annerledes?
- Ta neste steg i manual-modus og i auto-modus. Hvor mange ganger måtte du svare?
- Kjør `/context` etter utforskningen. Hvor mye kostet det å lese seg opp?

**Ferdig når:** første skive bygger, og du vet hva intervjuet tilførte briefen.

**Recap:**

1. Hva gjorde agenten som du ikke forutså?
2. Hva måtte du forklare som agenten burde visst?
3. Hva fant intervjuet som briefen din manglet?

### `SKILL.md`

**Mål:** du har gjort noe du gjentar til en skill, og agenten finner den selv når du trenger den.

**Start**

Gjør flyten fra `PLAN.md` til en skill: intervju, plan mode og bevis.
Eller plukk én prompt du har skrevet flere ganger i dag.
En skill er egentlig bare en prompt med et navn og en beskrivelse.

**Utforsk**

- Lag skillen i `.claude/skills/<navn>/SKILL.md`, eller personlig i `~/.claude/skills/`.
- Bruk den på neste steg i storyen din, i en fersk sesjon.
- Test begge veier: med `/navn`, og med naturlig språk uten å nevne skillen. Hentes den ikke, er beskrivelsen feil.
- Forbedre den etter første kjøring.
- Skal andre harnesser bruke den: legg den også i `.agents/skills`. Claude Code leser ikke noe under `.agents/`.

Inspirasjon: [mattpocock/skills](https://github.com/mattpocock/skills), [obra/superpowers](https://github.com/obra/superpowers), [anthropics/skills](https://github.com/anthropics/skills) og [hesreallyhim/awesome-claude-code](https://github.com/hesreallyhim/awesome-claude-code).
Sjekk lisensen før du kopierer: awesome-claude-code er CC BY-NC-ND, så les den for ideer.

Verdien bestemmer du selv.
En skill som bare er morsom, teller også.
Bruk skillen resten av workshopen, og forbedre den når den bommer.

Ferdig tidlig:

- Del skillen opp i flere filer som lastes ved behov.
- Legg ved et script skillen kan kjøre.

**Ferdig når:** skillen er testet med `/navn` og med naturlig språk, og forbedret minst én gang.

**Recap:**

1. Hvilken prompt slutter du å skrive nå?
2. Når hentet agenten skillen, og når ikke?
3. Hvilken skill tar du med til kunden mandag?

### Før du går

Hvor hører en feil agenten gjorde hjemme?

| Agenten gjorde feil | Løs det med |
|---|---|
| Den visste det ikke | regel i `AGENTS.md` |
| Det kan sjekkes | test |
| Det må aldri skje | hook |
| Det gjentar seg | skill |
| Det er mekanisk | script |

Ingen lekser. Hvil hodet.
I morgen starter vi med å se om `AGENTS.md`-en din holder, og med `/insights` på øktene fra i dag.

## Dag 2

### Holder `AGENTS.md`-en din?

Start `/insights` i en egen terminal først, så går den mens du tester.

Start en fersk sesjon.
Ta neste steg i storyen din, uten hjelp.
Klarer agenten seg med det du skrev i går?

### `/insights`

`/insights` leser de siste øktene dine på maskinen og lager en rapport om hvordan du jobber: hva som går galt, hva du kan prøve, og forslag til instruksfila.
Rapporten ligger i `~/.claude/usage-data/report.html`.
Den viser navnene på prosjektene dine, så ikke del den på skjerm.

Les rapporten og plukk ett funn.
Sorter det med «Hvor hører feilen hjemme?» fra i går:

- **Regel:** legg den inn i `AGENTS.md` eller den personlige fila nå. Spør om agenten gjør feil uten den, før du legger den inn.
- **Skill:** forbedre skillen fra i går, eller lag en ny.
- **Hook:** noter den. Du lager den i `hooks.json` rett etterpå.

Økter eldre enn 30 dager slettes som standard, så kjør den gjerne hver sprint og gjør ett funn om til en regel, skill eller hook.

**Ferdig når:** regelen er lagt inn, skillen er forbedret, eller hooken er notert.

### `hooks.json`

**Mål:** du har minst én regel agenten ikke kan bryte, og du vet hvem som faktisk sier nei.

**Start**

Lag en hook for noe som aldri skal skje.
Ta gjerne hook-funnet fra `/insights`, eller det AGENTS.md-testen viste.
En instruks i `AGENTS.md` er noe agenten bør gjøre. En hook er noe den ikke kan la være.

**Utforsk**

- Trigg hooken med vilje. En hook som aldri har fyrt, er bare en hypotese.
- Klassikere: blokker endringer i testfiler, eller la en Stop-hook kjøre testene før agenten sier at den er ferdig.
- Legg inn en deny-regel som nekter agenten å lese secrets. I Leikan ligger de ikke i `.env`, men i `src/TronderLeikan.AppHost/zitadel-bootstrap/` og i user secrets under hjemmemappen (`~/.microsoft/usersecrets/`, på Windows `%APPDATA%\Microsoft\UserSecrets`). Be agenten lese `admin.pat` først, legg inn regelen, og prøv igjen.
- En `Read`-deny stopper ikke `grep -r` i Bash. Det gjør bare en sandkasse, altså et miljø der agenten ikke når filene i det hele tatt. Harnessene har ulike løsninger, og kunder kan ha egne krav, for eksempel devcontainers. Hva ville kunden din krevd?
- Tekst fra web, issues og PR-er kan inneholde instrukser. Prompt injection er ikke løst, så tillatelsene dine er grensen.
- Vi ser på et forslag til felles standard for teamet i plenum. Hva ville du lagt i din egen `~/.claude/settings.json`?

Ferdig tidlig:

- Lag en hook til, av en annen type enn den første.
- Del hooken din med en som jobber annerledes enn deg. Passer den for dem?

**Ferdig når:** hooken og deny-regelen er trigget med vilje.

**Recap:**

1. Når prøvde agenten å komme seg forbi?
2. Hva i jobben din burde vært en hook og ikke en instruks?
3. Blir vi enige om den felles standarden?

### `SUBAGENTS.md`

**Mål:** du delegerer til subagenter, og du reviewer endringene dine med en subagent før du lager PR.

**Start**

Be hovedagenten starte en subagent som reviewer endringene dine i fersk kontekst, før du lager PR.
Skriv hand-offen selv: målet, hvilke filer den skal se på, hva som allerede er bestemt, og nøyaktig hva du vil ha tilbake.
Subagenten vet ingenting om samtalen din.
Claude Code kan også velge en fork, som arver hele samtalen og hovedmodellen. Skriv «ikke fork, bruk en fersk subagent» i hand-offen.

**Utforsk**

- La subagenten kjøre på en mindre og raskere modell. Legg regelen i din personlige instruksfil.
- Kjør `/context` før og etter at du delegerer. Hva ble igjen i hovedsesjonen?
- Lag en definert subagent i `.claude/agents/`. Start gjerne fra en samling, men les den før du bruker den: [VoltAgent/awesome-claude-code-subagents](https://github.com/VoltAgent/awesome-claude-code-subagents), [hesreallyhim/awesome-claude-code](https://github.com/hesreallyhim/awesome-claude-code), [github/awesome-copilot](https://github.com/github/awesome-copilot) eller [VoltAgent/awesome-codex-subagents](https://github.com/VoltAgent/awesome-codex-subagents).
- Claude Code har også `/code-review` og `/security-review`.
- Har du Copilot code review i GitHub: se hva den finner på PR-en etter at subagenten har reviewet.

Ferdig tidlig:

- Gjør reviewen til en definert subagent eller en skill, og bruk den før hver PR.

**Ferdig når:** funnene er fulgt opp, PR-en er oppe, og subagenten kjørte på en billigere modell.
PR-en kan godt være en draft.

**Recap:**

1. Hva fant reviewen som du ikke så selv?
2. Hvordan så hand-offen din ut, og hva manglet?
3. Hva ville du stolt på en agent-review med hos kunden?

### `SUMMARY.md`

**Mål:** du bruker alt fra de to dagene på egen hånd.

Velg selv:

- Fullfør storyen, eller ta en ny.
- Ta det med til ditt eget repo. Kundekode bare der kunden har sagt ja til agenten du bruker.
- Jobb parallelt i en worktree: følg opp et review-funn i en egen sesjon mens hovedsesjonen jobber videre, og merge tilbake. Bruk `git worktree add ../leikan-fix -b fix/review-funn` fra storybranchen. `claude --worktree` starter fra `main` med mindre du setter `"worktree": { "baseRef": "head" }` i `.claude/settings.local.json`. AppHost kjører bare fra hovedklonen, se [README.md](README.md#feilsøking), så kjør bare tester i worktreen.
- Finn feilen i tre PR-er fra fasilitator. Finn den selv først, så med en agent i fersk kontekst, og sammenlign. Lot agenten seg lure av teksten den leste?
- Lag skillen, hooken eller subagenten du mangler.

### Hva lærte vi?

- Hva fungerte?
- Hva fungerte ikke?
- Hva tar vi med oss?
- Lærte du ingenting nytt? Hvorfor ikke?

## Andre harnesser

Prinsippene er de samme.
Bruker du noe annet enn Claude Code, må du gjøre en liten innsats selv.

| Begrep | Claude Code | Codex CLI | GitHub Copilot | pi |
|---|---|---|---|---|
| Instrukser | `AGENTS.md` fra 2.1.281, ellers `CLAUDE.md` med `@AGENTS.md` | `AGENTS.md` | `.github/copilot-instructions.md`, `AGENTS.md` | `AGENTS.md` |
| Planlegging | Plan mode, `Shift+Tab` | `/plan` | Plan-agent og plan mode | Extension |
| Skills | `.claude/skills/` | `.agents/skills/` | `.github/skills/`, `.claude/skills/`, `.agents/skills/` | Skills |
| Hooks | `.claude/settings.json` | `hooks.json` eller `config.toml` | `.github/hooks/*.json`; CLI leser også hooks i `.claude/settings.json` | TypeScript-extensions |
| Subagenter | Naturlig språk eller `.claude/agents/` | `.codex/agents/` | `.github/agents/*.agent.md` | Extension eller flere prosesser |
| Worktrees | `git worktree add`, eller `claude --worktree` med `worktree.baseRef: "head"` | `codex --worktree` eller `/worktree` (detached HEAD, lag en branch før du merger), eller `git worktree` | `git worktree` | `git worktree` |

## Vokabular

| Begrep | Betydning |
|---|---|
| Harness | Verktøyet som gir modellen hender: filsystem, shell, git, nettleser. Claude Code, Codex, Copilot, pi. |
| Brief | Hva som skal være sant etterpå, hva som ikke skal røres, og hvordan vi vet at det virker. |
| Plan mode | Agenten utforsker og planlegger uten å endre filer før du godkjenner. |
| `AGENTS.md` | Instruksene agenten leser ved oppstart. Kort, sant, gjelder alltid. |
| Skill | En prompt med navn og beskrivelse som agenten henter når den trengs. |
| Hook | Kommando som kjøres automatisk før eller etter en handling. Kan nekte agenten. |
| Deny | Regel som nekter agenten et verktøy eller en fil, uansett hva den vil. |
| Subagent | Agent startet av en agent, med egen fersk kontekst. Bare svaret kommer tilbake. |
| Hand-off | Instruksen du gir en subagent. Den må stå på egne ben. |
| Worktree | Egen arbeidskopi av repoet på egen branch, så to sesjoner kan jobbe parallelt. |
| Forgiftet kontekst | Konteksten har tatt med seg noe som styrer agenten feil. |
| `/context` | Viser hva agenten faktisk bærer med seg i sesjonen. |
