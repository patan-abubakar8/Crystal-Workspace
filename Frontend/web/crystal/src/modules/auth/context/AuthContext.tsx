import React, { createContext, useContext, useEffect } from 'react';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { authApi, type LoginCredentials } from '../api/authApi';
import type { User, AuthSession } from '../../../types';
import { APP_CONFIG } from '../../../core/config';
import { queryKeys } from '../../../core/api/queryClient';
import { useNotification } from '../../../core/context/NotificationContext';
import {
  captureAnalyticsEvent,
  identifyAnalyticsUser,
  resetAnalyticsUser,
} from '../../../core/analytics/posthog';
import { authStore, useAuthStore } from '../../../stores/authStore';

interface AuthContextType {
  token: string | null;
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (credentials: LoginCredentials) => Promise<void>;
  logout: () => void;
  demoLogin: (role: 'SuperAdmin' | 'HR') => Promise<void>;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const queryClient = useQueryClient();
  const { success, error } = useNotification();

  const { token, user, isAuthenticated, isLoading } = useAuthStore((state) => ({
    token: state.token,
    user: state.user,
    isAuthenticated: state.isAuthenticated,
    isLoading: state.isLoading,
  }));

  const {
    data: profileData,
    isLoading: isProfileLoading,
    refetch: refetchProfile,
  } = useQuery({
    queryKey: queryKeys.auth.profile,
    queryFn: authApi.getProfile,
    enabled: !!token,
    staleTime: 1000 * 60 * 5,
  });

  useEffect(() => {
    if (profileData?.user) {
      authStore.actions.setUser(profileData.user);
    }
  }, [profileData?.user]);

  const login = async (credentials: LoginCredentials) => {
    try {
      const session: AuthSession = await authApi.login(credentials);
      authStore.actions.setToken(session.access_token);
      authStore.actions.setUser(session.user);
      queryClient.setQueryData(queryKeys.auth.profile, { user: session.user });
      identifyAnalyticsUser(session.user, { role: session.user.role, method: 'password' });
      captureAnalyticsEvent('user_signed_in', {
        role: session.user.role,
        method: 'password',
      });
      success('Welcome back!', `Logged in as ${session.user.role} (${session.user.email})`);
    } catch (err: { message?: string }) {
      error('Authentication Failed', err.message || 'Invalid credentials');
      throw err;
    }
  };

  const logout = () => {
    authStore.actions.logout();
    queryClient.clear();
    captureAnalyticsEvent('user_signed_out');
    resetAnalyticsUser();
    success('Logged Out', 'You have been safely signed out.');
  };

  const demoLogin = async (role: 'SuperAdmin' | 'HR') => {
    try {
      await authStore.actions.demoLogin(role);
    } catch (err) {
      throw err;
    }
  };

  useEffect(() => {
    if (token) {
      refetchProfile();
    }
  }, [token, refetchProfile]);

  return (
    <AuthContext.Provider
      value={{
        token,
        user,
        isAuthenticated,
        isLoading: isLoading || isProfileLoading,
        login,
        logout,
        demoLogin,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = (): AuthContextType => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};
