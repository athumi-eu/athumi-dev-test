import type {App, Plugin} from 'vue';
import 'primeicons/primeicons.css';
import PrimeVue from 'primevue/config';
import Aura from '@primeuix/themes/aura';

import '../styles/tailwind-styles.css';

export default {
    install(app: App): void {
        app.use(PrimeVue, {
            theme: {
                preset: Aura,
                options: {
                    darkModeSelector: false,
                },
            },
        });
    },
} as Plugin;
