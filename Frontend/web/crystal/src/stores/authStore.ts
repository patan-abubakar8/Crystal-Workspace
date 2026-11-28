import { store } from '@tanstack/react-store'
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

export const authStore = store<AuthState>({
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
    login: async (state, credentials: LoginCredentials) => {
      state.isLoading = true
      try {
        const session = await authApi.login(credentials)
        state.token = session.access_token
        state.user = session.user
        state.isAuthenticated = true
        state.isLoading = false
        localStorage.setItem(APP_CONFIG.AUTH_TOKEN_KEY, session.access_token)
        queryClient.setQueryData(queryKeys.auth.profile, { user: session.user })
        identifyAnalyticsUser(session.user, { role: session.user.role, method: 'password' })
        captureAnalyticsEvent('user_signed_in', { role: session.user.role, method: 'password' })
      } catch (err: any) {
        state.isLoading = false
        throw err
      }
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
    demoLogin: async (state, role: 'SuperAdmin' | 'HR') => {
      state.isLoading = true
      try {
        if (role === 'SuperAdmin') {
          await authStore.actions.login({ email: 'superadmin@organize.com', password: 'Admin@123' })
        } else {
          await authStore.actions.login({ email: 'hr@organize.com', password: 'HR@123' })
        }
      } catch (err) {
        state.isLoading = false
        throw err
      }
    },
  },
})

export const useAuthStore = authStore.useStore