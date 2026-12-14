import {defineStore} from 'pinia';
import {ref} from 'vue';
import {useRecruitmentApi} from '@/plugins/api-client-plugin.ts';
import {toErrorMessage, type OrderSummaryDto, type PlaceOrderRequest} from '@/api/recruitment-api.ts';

export const useOrderStore = defineStore('order-store', () => {
    const api = useRecruitmentApi();

    const orders = ref<OrderSummaryDto[]>([]);
    const page = ref(1);
    const pageSize = ref(10);
    const totalCount = ref(0);
    const isLoading = ref(false);
    const isSaving = ref(false);
    const errorMessage = ref<string | null>(null);

    const loadOrders = async (newPage: number = page.value): Promise<void> => {
        isLoading.value = true;
        errorMessage.value = null;
        try {
            const result = await api.order_GetAll(newPage, pageSize.value);
            orders.value = result.items;
            page.value = result.page;
            totalCount.value = result.totalCount;
        } catch (e) {
            console.error('Loading orders failed', e);
            errorMessage.value = toErrorMessage(e, 'The orders could not be loaded.');
        } finally {
            isLoading.value = false;
        }
    };

    /**
     * Places an order and then shows page 1, where the new order should appear.
     * Returns true when it succeeded.
     */
    const placeOrder = async (request: PlaceOrderRequest): Promise<boolean> => {
        isSaving.value = true;
        errorMessage.value = null;
        try {
            await api.order_Place(request);
            await loadOrders(1);
            return true;
        } catch (e) {
            console.error('Placing order failed', e);
            errorMessage.value = toErrorMessage(e, 'The order could not be placed.');
            return false;
        } finally {
            isSaving.value = false;
        }
    };

    return {orders, page, pageSize, totalCount, isLoading, isSaving, errorMessage, loadOrders, placeOrder};
});
