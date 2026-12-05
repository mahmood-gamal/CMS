# CMS Admin

The admin UI for the CMS platform: a single-page app built with **Vite + React + TypeScript**,
**React Router** for routing and **TanStack Query** for server state. It talks to `Cms.Api`
through a **typed client generated from the API's OpenAPI document**.

## Getting started

Requirements: Node.js 22.22 or later.

```bash
# terminal 1, from the repository root: the API on http://localhost:5080
dotnet run --project src/Cms.Api

# terminal 2
cd src/Cms.Admin
npm install
npm run dev          # http://localhost:5173
```

In development the app calls the API on its own origin and the Vite dev server forwards
`/api`, `/health` and `/openapi` to the API (`VITE_DEV_API_TARGET`, default
`http://localhost:5080`), so no CORS setup is needed. To point a build at another API, set
`VITE_API_BASE_URL` (see `.env.example`; put local overrides in `.env.local`).

## Scripts

| Script                 | What it does                                                  |
| ---------------------- | ------------------------------------------------------------- |
| `npm run dev`          | Dev server with hot reload                                    |
| `npm run build`        | Type-check (`tsc -b`) and production build into `dist/`       |
| `npm run preview`      | Serve the production build locally                            |
| `npm run typecheck`    | Type-check only                                               |
| `npm run lint`         | ESLint (type-aware rules); any warning fails                  |
| `npm run format`       | Format with Prettier                                          |
| `npm run format:check` | Check formatting without writing                              |
| `npm run api:fetch`    | Download the OpenAPI document from a running API (see below)  |
| `npm run api:generate` | Regenerate the typed client types from the OpenAPI snapshot   |
| `npm run api:check`    | Fail if the generated types are out of date with the snapshot |
| `npm run ci`           | Everything CI runs: format check, lint, API check, build      |

CI runs the same checks on every pull request that touches this folder
(`.github/workflows/admin.yml`).

## Typed API client

The API publishes its OpenAPI document at `/openapi/v1.json` (Development environment only).
The admin app keeps a snapshot of it in `openapi/cms-api.json` and generates TypeScript
types from it with [openapi-typescript](https://openapi-ts.dev) into `src/api/schema.gen.ts`.
Both files are committed, so the app builds without a running API.

When the API changes:

```bash
dotnet run --project src/Cms.Api     # from the repository root
npm run api:fetch                    # refresh openapi/cms-api.json
npm run api:generate                 # refresh src/api/schema.gen.ts
```

Commit both files with the API change. `npm run api:check` (run in CI) fails if the generated
file doesn't match the snapshot.

Use the client from `src/api/client.ts`:

```ts
import { $api, api } from '../api/client.ts'

// In components: TanStack Query hooks, typed end to end
const { data, isPending } = $api.useQuery('get', '/api/content-types/{id}', {
    params: { path: { id } },
})

// Elsewhere: the plain typed fetch client
const { data, error } = await api.GET('/api/content-types')
```

Paths, path/query parameters, request bodies and responses are all checked by the compiler;
a typo in a path or a missing parameter is a type error.

## Layout

```
openapi/cms-api.json      OpenAPI snapshot the client is generated from
scripts/fetch-openapi.mjs Downloads the snapshot from a running API
src/
  main.tsx                Entry point: QueryClientProvider + RouterProvider
  app/router.tsx          Route table
  app/queryClient.ts      TanStack Query defaults
  api/client.ts           Typed fetch client and TanStack Query hooks
  api/schema.gen.ts       Generated — do not edit
  api/health.ts           API health query (not part of the OpenAPI document)
  routes/                 Route components (layout, pages, error page)
```
