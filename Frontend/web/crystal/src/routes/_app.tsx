import { createFileRoute, redirect } from '@tanstack/react-router'
import { AppLayout } from '@/components/layout'
import { APP_CONFIG } from '@/core/config'

/**
 * Signed-in area of the app. The sidebar shell and the auth guard live here so
 * public routes (marketing site, login) stay outside the chrome.
 */
export const Route = createFileRoute('/_app')({
  beforeLoad: () => {
    let token: string | null = null
    try {
      token = localStorage.getItem(APP_CONFIG.AUTH_TOKEN_KEY)
    } catch {
      token = null
    }

    if (!token) {
      throw redirect({ to: '/login' })
    }
  },
  component: AppLayout,
})
