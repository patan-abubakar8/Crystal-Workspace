import { createStore } from '@tanstack/store'
import { useStore } from '@tanstack/react-store'
import { queryClient } from '../core/api/queryClient'
import { APP_CONFIG } from '../core/config'
import { captureAnalyticsEvent, resetAnalyticsUser } from '../core/analytics/posthog'
import type { User } from '../types'

interface AuthState {
  token: string | null
  user: User | null
  isAuthenticated: boolean
  isLoading: boolean
}

interface AuthActions {
  setToken: (token: string | null) => void
  setUser: (user: User | null) => void
  setLoading: (isLoading: boolean) => void
  logout: () => void
}

const readToken = (): string | null => {
  try {
    return localStorage.getItem(APP_CONFIG.AUTH_TOKEN_KEY)
  } catch {
    return null
  }
}

const readUser = (): User | null => {
  try {
    const stored = localStorage.getItem(APP_CONFIG.USER_DATA_KEY)
    return stored ? (JSON.parse(stored) as User) : null
  } catch {
    return null
  }
}

const initialToken = typeof window === 'undefined' ? null : readToken()
const initialUser = typeof window === 'undefined' ? null : readUser()

export const authStore = createStore<AuthState, AuthActions>(
  {
    token: initialToken,
    user: initialUser,
    isAuthenticated: !!initialToken && !!initialUser,
    isLoading: false,
  },
  ({ setState }) => ({
    setToken: (token: string | null) => {
      try {
        if (token) localStorage.setItem(APP_CONFIG.AUTH_TOKEN_KEY, token)
        else localStorage.removeItem(APP_CONFIG.AUTH_TOKEN_KEY)
      } catch {
        // storage unavailable — the in-memory session still works for this tab
      }
      setState((state) => ({
        ...state,
        token,
        isAuthenticated: !!token && !!state.user,
      }))
    },

    setUser: (user: User | null) => {
      try {
        if (user) localStorage.setItem(APP_CONFIG.USER_DATA_KEY, JSON.stringify(user))
        else localStorage.removeItem(APP_CONFIG.USER_DATA_KEY)
      } catch {
        // ignore quota / privacy-mode failures
      }
      setState((state) => ({
        ...state,
        user,
        isAuthenticated: !!state.token && !!user,
      }))
    },

    setLoading: (isLoading: boolean) => {
      setState((state) => ({ ...state, isLoading }))
    },

    logout: () => {
      try {
        localStorage.removeItem(APP_CONFIG.AUTH_TOKEN_KEY)
        localStorage.removeItem(APP_CONFIG.USER_DATA_KEY)
      } catch {
        // ignore storage failures during sign-out
      }
      setState(() => ({
        token: null,
        user: null,
        isAuthenticated: false,
        isLoading: false,
      }))
      queryClient.clear()
      resetAnalyticsUser()
      captureAnalyticsEvent('user_signed_out')
    },
  })
)

export const useAuthStore = <T>(selector: (state: AuthState) => T): T =>
  useStore(authStore, selector)

// Action shortcuts for use in components
export const authStoreActions = authStore.actions
