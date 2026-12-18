import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { ReactQueryDevtools } from '@tanstack/react-query-devtools'
import { Toaster } from 'sonner'
import { Outlet } from 'react-router-dom'

const queryClient = new QueryClient()

export default function RootLayout() {
    return (
        <QueryClientProvider client={queryClient}>
            <div className="min-h-screen bg-[#0D0F14] text-[#FFFFFF]">
                <Outlet />
            </div>
            <ReactQueryDevtools position="bottom-right" />
            <Toaster
                position="top-center"
                theme="light"
                richColors={false}
                gap={8}
                toastOptions={{
                    style: {
                        fontFamily: "'Google Sans', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif",
                        background: '#111827',
                        color: '#FFFFFF',
                        border: 'none',
                        borderRadius: '999px',
                        padding: '12px 20px',
                        fontSize: '14px',
                        fontWeight: '500',
                        boxShadow: '0 8px 32px rgba(15, 23, 42, 0.18)',
                        display: 'inline-flex',
                        alignItems: 'center',
                        gap: '10px',
                        minWidth: '0',
                        width: 'fit-content',
                        maxWidth: 'none',
                    },
                }}
            />
        </QueryClientProvider>
    )
}
