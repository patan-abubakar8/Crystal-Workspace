import { DashboardMockup } from './DashboardMockup'

export function HeroSection() {
    return (
        <section className="relative min-h-screen pt-24 pb-24 lg:pt-32 lg:pb-32 overflow-hidden bg-[#0D0F14] flex items-center justify-center">
            {/* Minimal background effect */}
            <div className="absolute inset-0 opacity-30 pointer-events-none">
                <div className="absolute top-40 left-1/3 w-96 h-96 rounded-full blur-3xl opacity-5" style={{ background: '#10B981' }} />
            </div>

            <div className="max-w-7xl mx-auto px-6 relative z-10 w-full">
                <div className="grid grid-cols-1 lg:grid-cols-2 gap-12 items-center">
                    {/* Left column - 50% width on desktop, scaled to 80% */}
                    <div className="flex flex-col justify-center space-y-6 scale-80 origin-left">
                        {/* Headline */}
                        <div>
                            <h1 className="text-5xl lg:text-6xl font-light leading-tight text-white tracking-tight whitespace-nowrap">
                                Manage your entire
                            </h1>
                            <h1 className="text-5xl lg:text-6xl font-light leading-tight text-[#10B981] tracking-tight whitespace-nowrap">
                                workforce effortlessly.
                            </h1>
                        </div>

                        {/* Subtitle */}
                        <p className="text-lg text-[#B4B8C3] leading-relaxed font-light">
                            Bring your team, tasks, and operations together in one unified space. Work smarter, stay organized, and keep everyone aligned.
                        </p>

                        {/* CTA Buttons */}
                        <div className="flex items-center gap-4 pt-4">
                            <button className="inline-flex items-center gap-2 px-6 py-3 bg-[#10B981] text-white rounded-lg font-medium hover:bg-[#059669] transition-all duration-200 text-base">
                                Start Free Trial
                                <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
                                    <path d="M5 12h14M12 5l7 7-7 7" />
                                </svg>
                            </button>
                            <button className="inline-flex items-center gap-2 px-6 py-3 text-base font-medium text-white border border-[#2A2D3A] rounded-lg hover:border-[#10B981] hover:text-[#10B981] transition-all duration-200">
                                Learn More
                            </button>
                        </div>
                    </div>

                    {/* Right column - 50% width on desktop, hidden on mobile, scaled to 80% */}
                    <div className="hidden lg:flex justify-center items-center scale-80 origin-right">
                        <DashboardMockup />
                    </div>
                </div>
            </div>
        </section>
    )
}
