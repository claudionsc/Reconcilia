import { defineConfig } from 'vitest/config';

export default defineConfig({
  test: {
    environment: 'jsdom',
    include: ['src/**/*.spec.ts'],
    globals: true,
    setupFiles: ['test/test-setup.ts'],
    // Suppress Vite config warning
    configLoader: 'normal',
  },
});