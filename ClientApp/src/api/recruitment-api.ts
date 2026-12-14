import axios from 'axios';

// Types and calls for the Recruitment Api.
// This file is hand-written and mirrors the C# DTOs in Be.Vlaanderen.Athumi.Recruitment.DTO:
// update it when the contract changes.

export interface PagedResult<T> {
    items: T[];
    page: number;
    pageSize: number;
    totalCount: number;
}

export interface OrderSummaryDto {
    id: string;
    customerName: string;
    total: number;
    lineCount: number;
    placedAtUtc: string;
}

export interface OrderLineDto {
    productName: string;
    quantity: number;
    unitPrice: number;
    lineTotal: number;
}

export interface OrderDto {
    id: string;
    customerName: string;
    total: number;
    placedAtUtc: string;
    lines: OrderLineDto[];
}

export interface PlaceOrderLineRequest {
    productName: string;
    quantity: number;
    unitPrice: number;
}

export interface PlaceOrderRequest {
    customerName: string;
    lines: PlaceOrderLineRequest[];
}

export interface NotificationDto {
    id: string;
    orderId: string;
    message: string;
    createdAtUtc: string;
}

const httpClient = axios.create({baseURL: '/api'});

export const recruitmentApi = {
    order_GetAll: async (page: number, pageSize: number): Promise<PagedResult<OrderSummaryDto>> =>
        (await httpClient.get<PagedResult<OrderSummaryDto>>('/order', {params: {page, pageSize}})).data,

    order_Get: async (orderId: string): Promise<OrderDto> =>
        (await httpClient.get<OrderDto>(`/order/${orderId}`)).data,

    order_Place: async (request: PlaceOrderRequest): Promise<OrderDto> =>
        (await httpClient.post<OrderDto>('/order', request)).data,

    notification_GetAll: async (): Promise<NotificationDto[]> =>
        (await httpClient.get<NotificationDto[]>('/notification')).data,
};

export type RecruitmentApi = typeof recruitmentApi;

/**
 * Gets a readable error message from an API error (ProblemDetails.detail), with a fallback.
 */
export function toErrorMessage(error: unknown, fallback: string): string {
    if (axios.isAxiosError(error)) {
        const detail = error.response?.data?.detail;
        if (typeof detail === 'string' && detail.length > 0) {
            return detail;
        }
    }
    return fallback;
}
