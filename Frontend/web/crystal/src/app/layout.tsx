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
            <Toaster position="top-right" theme="dark" />
        </QueryClientProvider>
    )
}
