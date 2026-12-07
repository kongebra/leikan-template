<!-- BEGIN:nextjs-agent-rules -->

## This is NOT the Next.js you know

This version has breaking changes — APIs, conventions, and file structure may all differ from your training data. Read the relevant guide in `node_modules/next/dist/docs/` (resolved from this file's directory; in monorepos the `next` package may not be visible from the repo root) before writing any code. Heed deprecation notices.

This block is written and re-added by `next dev` — verify at `node_modules/next/dist/server/lib/generate-agent-files.js`. Removing it from a diff only re-creates the uncommitted change; committing it with your work keeps the tree clean.

<!-- END:nextjs-agent-rules -->

# Frontend i Trønder Leikan

Next.js-appen viser turneringer og scoreboard, og har et admin-panel under `/admin`.
Domenet står i `docs/TRONDER_LEIKAN.md` i rota.

- Aspire starter appen og setter `API_BASE_URL`, `ZITADEL_ISSUER`, `BETTER_AUTH_SECRET` og `BETTER_AUTH_URL`.
  Kjør hele stacken med `dotnet run --project src/TronderLeikan.AppHost` fra rota.
- All logikk ligger i API-et. Frontend henter og viser data, og sender skjemaer videre.
- `src/app/(public)` er åpne sider. `src/app/(admin)` krever innlogging, og `src/proxy.ts` sender ukjente brukere til `/login`.
- Innlogging går via better-auth og Zitadel (OIDC), se `src/lib/auth.ts`.
  Sesjonen ligger i en cookie. Det finnes ingen database for auth.
- Les API-et fra server-komponenter med `API_BASE` fra `src/lib/api.ts`.
  Skriv til API-et fra server actions (`actions.ts`) med `apiFetch`, som kaster en feil med meldingen fra API-et.
- Endepunktene står i `src/TronderLeikan.API/Controllers/`.
- Tekst i UI er på norsk.

Sjekk før du er ferdig: `npm run lint` og `npm run build` i `src/frontend`.
Det finnes ingen frontend-tester.
