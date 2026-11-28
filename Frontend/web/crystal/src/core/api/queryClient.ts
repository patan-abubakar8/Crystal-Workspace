import { QueryClient } from '@tanstack/react-query';

export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 1000 * 60 * 2,
      gcTime: 1000 * 60 * 10,
      retry: (failureCount, error: unknown) => {
        const statusCode = (error as { statusCode?: number })?.statusCode;
        if (statusCode === 401 || statusCode === 403 || statusCode === 404) {
          return false;
        }
        return failureCount < 2;
      },
      refetchOnWindowFocus: false,
    },
    mutations: {
      retry: false,
    },
  },
});

export const queryKeys = {
  auth: {
    profile: ['auth', 'profile'] as const,
  },
  dashboard: {
    stats: ['dashboard', 'stats'] as const,
    mine: ['dashboard', 'mine'] as const,
  },
  employees: {
    all: ['employees'] as const,
    list: (filters?: Record<string, unknown>) => ['employees', 'list', filters] as const,
    detail: (id: string) => ['employees', 'detail', id] as const,
    history: (id: string) => ['employees', 'history', id] as const,
  },
  employeeDrafts: {
    all: ['employee-drafts'] as const,
    list: (filters?: Record<string, unknown>) => ['employee-drafts', 'list', filters] as const,
    detail: (id: string) => ['employee-drafts', 'detail', id] as const,
    reference: ['employee-drafts', 'reference'] as const,
  },
  departments: {
    all: ['departments'] as const,
  },
  projects: {
    all: ['projects'] as const,
    detail: (id: string) => ['projects', id] as const,
    tasks: (id: string) => ['projects', id, 'tasks'] as const,
    members: (id: string) => ['projects', id, 'members'] as const,
  },
  organizationalUnits: {
    all: ['organizational-units'] as const,
    hierarchy: ['organizational-units', 'hierarchy'] as const,
    members: (unitId: string) => ['organizational-units', unitId, 'members'] as const,
    children: (parentId: string) => ['organizational-units', parentId, 'children'] as const,
    search: (query: string) => ['organizational-units', 'search', query] as const,
  },
  leaves: {
    my: ['leaves', 'my'] as const,
    types: ['leaves', 'types'] as const,
    balances: (employeeId?: string) => ['leaves', 'balances', employeeId] as const,
    pending: ['leaves', 'pending'] as const,
  },
  permissions: {
    my: ['permissions', 'my'] as const,
    roles: ['permissions', 'roles'] as const,
  },
  attendance: {
    today: ['attendance', 'today'] as const,
    heatmap: (employeeId?: string, months?: number) => ['attendance', 'heatmap', employeeId, months] as const,
    summary: (employeeId?: string, days?: number, year?: number, month?: number) =>
      ['attendance', 'summary', employeeId, days, year, month] as const,
    overview: ['attendance', 'overview'] as const,
    list: (filters?: Record<string, unknown>) => ['attendance', 'list', filters] as const,
  },
};