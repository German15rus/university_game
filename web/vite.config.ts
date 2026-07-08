import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// base: './' — чтобы собранный билд работал из любой подпапки сайта
export default defineConfig({
  plugins: [react()],
  base: './',
});
