import { Outlet, createRootRoute } from '@tanstack/react-router'
import { QueryClientProvider } from '@tanstack/react-query'
import { Toaster } from 'sonner'
import { DesignSystemProvider } from '@/design-system/DesignSystemProvider'
import { NotificationProvider } from '@/core/context/NotificationContext'
import { AuthProvider } from '@/modules/auth/context/AuthContext'
import { PermissionProvider } from '@/core/context/PermissionContext'
import { queryClient } from '@/core/api/queryClient'

export const Route = createRootRoute({
    component: () => {
        return (
            <QueryClientProvider client={queryClient}>
                <DesignSystemProvider>
                    <NotificationProvider>
                        <AuthProvider>
                            <PermissionProvider>
                                <div className="min-h-screen bg-background text-foreground">
                                    <Outlet />
                                    <Toaster
                                        position="top-center"
                                        theme="light"
                                        richColors={false}
                                        gap={8}
                                        toastOptions={{
                                            style: {
                                                fontFamily: "'Google Sans', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif",
                                                background: 'hsl(var(--background))',
                                                color: 'hsl(var(--foreground))',
                                                border: 'none',
                                                borderRadius: '999px',
                                                padding: '12px 22px',
                                                fontSize: '14.5px',
                                                fontWeight: '500',
                                                boxShadow: '0 8px 32px rgba(15, 23, 42, 0.22)',
                                                whiteSpace: 'nowrap',
                                                display: 'inline-flex',
                                                    alignItems: 'center',
                                                    gap: '10px',
                                                    width: 'fit-content',
                                                    maxWidth: 'none',
                                            },
                                            descriptionStyle: {
                                                display: 'none',
                                            },
                                        }}
                                    />
                                </div>
                            </PermissionProvider>
                        </AuthProvider>
                    </NotificationProvider>
                </DesignSystemProvider>
            </QueryClientProvider>
        )
    },
})
