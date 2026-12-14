import {afterEach, beforeEach, describe, expect, it, vi} from 'vitest';
import {createPinia, setActivePinia} from 'pinia';
import {useOrderStore} from '../order-store';

const mockOrderGetAll = vi.fn();
const mockOrderPlace = vi.fn();

vi.mock('@/plugins/api-client-plugin.ts', () => ({
    useRecruitmentApi: () => ({
        order_GetAll: mockOrderGetAll,
        order_Place: mockOrderPlace,
    }),
}));

describe('Order store', () => {
    let store: ReturnType<typeof useOrderStore>;

    beforeEach(() => {
        setActivePinia(createPinia());
        store = useOrderStore();
        vi.spyOn(console, 'error').mockImplementation(() => {});
    });

    afterEach(() => {
        vi.resetAllMocks();
    });

    describe('loadOrders', () => {
        it('stores the page that the api returns', async () => {
            mockOrderGetAll.mockResolvedValue({
                items: [{id: '1', customerName: 'Emma Maes', total: 10, lineCount: 1, placedAtUtc: '2026-11-23T09:00:00Z'}],
                page: 2,
                pageSize: 10,
                totalCount: 25,
            });

            await store.loadOrders(2);

            expect(mockOrderGetAll).toHaveBeenCalledWith(2, 10);
            expect(store.orders).toHaveLength(1);
            expect(store.page).toBe(2);
            expect(store.totalCount).toBe(25);
            expect(store.isLoading).toBe(false);
        });

        it('shows an error message when the api fails', async () => {
            mockOrderGetAll.mockRejectedValue(new Error('network'));

            await store.loadOrders();

            expect(store.errorMessage).toBe('The orders could not be loaded.');
            expect(store.isLoading).toBe(false);
        });
    });

    describe('placeOrder', () => {
        it('reloads the first page after a successful order', async () => {
            mockOrderPlace.mockResolvedValue({});
            mockOrderGetAll.mockResolvedValue({items: [], page: 1, pageSize: 10, totalCount: 0});

            const placed = await store.placeOrder({customerName: 'Emma Maes', lines: []});

            expect(placed).toBe(true);
            expect(mockOrderGetAll).toHaveBeenCalledWith(1, 10);
        });

        it('returns false and keeps the error when placing fails', async () => {
            mockOrderPlace.mockRejectedValue(new Error('bad request'));

            const placed = await store.placeOrder({customerName: '', lines: []});

            expect(placed).toBe(false);
            expect(store.errorMessage).toBe('The order could not be placed.');
            expect(mockOrderGetAll).not.toHaveBeenCalled();
        });
    });
});
