// Downloads the OpenAPI document from a running Cms.Api and saves it as the snapshot the
// typed client is generated from (openapi/cms-api.json).
//
// Usage: npm run api:fetch [-- <url>]
// Default URL: $CMS_OPENAPI_URL or http://localhost:5080/openapi/v1.json
// (start the API first: `dotnet run --project src/Cms.Api` from the repository root).
import { writeFile } from 'node:fs/promises'
import { fileURLToPath } from 'node:url'

const url =
    process.argv[2] ?? process.env.CMS_OPENAPI_URL ?? 'http://localhost:5080/openapi/v1.json'
const target = fileURLToPath(new URL('../openapi/cms-api.json', import.meta.url))

let response
try {
    response = await fetch(url)
} catch (error) {
    console.error(`Could not reach ${url}. Is the API running?`)
    console.error(error instanceof Error ? error.message : error)
    process.exit(1)
}

if (!response.ok) {
    console.error(`GET ${url} returned ${String(response.status)} ${response.statusText}`)
    process.exit(1)
}

const document = await response.json()
await writeFile(target, `${JSON.stringify(document, null, 2)}\n`)
console.log(`Saved ${url} to ${target}`)
console.log('Now run `npm run api:generate` to update the typed client.')
