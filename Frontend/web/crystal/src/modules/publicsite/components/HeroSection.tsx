import { ArrowUpRight, Star } from 'lucide-react'
import { DashboardMockup } from './DashboardMockup'

const TRUSTED_COMPANIES = ['Netdot', 'Sparkweb', 'Pixelpath', 'CodeLine', 'Digitech']

export function HeroSection() {
    return (
        <section className="relative pt-20 pb-20 lg:pt-24 lg:pb-24 overflow-hidden bg-white">
            {/* Soft Pastel Mint & Sky Aura Gradient */}
            <div className="absolute inset-0 pointer-events-none overflow-hidden">
                {/* Top-left mint orb — large anchor */}
                <div
                    className="absolute -top-32 -left-20 w-[600px] h-[600px] rounded-full blur-3xl opacity-85"
                    style={{ background: 'radial-gradient(circle, #DCFCE7 0%, rgba(220,252,231,0) 65%)' }}
                />
                {/* Top-right sky orb */}
                <div
                    className="absolute -top-16 right-0 w-[520px] h-[520px] rounded-full blur-3xl opacity-80"
                    style={{ background: 'radial-gradient(circle, #BAE6FD 0%, rgba(186,230,253,0) 65%)' }}
                />
                {/* Center-left lavender orb */}
                <div
                    className="absolute top-1/3 -left-16 w-[400px] h-[400px] rounded-full blur-3xl opacity-75"
                    style={{ background: 'radial-gradient(circle, #EDE9FE 0%, rgba(237,233,254,0) 65%)' }}
                />
                {/* Center-right peach orb */}
                <div
                    className="absolute top-1/4 right-1/5 w-[380px] h-[380px] rounded-full blur-3xl opacity-75"
                    style={{ background: 'radial-gradient(circle, #FEF3C7 0%, rgba(254,243,199,0) 65%)' }}
                />
                {/* Bottom center mint-sky blend orb */}
                <div
                    className="absolute bottom-0 left-1/2 -translate-x-1/2 w-[700px] h-[360px] rounded-full blur-3xl opacity-80"
                    style={{ background: 'radial-gradient(ellipse, #CCFBF1 0%, rgba(204,251,241,0) 70%)' }}
                />
                {/* Bottom-right rose accent orb */}
                <div
                    className="absolute bottom-10 right-10 w-[280px] h-[280px] rounded-full blur-3xl opacity-65"
                    style={{ background: 'radial-gradient(circle, #FCE7F3 0%, rgba(252,231,243,0) 65%)' }}
                />
            </div>

            <div className="max-w-6xl mx-auto px-4 sm:px-6 relative z-10">
                {/* Centered Hero Copy */}
                <div className="text-center max-w-2xl mx-auto">
                    <div className="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-white/90 border border-slate-200/80 shadow-xs mb-6">
                        <span className="px-2 py-0.5 rounded-full bg-[#111827] text-white text-[12px] font-semibold uppercase tracking-wider">
                            New
                        </span>
                        <span className="text-[14px] font-medium text-[#4B5563]">
                            All-in-One Workforce &amp; Operations OS
                        </span>
                    </div>

                    <h1 className="text-4xl sm:text-5xl lg:text-[60px] font-semibold text-[#111827] tracking-tight leading-[1.12]">
                        The Ultimate Workforce Management Platform
                    </h1>

                    <p className="mt-5 text-[16px] sm:text-[18px] text-[#4B5563] leading-relaxed max-w-xl mx-auto">
                        Empowering your organization to manage teams, attendance, payroll, and projects with intuitive tools and isolated tenant security.
                    </p>

                    {/* Dual Pill CTAs */}
                    <div className="mt-8 flex items-center justify-center gap-3 flex-wrap">
                        <a
                            href="/register"
                            className="inline-flex items-center gap-2.5 pl-5 pr-2 py-2 bg-[#111827] text-white text-[16px] font-medium rounded-full hover:bg-[#1F2937] transition-all shadow-sm"
                        >
                            <span>Start Free Trial</span>
                            <span className="w-7 h-7 rounded-full bg-white/15 flex items-center justify-center">
                                <ArrowUpRight className="size-4" />
                            </span>
                        </a>
                        <a
                            href="#features"
                            className="inline-flex items-center justify-center px-6 py-2.5 bg-white text-[#111827] text-[16px] font-medium rounded-full border border-slate-200 hover:border-slate-300 hover:bg-slate-50 transition-all"
                        >
                            Explore Features
                        </a>
                    </div>
                </div>

                {/* 3-Column Visual Showcase (Left Metric Card + Center Mockup + Right Rating Card) */}
                <div className="mt-14 grid grid-cols-1 lg:grid-cols-12 gap-6 items-center">
                    {/* Left Floating Info Card */}
                    <div className="hidden lg:block lg:col-span-4">
                        <div className="bg-white/90 backdrop-blur-sm border border-slate-200/80 rounded-2xl p-6 shadow-[0_8px_30px_rgba(15,23,42,0.05)] max-w-xs ml-auto">
                            <h3 className="text-[18px] font-semibold text-[#111827]">Goal-Based Operations</h3>
                            <p className="mt-2 text-[14px] text-[#6B7280] leading-relaxed">
                                Align departments, track attendance, and automate payroll from a single unified workspace.
                            </p>
                            <div className="mt-5 flex items-center gap-3">
                                <div className="flex -space-x-2">
                                    {['bg-[#22C55E]', 'bg-[#38BDF8]', 'bg-[#F59E0B]'].map((bg, idx) => (
                                        <span
                                            key={idx}
                                            className={`w-8 h-8 rounded-full ${bg} border-2 border-white flex items-center justify-center text-[13px] font-semibold text-white`}
                                        >
                                            {['AS', 'MK', 'JR'][idx]}
                                        </span>
                                    ))}
                                </div>
                                <div>
                                    <p className="text-[16px] font-bold text-[#111827] leading-none">2,500+</p>
                                    <p className="text-[13px] text-[#6B7280] mt-0.5">Active Teams</p>
                                </div>
                            </div>
                        </div>
                    </div>

                    {/* Center Mockup */}
                    <div className="lg:col-span-4">
                        <DashboardMockup />
                    </div>

                    {/* Right Floating Trust Card */}
                    <div className="hidden lg:block lg:col-span-4">
                        <div className="bg-white/90 backdrop-blur-sm border border-slate-200/80 rounded-2xl p-6 shadow-[0_8px_30px_rgba(15,23,42,0.05)] max-w-xs mr-auto">
                            <div className="flex items-center gap-1 mb-3">
                                {Array.from({ length: 5 }).map((_, i) => (
                                    <span
                                        key={i}
                                        className="w-5 h-5 rounded bg-[#22C55E] text-white flex items-center justify-center"
                                    >
                                        <Star className="size-3 fill-current" />
                                    </span>
                                ))}
                            </div>
                            <h3 className="text-[18px] font-semibold text-[#111827]">Best on the market</h3>
                            <p className="mt-2 text-[14px] text-[#6B7280] leading-relaxed">
                                “Crystal replaced four separate HR and project tools for us in a single afternoon.”
                            </p>
                            <p className="mt-3 text-[13px] font-medium text-[#111827]">4.9 / 5 Average Rating</p>
                        </div>
                    </div>
                </div>

                {/* Trusted By Logos Strip */}
                <div className="mt-16 pt-8 border-t border-slate-100 text-center">
                    <p className="text-[14px] font-medium text-[#6B7280] mb-6">
                        Trusted by the world&apos;s most innovative teams
                    </p>
                    <div className="flex flex-wrap items-center justify-center gap-x-10 gap-y-4">
                        {TRUSTED_COMPANIES.map((company) => (
                            <span
                                key={company}
                                className="text-[16px] font-semibold tracking-tight text-[#4B5563]/80 hover:text-[#111827] transition-colors"
                            >
                                {company}
                            </span>
                        ))}
                    </div>
                </div>
            </div>
        </section>
    )
}
