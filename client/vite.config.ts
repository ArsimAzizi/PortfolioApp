import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

const server = 'http://localhost:5080'

export default defineConfig(({ command }) => ({
  plugins: [react()],
  base: command === 'build' ? '/app/' : '/',
  build: {
    outDir: '../src/Portfolio.Web/wwwroot/app',
    emptyOutDir: true,
    manifest: 'manifest.json',
    rolldownOptions: { input: 'src/main.tsx' },
  },
  server: {
    port: 5173,
    strictPort: true,
    proxy: { '/api': server, '/media': server, '/cv': server, '/favicon.svg': server },
  },
}))
