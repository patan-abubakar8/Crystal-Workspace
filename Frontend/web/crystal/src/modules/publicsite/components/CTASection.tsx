import { ArrowUpRight, Globe, Lock, Shield, Star } from 'lucide-react'

export function CTASection() {
    return (
        <section className="relative bg-white overflow-hidden">
            {/* Global CTA section orbs */}
            <div className="absolute inset-0 pointer-events-none">
                <div className="absolute -top-20 left-0 w-[500px] h-[500px] rounded-full blur-3xl opacity-45"
                    style={{ background: 'radial-gradient(circle, #DCFCE7 0%, rgba(220,252,231,0) 65%)' }} />
                <div className="absolute top-0 right-0 w-[420px] h-[420px] rounded-full blur-3xl opacity-40"
                    style={{ background: 'radial-gradient(circle, #BAE6FD 0%, rgba(186,230,253,0) 65%)' }} />
                <div className="absolute top-1/2 -translate-y-1/2 left-1/2 -translate-x-1/2 w-[640px] h-[380px] rounded-full blur-3xl opacity-30"
                    style={{ background: 'radial-gradient(ellipse, #EDE9FE 0%, rgba(237,233,254,0) 65%)' }} />
                <div className="absolute bottom-10 -left-10 w-[400px] h-[400px] rounded-full blur-3xl opacity-38"
                    style={{ background: 'radial-gradient(circle, #CCFBF1 0%, rgba(204,251,241,0) 65%)' }} />
                <div className="absolute bottom-0 right-0 w-[460px] h-[460px] rounded-full blur-3xl opacity-40"
                    style={{ background: 'radial-gradient(circle, #FCE7F3 0%, rgba(252,231,243,0) 65%)' }} />
            </div>
            {/* 1. Centered 5-Star Testimonial Section */}
            <div className="relative z-10 py-20 overflow-hidden">
                <div className="absolute inset-0 pointer-events-none">
                    <div
                        className="absolute top-1/2 left-1/3 -translate-y-1/2 w-80 h-80 rounded-full blur-3xl opacity-55"
                        style={{ background: 'radial-gradient(circle, #DCFCE7 0%, transparent 70%)' }}
                    />
                    <div
                        className="absolute top-1/2 right-1/3 -translate-y-1/2 w-80 h-80 rounded-full blur-3xl opacity-55"
                        style={{ background: 'radial-gradient(circle, #E0F2FE 0%, transparent 70%)' }}
                    />
                </div>

                <div className="max-w-3xl mx-auto px-4 sm:px-6 text-center relative z-10">
                    <div className="flex items-center justify-center gap-1 text-[#F59E0B] mb-3">
                        {Array.from({ length: 5 }).map((_, i) => (
                            <Star key={i} className="size-4 fill-current" />
                        ))}
                    </div>
                    <p className="text-xs font-semibold text-[#111827] mb-4">G2 Crowd &amp; Trustpilot</p>
                    <blockquote className="text-xl sm:text-2xl font-medium text-[#111827] leading-snug tracking-tight">
                        &ldquo;Crystal has completely transformed how we manage our workforce. The real-time attendance and payroll workflows are a lifesaver!&rdquo;
                    </blockquote>
                    <div className="mt-6 flex flex-col items-center">
                        <div className="w-10 h-10 rounded-full bg-[#111827] text-white flex items-center justify-center text-xs font-semibold">
                            SB
                        </div>
                        <p className="mt-2 text-xs font-semibold text-[#111827]">Serena Butler</p>
                        <p className="text-[12px] text-[#6B7280]">VP of People, Sparkweb</p>
                    </div>
                </div>
            </div>

            {/* 2. Bottom Final CTA / Workspace Launch Card */}
            <div className="max-w-6xl mx-auto px-4 sm:px-6 pb-24">
                <div className="relative rounded-3xl bg-[#F8FAFC] border border-slate-200/80 p-8 md:p-14 overflow-hidden">
                    {/* Soft pastel background glows */}
                    <div
                        className="absolute -top-24 -right-24 w-96 h-96 rounded-full blur-3xl opacity-60 pointer-events-none"
                        style={{ background: 'radial-gradient(circle, #DCFCE7 0%, transparent 70%)' }}
                    />
                    <div
                        className="absolute -bottom-24 -left-24 w-96 h-96 rounded-full blur-3xl opacity-50 pointer-events-none"
                        style={{ background: 'radial-gradient(circle, #E0F2FE 0%, transparent 70%)' }}
                    />

                    <div className="relative z-10 grid grid-cols-1 lg:grid-cols-12 gap-10 items-center">
                        <div className="lg:col-span-7">
                            <span className="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-[#DCFCE7] text-[#15803D] text-xs font-semibold mb-5">
                                Start today
                            </span>
                            <h2 className="text-3xl sm:text-4xl font-semibold tracking-tight text-[#111827] leading-tight">
                                Your workspace is one click away
                            </h2>
                            <p className="mt-4 text-sm sm:text-base text-[#4B5563] leading-relaxed max-w-xl">
                                Get your company set up on{' '}
                                <code className="text-[#16A34A] font-mono bg-white border border-slate-200 px-2 py-0.5 rounded-md text-xs">
                                    yourcompany.crystal.com
                                </code>{' '}
                                in under 5 minutes. No IT department needed.
                            </p>

                            <div className="mt-7 flex items-center gap-3 flex-wrap">
                                <a
                                    href="/register"
                                    className="inline-flex items-center gap-2.5 pl-5 pr-2 py-2 bg-[#111827] text-white text-sm font-medium rounded-full hover:bg-[#1F2937] transition-colors shadow-sm"
                                >
                                    <span>Start Free Trial — No Card Needed</span>
                                    <span className="w-7 h-7 rounded-full bg-white/15 flex items-center justify-center">
                                        <ArrowUpRight className="size-4" />
                                    </span>
                                </a>
                                <a
                                    href="/contact"
                                    className="inline-flex items-center justify-center px-6 py-2.5 bg-white text-[#111827] text-sm font-medium rounded-full border border-slate-200 hover:border-slate-300 hover:bg-slate-50 transition-colors"
                                >
                                    Talk to Sales
                                </a>
                            </div>

                            <div className="mt-6 flex items-center gap-4 text-xs text-[#6B7280] flex-wrap">
                                <span className="flex items-center gap-1.5">
                                    <Shield className="size-3.5 text-[#16A34A]" /> 14-day free trial
                                </span>
                                <span>&middot;</span>
                                <span className="flex items-center gap-1.5">
                                    <Lock className="size-3.5 text-[#0284C7]" /> Isolated database
                                </span>
                                <span>&middot;</span>
                                <span className="flex items-center gap-1.5">
                                    <Globe className="size-3.5 text-[#7C3AED]" /> Cancel anytime
                                </span>
                            </div>
                        </div>

                        {/* Right Side Clean Preview Card */}
                        <div className="lg:col-span-5">
                            <div className="bg-white border border-slate-200/90 rounded-2xl p-6 shadow-[0_12px_36px_rgba(15,23,42,0.06)]">
                                <div className="flex items-center justify-between pb-4 border-b border-slate-100">
                                    <span className="text-sm font-semibold text-[#111827]">Instant Provisioning</span>
                                    <span className="px-2.5 py-0.5 rounded-full bg-[#DCFCE7] text-[#15803D] text-[12px] font-semibold">
                                        Ready in 60s
                                    </span>
                                </div>
                                <div className="mt-4 space-y-3">
                                    {[
                                        { step: '1. Dedicated PostgreSQL DB', status: 'Provisioned' },
                                        { step: '2. Custom Subdomain SSL', status: 'Active' },
                                        { step: '3. RBAC & Payroll Engine', status: 'Enabled' },
                                    ].map((row) => (
                                        <div
                                            key={row.step}
                                            className="flex items-center justify-between p-3 rounded-xl bg-[#F8FAFC] border border-slate-100"
                                        >
                                            <span className="text-xs font-medium text-[#374151]">{row.step}</span>
                                            <span className="text-[12px] font-semibold text-[#16A34A]">{row.status}</span>
                                        </div>
                                    ))}
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    )
}
