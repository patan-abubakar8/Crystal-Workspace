import { Outlet, createRootRoute } from '@tanstack/react-router'
import { QueryClientProvider } from '@tanstack/react-query'
import { Toaster } from 'sonner'
import { ThemeProvider } from '@/core/context/ThemeContext'
import { NotificationProvider } from '@/core/context/NotificationContext'
import { AuthProvider } from '@/modules/auth/context/AuthContext'
import { PermissionProvider } from '@/core/context/PermissionContext'
import { queryClient } from '@/core/api/queryClient'

export const Route = createRootRoute({
  component: () => {
    return (
      <QueryClientProvider client={queryClient}>
        <ThemeProvider>
          <NotificationProvider>
            <AuthProvider>
              <PermissionProvider>
                <div className="min-h-screen bg-white dark:bg-gradient-to-br from-accent-blue/20 via-accent-purple/10 to-accent-cyan/20 dark:from-gray-800/30 dark:via-gray-900/10 dark:to-black/20 backdrop-blur-sm bg-background text-foreground">
                  <Outlet />
                  <Toaster position="top-right" theme="dark" />
                </div>
              </PermissionProvider>
            </AuthProvider>
          </NotificationProvider>
        </ThemeProvider>
      </QueryClientProvider>
    )
  },
})