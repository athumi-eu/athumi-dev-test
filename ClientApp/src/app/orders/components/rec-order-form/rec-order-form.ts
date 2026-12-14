import {defineComponent, ref} from 'vue';
import type {PlaceOrderRequest} from '@/api/recruitment-api.ts';

interface FormLine {
    productName: string;
    quantity: number | null;
    unitPrice: number | null;
}

const newLine = (): FormLine => ({productName: '', quantity: 1, unitPrice: null});

/**
 * Form for a new order. Dumb component: it does not know the store,
 * it only reports what the user entered through 'submit'.
 */
export default defineComponent({
    name: 'RecOrderForm',
    props: {
        isSaving: {type: Boolean, default: false},
    },
    emits: {
        submit: (request: PlaceOrderRequest) => request !== undefined,
    },
    setup(_, {emit}) {
        const customerName = ref('');
        const lines = ref<FormLine[]>([newLine()]);

        const addLine = () => lines.value.push(newLine());

        const removeLine = (index: number) => lines.value.splice(index, 1);

        const submit = () => {
            emit('submit', {
                customerName: customerName.value,
                lines: lines.value.map((line) => ({
                    productName: line.productName,
                    quantity: line.quantity ?? 0,
                    unitPrice: line.unitPrice ?? 0,
                })),
            });
        };

        return {customerName, lines, addLine, removeLine, submit};
    },
});
