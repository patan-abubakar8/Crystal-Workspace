import { createStore } from '@tanstack/store'
import { useStore } from '@tanstack/react-store'
import { authApi } from '../modules/auth/api/authApi'
import { queryClient } from '../core/api/queryClient'
import { queryKeys } from '../core/api/queryClient'
import { APP_CONFIG } from '../core/config'
import { captureAnalyticsEvent, identifyAnalyticsUser, resetAnalyticsUser } from '../core/analytics/posthog'
import type { AuthSession, User, LoginCredentials } from '../types'

interface AuthState {
  token: string | null
  user: User | null
  isAuthenticated: boolean
  isLoading: boolean
}

export const authStore = createStore<AuthState>({
  initialState: {
    token: typeof window !== 'undefined' ? localStorage.getItem(APP_CONFIG.AUTH_TOKEN_KEY) : null,
    user: null,
    isAuthenticated: false,
    isLoading: false,
  },
  actions: {
    setToken: (state, token: string | null) => {
      state.token = token
      state.isAuthenticated = !!token && !!state.user
      if (token) {
        localStorage.setItem(APP_CONFIG.AUTH_TOKEN_KEY, token)
      } else {
        localStorage.removeItem(APP_CONFIG.AUTH_TOKEN_KEY)
      }
    },
    setUser: (state, user: User | null) => {
      state.user = user
      state.isAuthenticated = !!state.token && !!user
    },
    setLoading: (state, isLoading: boolean) => {
      state.isLoading = isLoading
    },
    logout: (state) => {
      state.token = null
      state.user = null
      state.isAuthenticated = false
      state.isLoading = false
      localStorage.removeItem(APP_CONFIG.AUTH_TOKEN_KEY)
      queryClient.clear()
      resetAnalyticsUser()
      captureAnalyticsEvent('user_signed_out')
    },
  },
})

export const useAuthStore = <T>(selector: (state: AuthState) => T): T => {
  return useStore(authStore, selector)
}

// Action shortcuts for use in components
export const authStoreActions = authStore.actions