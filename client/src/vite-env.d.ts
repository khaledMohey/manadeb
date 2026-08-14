/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_API_URL?: string
  readonly VITE_BASE?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}

interface WdmsDesktop {
  isDesktop: boolean
  apiUrl: string
}

interface Window {
  wdms?: WdmsDesktop
}
