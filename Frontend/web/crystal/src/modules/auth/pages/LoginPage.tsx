import React, { useState } from 'react'
import { useNavigate, Link } from '@tanstack/react-router'
import { useAuth } from '../context/AuthContext'
import { ArrowUpRight, Eye, EyeOff, Sparkles } from 'lucide-react'

export const LoginPage: React.FC = () => {
    const [email, setEmail] = useState('')
    const [password, setPassword] = useState('')
    const [rememberMe, setRememberMe] = useState(false)
    const [error, setError] = useState('')
    const [loading, setLoading] = useState(false)
    const [showPassword, setShowPassword] = useState(false)
    const { login } = useAuth()
    const navigate = useNavigate()

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault()
        setError('')
        setLoading(true)
        try {
            await login({ email, password })
            if (rememberMe) localStorage.setItem('rememberMe', 'true')
            navigate({ to: '/dashboard' })
        } catch (err) {
            setError((err as Error).message || 'Login failed')
        } finally {
            setLoading(false)
        }
    }

    return (
        <div className="min-h-screen bg-white flex flex-col overflow-hidden relative">

            {/* Pastel orb aura — same as landing page */}
            <div className="absolute inset-0 pointer-events-none overflow-hidden">
                <div
                    className="absolute -top-24 -left-20 w-[600px] h-[600px] rounded-full blur-3xl opacity-80"
                    style={{ background: 'radial-gradient(circle, #DCFCE7 0%, rgba(220,252,231,0) 65%)' }}
                />
                <div
                    className="absolute -top-10 right-0 w-[500px] h-[500px] rounded-full blur-3xl opacity-75"
                    style={{ background: 'radial-gradient(circle, #BAE6FD 0%, rgba(186,230,253,0) 65%)' }}
                />
                <div
                    className="absolute top-1/2 -left-10 w-[380px] h-[380px] rounded-full blur-3xl opacity-60"
                    style={{ background: 'radial-gradient(circle, #EDE9FE 0%, rgba(237,233,254,0) 65%)' }}
                />
                <div
                    className="absolute bottom-0 left-1/2 -translate-x-1/2 w-[640px] h-[320px] rounded-full blur-3xl opacity-70"
                    style={{ background: 'radial-gradient(ellipse, #CCFBF1 0%, rgba(204,251,241,0) 70%)' }}
                />
                <div
                    className="absolute bottom-10 right-10 w-[260px] h-[260px] rounded-full blur-3xl opacity-55"
                    style={{ background: 'radial-gradient(circle, #FCE7F3 0%, rgba(252,231,243,0) 65%)' }}
                />
            </div>

            {/* Top bar */}
            <div className="relative z-10 w-full px-6 pt-5 flex items-center justify-between">
                <Link to="/" className="flex items-center gap-2.5 font-semibold text-[18px] text-[#111827]">
                    <span className="w-8 h-8 rounded-xl bg-[#22C55E] text-white flex items-center justify-center shadow-xs">
                        <Sparkles className="size-4" />
                    </span>
                    <span className="tracking-tight">Crystal</span>
                </Link>
                <Link
                    to="/"
                    className="text-[14px] font-medium text-[#4B5563] hover:text-[#111827] transition-colors"
                >
                    ← Back to home
                </Link>
            </div>

            {/* Main content */}
            <div className="relative z-10 flex-1 flex items-center justify-center px-4 py-16">
                <div className="w-full max-w-4xl grid grid-cols-1 lg:grid-cols-2 gap-16 items-center">

                    {/* Left — headline */}
                    <div className="hidden lg:flex flex-col gap-6">
                        <div className="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-white/90 border border-slate-200/80 shadow-xs w-fit">
                            <span className="px-2 py-0.5 rounded-full bg-[#111827] text-white text-[12px] font-semibold uppercase tracking-wider">
                                Secure
                            </span>
                            <span className="text-[14px] font-medium text-[#4B5563]">
                                Isolated tenant workspace
                            </span>
                        </div>

                        <h1 className="text-[44px] font-semibold text-[#111827] tracking-tight leading-[1.12]">
                            Login to your<br />
                            <span className="text-[#22C55E]">Crystal Account</span>
                        </h1>

                        <p className="text-[17px] text-[#4B5563] leading-relaxed max-w-sm">
                            Secure access to your digital workspace. Your data lives in a fully isolated database — just for you.
                        </p>

                        <Link
                            to="/"
                            className="inline-flex items-center gap-2 text-[15px] font-medium text-[#4B5563] hover:text-[#111827] transition-colors mt-2 w-fit"
                        >
                            Know more about Crystal
                            <ArrowUpRight className="size-4" />
                        </Link>
                    </div>

                    {/* Right — form */}
                    <div className="w-full">
                        <div className="bg-white/80 backdrop-blur-sm border border-slate-200/80 rounded-2xl p-8 shadow-[0_8px_30px_rgba(15,23,42,0.06)]">

                            {/* Mobile logo */}
                            <div className="lg:hidden mb-6">
                                <h2 className="text-2xl font-semibold text-[#111827] tracking-tight">
                                    Login to Crystal
                                </h2>
                                <p className="text-[15px] text-[#6B7280] mt-1">Secure access to your workspace</p>
                            </div>

                            {/* Desktop form heading */}
                            <div className="hidden lg:block mb-7">
                                <h2 className="text-[21px] font-semibold text-[#111827]">Welcome back</h2>
                                <p className="text-[15px] text-[#6B7280] mt-1">Sign in to your account</p>
                            </div>

                            {error && (
                                <div className="mb-5 flex items-center gap-2.5 px-4 py-3 rounded-xl bg-red-50 border border-red-200 text-red-600 text-[14px] font-medium">
                                    <span className="shrink-0">⚠</span>
                                    {error}
                                </div>
                            )}

                            <form onSubmit={handleSubmit} className="flex flex-col gap-5">

                                {/* Email */}
                                <div className="flex flex-col gap-1.5">
                                    <label className="text-[14px] font-medium text-[#374151]">
                                        Email
                                    </label>
                                    <input
                                        type="email"
                                        value={email}
                                        onChange={(e) => setEmail(e.target.value)}
                                        placeholder="you@company.com"
                                        required
                                        className="w-full h-11 px-4 rounded-xl border border-slate-200 bg-white text-[15px] text-[#111827] placeholder:text-[#9CA3AF] outline-none transition-all focus:border-[#22C55E] focus:ring-2 focus:ring-[#22C55E]/15 [&:-webkit-autofill]:shadow-[0_0_0_1000px_white_inset] [&:-webkit-autofill]:[-webkit-text-fill-color:#111827] [&:-webkit-autofill]:border-slate-200"
                                    />
                                </div>

                                {/* Password */}
                                <div className="flex flex-col gap-1.5">
                                    <label className="text-[14px] font-medium text-[#374151]">
                                        Password
                                    </label>
                                    <div className="relative">
                                        <input
                                            type={showPassword ? 'text' : 'password'}
                                            value={password}
                                            onChange={(e) => setPassword(e.target.value)}
                                            placeholder="••••••••"
                                            required
                                            className="w-full h-11 px-4 pr-11 rounded-xl border border-slate-200 bg-white text-[15px] text-[#111827] placeholder:text-[#9CA3AF] outline-none transition-all focus:border-[#22C55E] focus:ring-2 focus:ring-[#22C55E]/15 [&:-webkit-autofill]:shadow-[0_0_0_1000px_white_inset] [&:-webkit-autofill]:[-webkit-text-fill-color:#111827] [&:-webkit-autofill]:border-slate-200"
                                        />
                                        <button
                                            type="button"
                                            onClick={() => setShowPassword(!showPassword)}
                                            className="absolute right-3 top-1/2 -translate-y-1/2 text-[#9CA3AF] hover:text-[#4B5563] transition-colors"
                                            aria-label={showPassword ? 'Hide password' : 'Show password'}
                                        >
                                            {showPassword ? <EyeOff className="size-4" /> : <Eye className="size-4" />}
                                        </button>
                                    </div>
                                </div>

                                {/* Remember & Forgot */}
                                <div className="flex items-center justify-between">
                                    <label className="flex items-center gap-2 cursor-pointer select-none">
                                        <input
                                            type="checkbox"
                                            checked={rememberMe}
                                            onChange={(e) => setRememberMe(e.target.checked)}
                                            className="w-4 h-4 rounded accent-[#22C55E] cursor-pointer"
                                        />
                                        <span className="text-[14px] text-[#4B5563]">Remember me</span>
                                    </label>
                                    <a
                                        href="/forgot-password"
                                        className="text-[14px] font-medium text-[#4B5563] hover:text-[#111827] transition-colors"
                                    >
                                        Forgot password
                                    </a>
                                </div>

                                {/* Submit */}
                                <button
                                    type="submit"
                                    disabled={loading}
                                    className="w-full inline-flex items-center justify-between pl-5 pr-2 py-2.5 bg-[#111827] text-white text-[16px] font-medium rounded-full hover:bg-[#1F2937] transition-colors disabled:opacity-50 disabled:cursor-not-allowed mt-1"
                                >
                                    <span>{loading ? 'Signing in...' : 'Log in'}</span>
                                    <span className="w-7 h-7 rounded-full bg-white/15 flex items-center justify-center">
                                        <ArrowUpRight className="size-4" />
                                    </span>
                                </button>
                            </form>
                        </div>
                    </div>
                </div>
            </div>

            {/* Footer */}
            <div className="relative z-10 w-full px-6 pb-5 flex items-center justify-between">
                <div className="flex items-center gap-5">
                    <a href="/terms" className="text-[13px] text-[#9CA3AF] hover:text-[#4B5563] transition-colors">
                        Terms of Service
                    </a>
                    <a href="/privacy" className="text-[13px] text-[#9CA3AF] hover:text-[#4B5563] transition-colors">
                        Privacy Policy
                    </a>
                </div>
                <p className="text-[13px] text-[#9CA3AF]">
                    © {new Date().getFullYear()} Crystal Workspace
                </p>
            </div>
        </div>
    )
}
