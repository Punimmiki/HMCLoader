import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Dev server proxies /api to the .NET backend so the client can use relative URLs.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      "/api": {
        target: "https://localhost:7080",
        changeOrigin: true,
        secure: false
      }
    }
  }
});
