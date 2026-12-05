/// <reference types="vite/client" />

interface ImportMetaEnv {
    /** Base URL of the CMS API. Empty or unset means same origin (dev proxy). */
    readonly VITE_API_BASE_URL?: string
}

interface ImportMeta {
    readonly env: ImportMetaEnv
}
