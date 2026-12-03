import { fileURLToPath } from 'node:url'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vitest/config'

const API_URL = process.env.API_URL ?? 'http://localhost:5130'

const GLOBAL_LESS_IMPORTS = ['tokens.less', 'mixins.less']
  .map((file) => fileURLToPath(new URL(`./src/styles/${file}`, import.meta.url)))
  .map((path) => `@import (reference) "${path}";`)
  .join('\n')

export default defineConfig({
  plugins: [react()],
  css: {
    preprocessorOptions: {
      less: { additionalData: GLOBAL_LESS_IMPORTS },
    },
  },
  server: {
    proxy: Object.fromEntries(['/api', '/_framework', '/_content'].map((path) => [path, API_URL])),
  },
  test: {
    environment: 'jsdom',
    setupFiles: ['./src/test/setup.ts'],
  },
})
