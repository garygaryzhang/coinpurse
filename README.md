# 🪙 Coinpurse

A personal budgeting and expense tracker, built as a hands-on way to learn
**Svelte 5**, **SvelteKit 2**, **ASP.NET Core** on **.NET 10**, and **Dapper**.

![Phase 1 screenshot](docs/phase1-screenshot.png)

## Stack

| Layer    | Tech |
|----------|------|
| Frontend | SvelteKit 2, Svelte 5 (runes), TypeScript, Tailwind CSS 4, adapter-node |
| API      | ASP.NET Core Minimal APIs on .NET 10, Dapper, Npgsql |
| Database | PostgreSQL 17, schema managed with plain SQL migrations run by DbUp |
| Tests    | xUnit + `WebApplicationFactory` against a real Postgres database |

```
coinpurse/
├── api/
│   ├── src/Coinpurse.Api/          # Minimal API
│   │   ├── Data/Migrations/        # 0001_*.sql, 0002_*.sql … (embedded, run on startup)
│   │   └── Features/Accounts/      # Endpoints, Dapper repository, models
│   └── tests/Coinpurse.Api.Tests/  # Integration tests
├── web/                            # SvelteKit app
│   └── src/
│       ├── lib/server/api.ts       # Server-only client for the .NET API
│       └── routes/                 # +page.server.ts (load + form actions), +page.svelte
└── docker-compose.yml              # Postgres for local development
```

The browser only talks to SvelteKit. SvelteKit's server (`load` functions and form actions)
calls the .NET API, so the API URL never reaches the client.

## Getting started

Prerequisites: .NET 10 SDK, Node 22+, Docker.

```bash
# 1. Start Postgres
docker compose up -d

# 2. Run the API (applies migrations on startup) → http://localhost:5080
dotnet run --project api/src/Coinpurse.Api

# 3. Run the web app → http://localhost:5173
cd web
npm install
npm run dev
```

Useful URLs while developing:

- `http://localhost:5080/health`: API and database status
- `http://localhost:5080/openapi/v1.json`: generated OpenAPI document

### Running checks

```bash
dotnet test                 # API integration tests (needs Postgres running)
cd web && npm run lint && npm run check && npm run build
```

The tests create a throwaway database per run and drop it afterwards. To use a different
server, set `COINPURSE_TEST_DB` to a connection string for its `postgres` database.

## Adding a migration

Add a new file under `api/src/Coinpurse.Api/Data/Migrations/` with the next number, such as
`0002_create_categories.sql`. It's embedded automatically and applied the next time the API
starts. DbUp records applied scripts in the `schemaversions` table, so never edit a script
that has already run: add a new one instead.

## Roadmap

- [x] **Phase 1: Foundation.** Monorepo, Postgres, DbUp migrations, health check, accounts
      (list and create) from end to end
- [ ] **Phase 2: Core features.** Categories and transactions; edit and delete; a filtered,
      paged transaction list
- [ ] **Phase 3: Harder Dapper work.** Transfers (DB transactions), split transactions
      (multi-mapping), budget vs. actual dashboard (CTEs and window functions)
- [ ] **Phase 4: Auth.** Users, login, data limited to each user
- [ ] **Phase 5: Extras.** CSV import, recurring transactions, charts, deployment

## Things learned along the way

- **Dapper + `timestamptz`:** Npgsql reads `timestamptz` as a UTC `DateTime`, and Dapper
  won't convert it to `DateTimeOffset` when filling a record's constructor. The models use
  `DateTime` (Kind = Utc).
- **`use:enhance` resets forms:** after a successful action, SvelteKit calls `form.reset()`,
  which sets inputs back to their `defaultValue`. A Svelte `value={...}` binding doesn't set
  that, so fields with defaults need `defaultValue` too.
