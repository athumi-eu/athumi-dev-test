import {defineComponent, onMounted} from 'vue';
import {storeToRefs} from 'pinia';
import {useNotificationStore} from '@/app/stores/notification-store.ts';
import {formatDateTime} from '@/app/shared/format.ts';

export default defineComponent({
    name: 'NotificationsPage',
    setup() {
        const notificationStore = useNotificationStore();
        const {notifications, isLoading, errorMessage} = storeToRefs(notificationStore);

        onMounted(() => notificationStore.loadNotifications());

        return {
            notifications,
            isLoading,
            errorMessage,
            refresh: notificationStore.loadNotifications,
            formatDateTime,
        };
    },
});
