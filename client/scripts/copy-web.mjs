import { cpSync, existsSync, mkdirSync, rmSync } from 'node:fs'
import { resolve } from 'node:path'
import { fileURLToPath } from 'node:url'

const clientRoot = resolve(fileURLToPath(new URL('..', import.meta.url)))
const dist = resolve(clientRoot, 'dist')
const wwwroot = resolve(clientRoot, '..', 'src', 'WDMS.Api', 'wwwroot')

if (!existsSync(dist)) {
  throw new Error('client/dist not found. Run vite build first.')
}

rmSync(wwwroot, { recursive: true, force: true })
mkdirSync(wwwroot, { recursive: true })
cpSync(dist, wwwroot, { recursive: true })
console.log(`Copied ${dist} -> ${wwwroot}`)
