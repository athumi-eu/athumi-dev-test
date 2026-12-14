import {fileURLToPath, URL} from 'node:url'
import {defineConfig} from 'vite'
import vue from '@vitejs/plugin-vue'
import tailwindcss from '@tailwindcss/vite'
import Components from 'unplugin-vue-components/vite'
import {PrimeVueResolver} from 'unplugin-vue-components/resolvers'

export default defineConfig({
    plugins: [
        vue(),
        tailwindcss(),
        Components({
            // Templates live in separate .html files (<template src="...">);
            // Vite compiles them as `*.html?vue&type=template`.
            include: [/\.vue$/, /\.vue\?vue/, /\.html\?vue/],
            dirs: ['src'],
            resolvers: [PrimeVueResolver()],
        }),
    ],
    server: {
        port: 8080,
        // The frontend talks to the Api via /api; Vite forwards it.
        proxy: {
            '/api': {
                target: 'http://localhost:5101',
                rewrite: (path) => path.replace(/^\/api/, ''),
            },
        },
    },
    resolve: {
        alias: {
            '@': fileURLToPath(new URL('./src', import.meta.url)),
        },
    },
})
