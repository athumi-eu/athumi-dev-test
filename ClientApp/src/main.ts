import {createApp} from 'vue';
import {createPinia} from 'pinia';

import App from './app/app.vue';
import router from '@/router/router.ts';
import primevuePlugin from '@/plugins/primevue-plugin.ts';

const app = createApp(App);

app.use(createPinia());
app.use(router);
app.use(primevuePlugin);

app.mount('#app');
