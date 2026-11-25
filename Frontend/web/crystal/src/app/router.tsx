import { createBrowserRouter } from 'react-router-dom'
import RootLayout from './layout'

// Public site
import { HomePage } from '@/modules/publicsite'

const router = createBrowserRouter([
    {
        path: '/',
        element: <RootLayout />,
        children: [
            {
                path: '',
                element: <HomePage />,
            },
            {
                path: 'pricing',
                element: <div className="p-6"><h1 className="text-2xl font-bold">Pricing</h1><p className="text-text-sub mt-2">Coming soon</p></div>,
            },
            {
                path: 'jobs',
                element: <div className="p-6"><h1 className="text-2xl font-bold">Jobs</h1><p className="text-text-sub mt-2">Coming soon</p></div>,
            },
            {
                path: 'contact',
                element: <div className="p-6"><h1 className="text-2xl font-bold">Contact</h1><p className="text-text-sub mt-2">Coming soon</p></div>,
            },
            {
                path: 'login',
                element: <div className="p-6"><h1 className="text-2xl font-bold">Login</h1><p className="text-text-sub mt-2">Coming soon</p></div>,
            },
            {
                path: 'register',
                element: <div className="p-6"><h1 className="text-2xl font-bold">Register</h1><p className="text-text-sub mt-2">Coming soon</p></div>,
            },
            {
                path: 'admin/*',
                children: [
                    {
                        path: '',
                        element: <div className="p-6"><h1 className="text-2xl font-bold">Admin</h1><p className="text-text-sub mt-2">Coming soon</p></div>,
                    },
                ],
            },
        ],
    },
])

export default router
