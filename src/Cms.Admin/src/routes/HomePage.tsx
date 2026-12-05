import { useApiHealth } from '../api/health.ts'

export function HomePage() {
    const health = useApiHealth()

    let status: string
    if (health.isPending) {
        status = 'Checking…'
    } else if (health.isError) {
        status = 'Unreachable'
    } else {
        status = health.data
    }

    return (
        <section>
            <h1>Welcome</h1>
            <p>Content management for the CMS platform.</p>
            <dl className="status">
                <dt>API status</dt>
                <dd data-status={health.isError ? 'Unreachable' : health.data}>{status}</dd>
            </dl>
        </section>
    )
}
