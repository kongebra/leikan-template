# Agenda: Hamar, en dag

Dette er agendaen for endagsworkshopen om spec-drevet agentisk utvikling.
Ha den oppe på egen maskin, så jobber du i eget tempo.
Fasilitator roper opp til teori og recap.
Klokkeslett får du på stedet.

Forberedelsene står i [WORKSHOP.md](../WORKSHOP.md#forberedelser).
Gjør dem hjemme, minst tre dager før workshopen.

## Hjelp

Står du fast, spør fasilitator.
Har ikke oppsettet ditt virket, sitt sammen med sidemann.
Sjekk «Feilsøking» i [README.md](../README.md#feilsøking) først.
Står du fast på en oppgave, se de ferdige eksemplene i [examples/](../examples/).

Agenten får ikke lese secrets i repoet.
Blir den nektet å lese en fil, er det med vilje, se [`hooks.json`](hooks.md).

Fasilitator tar ikke lange samtaler under oppgavene.
Det du lurer på, noterer vi og tar etterpå.

## Lengde: 4 eller 6 timer

Dagen går i 4 eller 6 timer.
Teorien er den samme i begge versjonene.
Det er den praktiske tiden som er forskjellig.

**4 timer: to praksisrunder**

Du gjør de samme oppgavekortene som i 6-timersversjonen, rett etter hverandre.

- **Runde A:** `AGENTS.md`, `SPEC.md` og spec review.
- **Runde B:** plan, implementering, code review og PR.

Teorien for runde A kommer først, så en samlet praksisrunde med en recap.
Teorien for runde B kommer etter pausen, så en samlet praksisrunde med en recap.

**6 timer: praksis etter hver modul**

Hver modul har teori, en kort praksisrunde og en recap.
Oppgavekortene er de samme.
Du får bedre tid til å utforske og til å bli ferdig.

## Den røde tråden

Hele dagen følger én flyt, og hver modul er ett steg i den.

`Ingest -> Spec -> Spec review -> Plan -> Implement -> Code review -> PR`

Du velger én story fra [docs/backlog.md](../docs/backlog.md) i første modul.
Er det første gang med en kodeagent, velg en story merket *(liten)*.
Den tar du med deg gjennom alle stegene.
Ingen feiler workshopen fordi storyen ikke ble ferdig.
Det som ikke gikk, er også læring.

## Oppgavekortene

Hvert kort peker til en modul.
Modulen har teorien, oppgaven og spørsmålene til recap.
Les «Start» og «Ferdig når» først.
Bruk «Utforsk» og «Ferdig tidlig» når du har tid.

| # | Modul | Kortet | Ferdig når |
|---|---|---|---|
| 1 | [`AGENTS.md`](agents.md) | Kjør `/init`, kutt, gi fila navnet `AGENTS.md`, og velg en story. Er det første gang med en kodeagent, velg en story merket *(liten)*. | `AGENTS.md` er committet og under 100 linjer, og du kan forklare storyen din. |
| 2 | [`SPEC.md`](spec.md) | La agenten intervjue deg om storyen, og skriv `SPEC.md`. | Hvert akseptkriterium kan svares ja eller nei, og specen har ingen implementasjonssteg. |
| 3 | [Spec review](spec-review.md) | Kjør tre goldfish-reviewere på `SPEC.md`: zoom-out, comprehension og design critic. Avgjør funnene, og stopp etter maks tre runder. | Alle Blocker og Major er rettet eller avvist med begrunnelse, og du har godkjent specen. |
| 4 | [`PLAN.md`](plan.md) | Skriv `PLAN.md` fra specen, la en implementation readiness-goldfish lese den, og gi den til en subagent som implementerer. | En goldfish har lest `PLAN.md`, første slice bygger, og sjekken fra planen er kjørt. |
| 5 | [Code review og PR](subagents.md) | Kjør review-subagenter på diffen, rett funnene, kopier skillen `pr-beskrivelse` fra `examples/`, og lag en draft-PR med den. | Funnene er fulgt opp, og draft-PR-en er laget med skillen og har kriteriene med bevis. |

### Spec og plan er to steg

Spec og plan er to dokumenter, i to steg.
Specen sier hva og hvorfor.
Planen sier hvordan.
Du skriver specen i kort 2 og planen i kort 4.
Tabellen i [`SPEC.md`](spec.md#spec-og-plan-er-to-ting) viser forskjellen.

### PR-skillen

[`SKILL.md`](skill.md) er ikke en egen modul i Hamar.
I kort 5 kopierer du i stedet en ferdig skill, [examples/skill-pr-beskrivelse.eksempel.md](../examples/skill-pr-beskrivelse.eksempel.md), og lar den skrive PR-beskrivelsen.
Da ser du en skill i bruk, og det tar bare et par minutter.
Har du tid, tilpass den, og les «Utforsk» i [`SKILL.md`](skill.md) for hva som gjør en skill god.

## Dagen

1. **Velkommen og flyten fra ende til ende.**
   Fasilitator viser hele flyten, og hva som endrer seg i arbeidet ditt.
2. **`AGENTS.md`.**
   Teori og kort 1.
3. **`SPEC.md`.**
   Teori om spec og plan, og kort 2.
4. **Spec review.**
   Teori om elephant og goldfish, og kort 3.
5. **`PLAN.md` og implementering.**
   Teori om parallelle slices, og kort 4.
6. **Code review og PR.**
   Teori om review-profiler, PR-format og skills, og kort 5.
7. **Landskapet og tips.**
   Se under.
8. **En setning fra hver.**

I 4-timersversjonen samler du kort 1 til 3 i runde A, og kort 4 og 5 i runde B.
I 6-timersversjonen går du gjennom hver modul for seg.

## Landskapet

Mønsteret er viktigere enn rammeverket.
Det finnes flere ferdige oppsett som dekker deler av flyten:

- [Elephant Goldfish Model](https://egm.dev/) (`egm-*`-skills): spec review med goldfish, og mer.
- [obra/superpowers](https://github.com/obra/superpowers): skills for hele flyten, blant annet `brainstorming`.
- [mattpocock/skills](https://github.com/mattpocock/skills): små skills, blant annet `grill-me`.
- Ditt eget oppsett: `AGENTS.md`, noen skills og subagenter du har skrevet selv.

Les en skill før du bruker den.
Sjekk lisensen før du kopierer.

## Tips til etterpå

Dette er ikke moduler.
De er korte tips, og du tar dem på egen hånd.

- **`/insights`:** leser øktene dine og lager en rapport om hvordan du jobber.
  Se [`/insights`](insights.md).
- **Hooks:** en regel agenten ikke kan bryte.
  Se [`hooks.json`](hooks.md).
  Vil du vite mer, spør fasilitator etterpå.
- **`/context`:** viser hva agenten faktisk bærer med seg i sesjonen.
- **`/clear` og `/compact`:** bruk `/clear` for en ny oppgave.
  Bruk `/compact` når du jobber videre med samme oppgave og konteksten er full.
  Se [`AGENTS.md`](agents.md).
- **Plan mode:** agenten planlegger uten å endre filer før du godkjenner.
  Se [`PLAN.md`](plan.md).
- **`security-audit`:** en skill for sikkerhetsgjennomgang fra [Cloudflare](https://github.com/cloudflare/security-audit-skill).
  Den passer som en ekstra review-profil før PR.
  Les skillen og lisensen før du installerer den.

## Hva du sitter igjen med

1. Du skriver en spec som en fersk leser kan sjekke koden mot, før agenten bygger noe.
2. Du bruker subagenter med fersk kontekst til å reviewe både specen og koden.
3. Du kjenner hele flyten, og du vet hvilke valg du har: EGM, superpowers, mattpocock/skills eller et eget oppsett.

## En setning fra hver

Til slutt sier hver av oss én setning: hva gjør du annerledes etter workshopen?
