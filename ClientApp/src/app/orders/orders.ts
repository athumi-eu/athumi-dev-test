import {defineComponent, onMounted, ref} from 'vue';
import {storeToRefs} from 'pinia';
import type {DataTablePageEvent} from 'primevue/datatable';
import {useOrderStore} from '@/app/stores/order-store.ts';
import type {PlaceOrderRequest} from '@/api/recruitment-api.ts';
import {formatCurrency, formatDateTime} from '@/app/shared/format.ts';
import RecOrderForm from './components/rec-order-form/rec-order-form.vue';

export default defineComponent({
    name: 'OrdersPage',
    components: {RecOrderForm},
    setup() {
        const orderStore = useOrderStore();
        const {orders, page, pageSize, totalCount, isLoading, isSaving, errorMessage} = storeToRefs(orderStore);

        // A new key recreates the form, so it is empty after a successful order.
        const formKey = ref(0);

        const onPage = async (event: DataTablePageEvent) => {
            await orderStore.loadOrders(event.page + 1);
        };

        const onPlaceOrder = async (request: PlaceOrderRequest) => {
            if (await orderStore.placeOrder(request)) {
                formKey.value++;
            }
        };

        onMounted(() => orderStore.loadOrders(1));

        return {
            orders,
            page,
            pageSize,
            totalCount,
            isLoading,
            isSaving,
            errorMessage,
            formKey,
            onPage,
            onPlaceOrder,
            formatCurrency,
            formatDateTime,
        };
    },
});
