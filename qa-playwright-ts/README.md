# Spotora — Playwright + TypeScript automation

Production-style end-to-end and API test automation for **Spotora** (multi-city travel & local discovery). The suite uses **Playwright Test** with TypeScript, focused fixtures, page/component objects, and a thin API client layer.

## Purpose

- **UI tests**: exercise the Spotora SPA with realistic navigation, `data-testid` first, and role-based locators.
- **API tests**: validate the Spotora REST API via `APIRequestContext` (no browser), with typed envelopes and readable assertions in specs.
- **Shared layer**: config, constants, builders, small assertion helpers, and custom fixtures for authenticated API traffic.

## Prerequisites

- Node.js 20+ recommended  
- Spotora **frontend** running (default `http://localhost:5173`)  
- Spotora **API** running (default `http://localhost:5000`)  
- A valid user in the API database (seed includes `admin@localflow.dev` / `Admin123!` — adjust `TEST_*` if you register a visitor)

## Install

```bash
cd qa-playwright-ts
npm install
npx playwright install
```

Install only the browsers you need, for example:

```bash
npx playwright install chromium
```

## Configure environment

Copy `.env.example` to `.env` and set values:

| Variable | Purpose |
|----------|---------|
| `BASE_URL` | Spotora SPA origin |
| `API_BASE_URL` | Spotora API origin |
| `TEST_EMAIL` / `TEST_PASSWORD` | User used for UI auth setup + API login tests |
| `ADMIN_EMAIL` / `ADMIN_PASSWORD` | Reserved for future admin-only flows |
| `HEADLESS` | Set to `false` for headed runs |
| `CI` | `true` in pipelines (stricter `forbidOnly`, retries, workers) |

## Folder structure

```
qa-playwright-ts/
├── playwright.config.ts      # Projects, reporters, timeouts, storageState
├── package.json
├── tsconfig.json
├── .env.example
├── playwright/
│   └── .auth/                # storageState JSON (gitignored except .gitkeep)
├── src/
│   ├── config/               # env resolution
│   ├── constants/            # routes, test ids, API paths, city slugs
│   ├── types/                # request/response TypeScript shapes
│   ├── utils/                # small helpers (e.g. JSON parse)
│   ├── assertions/           # optional envelope helpers
│   ├── data/                 # payload builders
│   ├── api-clients/          # APIRequestContext wrappers per resource
│   ├── fixtures/             # extended test + factory functions for clients
│   ├── pages/                # page objects (actions, locators)
│   └── components/           # reusable UI fragments
├── tests/
│   ├── auth/                 # storageState setup (setup project)
│   ├── ui/                   # browser specs by feature
│   └── api/                  # HTTP specs by resource
├── test-results/             # artifacts (gitignored)
└── playwright-report/        # HTML report output (gitignored)
```

## How auth + `storageState` work

1. The **`setup`** project runs `tests/auth/auth.setup.ts` once before browser projects that depend on it.  
2. The setup test signs in through the real **Spotora UI** (`/login`) using `TEST_EMAIL` / `TEST_PASSWORD`.  
3. Playwright saves `storageState` to `playwright/.auth/user.json` (ignored by git).  
4. **`chromium`**, **`firefox-smoke`**, and **`webkit-smoke`** load that file so most UI tests start **already signed in**.  
5. Tests that need a **guest** session call `test.use({ storageState: { cookies: [], origins: [] } })` (see `login.spec.ts` and `favorites.spec.ts`).

To add more roles later (e.g. business owner), add another setup file and `storageState` path, then reference it from a dedicated Playwright project.

## Run tests

| Command | Description |
|---------|-------------|
| `npm test` | All projects (setup + chromium + firefox smoke + webkit smoke + api) |
| `npm run test:ui` | All UI specs under `tests/ui` (respects current project selection; use `--project=chromium` to scope) |
| `npm run test:api` | API-only project |
| `npm run test:smoke` | Setup + chromium + api, filtered by `@smoke` |
| `npm run test:headed` | Headed mode (`HEADLESS=false` also works) |
| `npm run test:debug` | PW debug mode |
| `npm run test:report` | Open the last HTML report |
| `npm run test:ui-mode` | Playwright UI mode |
| `npm run test:chromium` | Chromium project only |
| `npm run test:firefox` | Firefox smoke (`@smoke`, `tests/ui` only) |
| `npm run test:webkit` | WebKit smoke |

Examples:

```bash
npm run test:chromium
npm run test:api
npx playwright test tests/ui/auth/login.spec.ts --headed
```

## Reports & traces

- **List** terminal output for fast feedback  
- **HTML** report in `playwright-report/` — open with `npm run test:report`  
- **JSON** machine-readable summary at `test-results/results.json`  

Traces: `retain-on-failure` locally; `on-first-retry` in CI. Screenshots on failure; video retained locally on failure (off in CI).

## Debugging failures

1. Re-run a single test: `npx playwright test path/to/spec.ts:line`  
2. Use `npm run test:debug` or `--debug` for step-through.  
3. Open trace: `npx playwright show-trace test-results/.../trace.zip`  
4. Inspect network + console in **UI mode**: `npm run test:ui-mode`  

## Tags (annotations)

Use stable text tags in titles for `grep` filtering:

`@smoke` · `@regression` · `@ui` · `@api` · `@auth` · `@favorites` · `@buylocal`

## Design decisions (interview notes)

- **Fixtures over base classes**: extended `test` wires only **used** page/component objects plus `authorizedApiContext`; no deep inheritance.  
- **No data fixtures for constants**: seed city slugs live in `src/constants/cities.ts` (`CitySlugs`); tests import them instead of hiding static data behind a fixture.  
- **Assertions in specs**: page objects expose actions/locators; expectations stay in tests (plus tiny envelope helpers).  
- **API vs UI separation**: API specs use `APIRequestContext`; `authorizedApiContext` performs an explicit login + new context when a test opts in.  
- **Single client factory**: `createApiClients(request)` returns all resource clients for that context (anonymous or Bearer).  
- **No selector sprawl**: shared `TestIds`, `Routes`, and `ApiPaths`.  
- **Practical API layer**: clients return `APIResponse`; specs parse JSON and assert status + body for clarity.  
- **YAGNI**: no MediatR-style indirection, no giant `BasePage`, no unused fixture surface.

## Spotora assumptions

- City slugs **`loutraki`** and **`kavala`** exist in seeded data.  
- UI uses neumorphic layout; some flows may still evolve — tests avoid over-asserting unfinished behavior.  
- Product name in this repo is **Spotora** only (no LocalFlow naming in this package).

## Troubleshooting

| Symptom | Likely cause |
|---------|----------------|
| Setup fails immediately | Wrong `TEST_*` credentials or API down |
| UI tests timeout | `BASE_URL` wrong or SPA not running |
| API 401 on authed tests | Token login failed — check API logs and credentials |
| Empty `playwright/.auth` | Run `npx playwright test --project=setup` once |

## License

Internal Spotora QA automation — align with your repository license policy.
