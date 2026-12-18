import { Button } from '@/components/ui'
import { Shield, Lock, Globe } from 'lucide-react'

export function CTASection() {
    return (
        <section className="py-24 bg-[#0D0F14]">
            <div className="max-w-6xl mx-auto px-4">
                <div className="relative rounded-2xl bg-[#13161E] border border-[#2A2D3A] p-8 md:p-16 text-center overflow-hidden">
                    {/* Background glows */}
                    <div className="absolute top-0 left-0 w-96 h-96 rounded-full blur-3xl opacity-20 pointer-events-none" style={{ background: 'linear-gradient(135deg, #10B981, transparent)' }} />
                    <div className="absolute bottom-0 right-0 w-72 h-72 rounded-full blur-2xl opacity-20 pointer-events-none" style={{ background: 'linear-gradient(135deg, #059669, transparent)' }} />

                    <div className="relative z-10 max-w-2xl mx-auto">
                        <span className="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-[#10B981]/20 text-[#10B981] text-xs font-medium mb-6">
                            Start today
                        </span>
                        <h2 className="text-xs sm:text-xs font-bold tracking-tight mb-4 text-white">
                            Your workspace is one click away
                        </h2>
                        <p className="text-xs text-[#9EA3B5] mb-8">
                            Get your company set up on{' '}
                            <code className="text-[#10B981] font-mono bg-[#1A1D27] px-1.5 py-0.5 rounded">yourcompany.crystal.com</code>{' '}
                            in under 5 minutes. No IT department needed.
                        </p>

                        <div className="flex items-center justify-center gap-4 mb-6 flex-wrap">
                            <Button className="px-8 py-3 text-xs" asChild>
                                <a href="/register">Start Free Trial â€” No Card Needed</a>
                            </Button>
                            <Button variant="secondary" className="px-8 py-3 text-xs">
                                Talk to Sales
                            </Button>
                        </div>

                        <div className="flex items-center justify-center gap-4 text-xs text-[#5A5F73] flex-wrap">
                            <span className="flex items-center gap-1"><Shield className="size-3" /> 14-day free trial</span>
                            <span className="text-[#5A5F73]">Â·</span>
                            <span className="flex items-center gap-1"><Lock className="size-3" /> Isolated database</span>
                            <span className="text-[#5A5F73]">Â·</span>
                            <span className="flex items-center gap-1"><Globe className="size-3" /> Cancel anytime</span>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    )
}





