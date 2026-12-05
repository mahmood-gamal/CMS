import react from '@vitejs/plugin-react'
import { defineConfig, loadEnv } from 'vite'

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
    const env = loadEnv(mode, process.cwd(), '')
    const apiTarget = env.VITE_DEV_API_TARGET || 'http://localhost:5080'

    return {
        plugins: [react()],
        server: {
            port: 5173,
            // In development the admin app calls the API on its own origin and Vite forwards the
            // requests, so the API needs no CORS setup for local work.
            proxy: {
                '/api': apiTarget,
                '/health': apiTarget,
                '/openapi': apiTarget,
            },
        },
    }
})
