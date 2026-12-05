import { isRouteErrorResponse, useRouteError } from 'react-router'

export function RouteErrorPage() {
    const error = useRouteError()

    let message = 'An unexpected error occurred.'
    if (isRouteErrorResponse(error)) {
        message = `${String(error.status)} ${error.statusText}`
    } else if (error instanceof Error) {
        message = error.message
    }

    return (
        <section className="layout__main" role="alert">
            <h1>Something went wrong</h1>
            <p>{message}</p>
        </section>
    )
}
