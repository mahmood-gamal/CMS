import { createBrowserRouter } from 'react-router'

import { HomePage } from '../routes/HomePage.tsx'
import { NotFoundPage } from '../routes/NotFoundPage.tsx'
import { RootLayout } from '../routes/RootLayout.tsx'
import { RouteErrorPage } from '../routes/RouteErrorPage.tsx'

export const router = createBrowserRouter([
    {
        path: '/',
        element: <RootLayout />,
        errorElement: <RouteErrorPage />,
        children: [
            { index: true, element: <HomePage /> },
            { path: '*', element: <NotFoundPage /> },
        ],
    },
])
