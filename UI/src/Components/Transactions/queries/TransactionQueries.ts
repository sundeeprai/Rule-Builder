import { useQuery, useMutation, useQueryClient, type UseQueryOptions } from '@tanstack/react-query';
import { apiClient } from '../../../api/client';
import type { Transaction } from '../../../api/api';


export const transactionKeys = {
    all: ['transactions'] as const,
    lists: () => [...transactionKeys.all, 'list'] as const,
    list: () => [...transactionKeys.lists()] as const,
    details: () => [...transactionKeys.all, 'detail'] as const,
    detail: (id: number) => [...transactionKeys.details(), id] as const,
};


export const useTransactions = (options?: Omit<UseQueryOptions<Transaction[], Error>, 'queryKey' | 'queryFn'>) => {
    return useQuery({
        queryKey: transactionKeys.list(),
        queryFn: async () => {
            return await apiClient.api.transactionsList();
        },
        ...options,
    });
};


export const useTransaction = (
    id: number,
    options?: Omit<UseQueryOptions<Transaction, Error>, 'queryKey' | 'queryFn'>
) => {
    return useQuery({
        queryKey: transactionKeys.detail(id),
        queryFn: async () => {
            return await apiClient.api.transactionsDetail(id);
        },
        enabled: !!id,
        ...options,
    });
};

export const useResetTransactions = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async () => {
            return await apiClient.api.rulesResetTransactionsCreate();
        },
        onSuccess: () => {
            // Invalidate and refetch transactions
            queryClient.invalidateQueries({ queryKey: transactionKeys.all });
        },
    });
};


export type { Transaction };
