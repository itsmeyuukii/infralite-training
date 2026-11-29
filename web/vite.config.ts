import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react-swc'
import tailwindcss from '@tailwindcss/vite'

// The API runs on http://localhost:5080 (see api/InfraLite.Api/Properties/launchSettings.json).
// Vite forwards every /api request there, so the browser only ever talks to
// http://localhost:5173 and there is no CORS to configure.
const apiUrl = process.env.INFRALITE_API_URL ?? 'http://localhost:5080'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    port: 5173,
    proxy: {
      '/api': { target: apiUrl, changeOrigin: true },
    },
  },
})
