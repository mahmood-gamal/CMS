import createFetchClient from 'openapi-fetch'
import createQueryHooks from 'openapi-react-query'

import type { paths } from './schema.gen.ts'

/**
 * Base URL of the CMS API. Empty means "same origin": in development Vite proxies API calls
 * to the backend (see vite.config.ts).
 */
export const apiBaseUrl: string = import.meta.env.VITE_API_BASE_URL ?? ''

/**
 * Typed fetch client generated from the API's OpenAPI document (src/api/schema.gen.ts).
 * Paths, parameters, request bodies and responses are all checked at compile time.
 *
 * @example
 * const { data, error } = await api.GET('/api/content-types/{id}', { params: { path: { id } } })
 */
export const api = createFetchClient<paths>({ baseUrl: apiBaseUrl })

/**
 * TanStack Query hooks over the same typed client.
 *
 * @example
 * const { data, isPending } = $api.useQuery('get', '/api/content-types')
 */
export const $api = createQueryHooks(api)
