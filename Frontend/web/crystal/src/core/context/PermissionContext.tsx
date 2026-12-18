import React, { createContext, useContext, useCallback } from 'react';
import { useQuery } from '@tanstack/react-query';
import { useAuth } from '../../modules/auth/context/AuthContext';
import { apiClient } from '../api/client';
import { queryKeys } from '../api/queryClient';
import type { PermissionsMap } from '../../types';

export type PermissionAction = 'view' | 'create' | 'update' | 'delete' | 'export' | 'archive';

interface PermissionContextValue {
  permissions: PermissionsMap | undefined;
  isLoading: boolean;
  can: (page: string, action: PermissionAction) => boolean;
  refetchPermissions: () => Promise<unknown>;
}

const PermissionContext = createContext<PermissionContextValue | undefined>(undefined);

export const PermissionProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { user, isAuthenticated } = useAuth();

  const { data: permissions, isLoading, refetch } = useQuery({
    queryKey: queryKeys.permissions.my,
    queryFn: async () => {
      const data = await apiClient.get<PermissionsMap>('/permissions/my');
      return data;
    },
    enabled: isAuthenticated,
    staleTime: 1000 * 60 * 5,
  });

  const can = useCallback(
    (page: string, action: PermissionAction): boolean => {
      if (user?.isPlatformAdmin) {
        return true;
      }

      if (!permissions || !permissions[page]) {
        return false;
      }

      const perm = permissions[page];
      switch (action) {
        case 'view':
          return !!perm.canView;
        case 'create':
          return !!perm.canCreate;
        case 'update':
          return !!perm.canUpdate;
        case 'delete':
          return !!perm.canDelete;
        case 'export':
          return !!perm.canExport;
        case 'archive':
          return !!perm.canArchive;
        default:
          return false;
      }
    },
    [user?.isPlatformAdmin, permissions]
  );

  return (
    <PermissionContext.Provider
      value={{
        permissions,
        isLoading,
        can,
        refetchPermissions: refetch,
      }}
    >
      {children}
    </PermissionContext.Provider>
  );
};

export const usePermissions = (): PermissionContextValue => {
  const context = useContext(PermissionContext);
  if (!context) {
    throw new Error('usePermissions must be used within a PermissionProvider');
  }
  return context;
};