import { useQuery, type UseQueryOptions } from '@tanstack/react-query';
import { apiClient } from '../../../api/client';
import type { TransactionLine } from '../../../api/api';

export const transactionLineKeys = {
    all: ['transactionLines'] as const,
    lists: () => [...transactionLineKeys.all, 'list'] as const,
    list: () => [...transactionLineKeys.lists()] as const,
    details: () => [...transactionLineKeys.all, 'detail'] as const,
    detail: (id: number) => [...transactionLineKeys.details(), id] as const,
};


export const useTransactionLines = (options?: Omit<UseQueryOptions<TransactionLine[], Error>, 'queryKey' | 'queryFn'>) => {
    return useQuery({
        queryKey: transactionLineKeys.list(),
        queryFn: async () => {
            return await apiClient.api.transactionLinesList();
        },
        ...options,
    });
};


export const useTransactionLine = (
    id: number,
    options?: Omit<UseQueryOptions<TransactionLine, Error>, 'queryKey' | 'queryFn'>
) => {
    return useQuery({
        queryKey: transactionLineKeys.detail(id),
        queryFn: async () => {
            return await apiClient.api.transactionLinesDetail(id);
        },
        enabled: !!id,
        ...options,
    });
};

export type { TransactionLine };
