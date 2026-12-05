import { useQuery } from '@tanstack/react-query'

import { apiBaseUrl } from './client.ts'

export type ApiHealth = 'Healthy' | 'Degraded' | 'Unhealthy'

/**
 * The health endpoint is infrastructure, not part of the OpenAPI document, so it is called
 * with plain fetch rather than the generated client.
 */
async function fetchApiHealth(signal: AbortSignal): Promise<ApiHealth> {
    const response = await fetch(`${apiBaseUrl}/health`, { signal })
    const body = (await response.text()).trim()
    if (body === 'Healthy' || body === 'Degraded' || body === 'Unhealthy') {
        return body
    }
    throw new Error(`Unexpected health response: ${String(response.status)} ${body}`)
}

export function useApiHealth() {
    return useQuery({
        queryKey: ['api-health'],
        queryFn: ({ signal }) => fetchApiHealth(signal),
        refetchInterval: 30_000,
        retry: false,
    })
}
