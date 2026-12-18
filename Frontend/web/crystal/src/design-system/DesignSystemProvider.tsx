/**
 * Crystal Workspace Design System Provider
 * Wraps the application and provides shared design system configuration.
 */

'use client';

import React, {
  createContext,
  useContext,
  useMemo,
} from 'react';
import { designSystemConfig, type DesignSystemConfig } from './index';
import { cn } from './utils';

interface DesignSystemContextType {
  config: DesignSystemConfig;
  cn: typeof import('./utils').cn;
}

const DesignSystemContext = createContext<DesignSystemContextType | undefined>(undefined);

interface DesignSystemProviderProps {
  children: React.ReactNode;
  config?: Partial<DesignSystemConfig>;
}

export function DesignSystemProvider({
  children,
  config: userConfig,
}: DesignSystemProviderProps) {
  const config = useMemo(
    () => ({ ...designSystemConfig, ...userConfig }),
    [userConfig]
  );

  const value = useMemo<DesignSystemContextType>(
    () => ({
      config,
      cn,
    }),
    [config]
  );

  return (
    <DesignSystemContext.Provider value={value}>
      {children}
    </DesignSystemContext.Provider>
  );
}

export function useDesignSystem(): DesignSystemContextType {
  const context = useContext(DesignSystemContext);
  if (!context) {
    throw new Error('useDesignSystem must be used within a DesignSystemProvider');
  }
  return context;
}

export { cn } from './index';
export type { DesignSystemConfig };