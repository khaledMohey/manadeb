/// <reference types="vite/client" />

interface WdmsDesktop {
  isDesktop: boolean
  apiUrl: string
}

interface Window {
  wdms?: WdmsDesktop
}
