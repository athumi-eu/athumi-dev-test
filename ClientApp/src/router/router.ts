import {createRouter, createWebHistory} from 'vue-router';

export default createRouter({
    history: createWebHistory(),
    routes: [
        {
            path: '/',
            name: 'orders',
            component: () => import('@/app/orders/orders.vue'),
        },
        {
            path: '/notifications',
            name: 'notifications',
            component: () => import('@/app/notifications/notifications.vue'),
        },
    ],
});
