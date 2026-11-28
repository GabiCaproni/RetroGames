import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    // Se a porta estiver ocupada, falha em vez de escolher outra em silêncio.
    strictPort: true,
    proxy: {
      // Tudo que começa com /api vai para a API .NET.
      // Para o navegador, front-end e API têm a mesma origem,
      // então não precisa de CORS.
      '/api': {
        target: 'http://localhost:5080',
      },
    },
  },
})