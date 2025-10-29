import { useMutation, useQuery, useQueryClient, type UseQueryOptions } from '@tanstack/react-query';
import { apiClient } from '../../../api/client';
import type { Rule, UpdateRule, ApplyRuleRequest, RuleBuilderField, CreateRuleRequest } from '../../../api/api';

// Query keys for cache management
export const ruleKeys = {
    all: ['rules'] as const,
    lists: () => [...ruleKeys.all, 'list'] as const,
    list: (filters?: { type?: string }) => [...ruleKeys.lists(), filters] as const,
    details: () => [...ruleKeys.all, 'detail'] as const,
    detail: (id: number) => [...ruleKeys.details(), id] as const,
    active: () => [...ruleKeys.all, 'active'] as const,
    paged: (pageNumber: number, pageSize: number, type?: string) =>
        [...ruleKeys.all, 'paged', { pageNumber, pageSize, type }] as const,
    fields: () => [...ruleKeys.all, 'fields'] as const,
};

// Query: Get all rules
export const useRules = (options?: Omit<UseQueryOptions<UpdateRule[], Error>, 'queryKey' | 'queryFn'>) => {
    return useQuery({
        queryKey: ruleKeys.lists(),
        queryFn: async () => {
            return await apiClient.api.rulesList();
        },
        ...options,
    });
};

// Query: Get rule by ID
export const useRule = (
    id: number,
    options?: Omit<UseQueryOptions<UpdateRule, Error>, 'queryKey' | 'queryFn'>
) => {
    return useQuery({
        queryKey: ruleKeys.detail(id),
        queryFn: async () => {
            return await apiClient.api.rulesDetail(id);
        },
        enabled: !!id,
        ...options,
    });
};

// NOTE: Commented out - API endpoints not currently implemented
// // Query: Get rules by type
// export const useRulesByType = (
//     type: string,
//     options?: Omit<UseQueryOptions<Rule[], Error>, 'queryKey' | 'queryFn'>
// ) => {
//     return useQuery({
//         queryKey: ruleKeys.list({ type }),
//         queryFn: async () => {
//             return await apiClient.api.rulesByTypeDetail(type);
//         },
//         enabled: !!type,
//         ...options,
//     });
// };

// // Query: Get active rules
// export const useActiveRules = (options?: Omit<UseQueryOptions<Rule[], Error>, 'queryKey' | 'queryFn'>) => {
//     return useQuery({
//         queryKey: ruleKeys.active(),
//         queryFn: async () => {
//             return await apiClient.api.rulesActiveList();
//         },
//         ...options,
//     });
// };

// // Query: Get paged rules
// export const usePagedRules = (
//     pageNumber: number = 1,
//     pageSize: number = 10,
//     type?: string,
//     options?: Omit<UseQueryOptions<void, Error>, 'queryKey' | 'queryFn'>
// ) => {
//     return useQuery({
//         queryKey: ruleKeys.paged(pageNumber, pageSize, type),
//         queryFn: async () => {
//             return await apiClient.api.rulesPagedList({ pageNumber, pageSize, type });
//         },
//         ...options,
//     });
// };

// Query: Get fields for rule builder
export const useRuleFields = (options?: Omit<UseQueryOptions<RuleBuilderField[], Error>, 'queryKey' | 'queryFn'>) => {
    return useQuery({
        queryKey: ruleKeys.fields(),
        queryFn: async () => {
            return await apiClient.api.rulesGetFieldsList();
        },
        ...options,
    });
};

// Mutation: Create rule
export const useCreateRule = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async (data: CreateRuleRequest) => {
            return await apiClient.api.rulesCreate(data);
        },
        onSuccess: () => {
            // Invalidate and refetch rules queries
            queryClient.invalidateQueries({ queryKey: ruleKeys.lists() });
            queryClient.invalidateQueries({ queryKey: ruleKeys.active() });
        },
    });
};

// Mutation: Update rule
export const useUpdateRule = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async ({ id, data }: { id: number; data: CreateRuleRequest }) => {
            return await apiClient.api.rulesUpdate(id, data);
        },
        onSuccess: (_, variables) => {
            // Invalidate specific rule and all lists
            queryClient.invalidateQueries({ queryKey: ruleKeys.detail(variables.id) });
            queryClient.invalidateQueries({ queryKey: ruleKeys.lists() });
        },
    });
};

// Mutation: Delete rule
export const useDeleteRule = () => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: async (id: number) => {
            return await apiClient.api.rulesDelete(id);
        },
        onSuccess: (_, id) => {
            // Remove from cache and invalidate lists
            queryClient.removeQueries({ queryKey: ruleKeys.detail(id) });
            queryClient.invalidateQueries({ queryKey: ruleKeys.lists() });
            queryClient.invalidateQueries({ queryKey: ruleKeys.active() });
        },
    });
};

// Mutation: Apply rule
export const useApplyRule = () => {
    return useMutation({
        mutationFn: async (data: ApplyRuleRequest) => {
            return await apiClient.api.rulesApplyRuleCreate(data);
        },
    });
};


// Export types for convenience
export type { Rule, UpdateRule, ApplyRuleRequest, RuleBuilderField, CreateRuleRequest };
