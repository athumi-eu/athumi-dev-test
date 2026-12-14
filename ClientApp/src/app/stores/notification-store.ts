import {defineStore} from 'pinia';
import {ref} from 'vue';
import {useRecruitmentApi} from '@/plugins/api-client-plugin.ts';
import {toErrorMessage, type NotificationDto} from '@/api/recruitment-api.ts';

export const useNotificationStore = defineStore('notification-store', () => {
    const api = useRecruitmentApi();

    const notifications = ref<NotificationDto[]>([]);
    const isLoading = ref(false);
    const errorMessage = ref<string | null>(null);

    const loadNotifications = async (): Promise<void> => {
        isLoading.value = true;
        errorMessage.value = null;
        try {
            notifications.value = await api.notification_GetAll();
        } catch (e) {
            console.error('Loading notifications failed', e);
            errorMessage.value = toErrorMessage(e, 'The notifications could not be loaded.');
        } finally {
            isLoading.value = false;
        }
    };

    return {notifications, isLoading, errorMessage, loadNotifications};
});
