import { CheckCircle2, Clock, TrendingUp, Users } from 'lucide-react'

/**
 * Light-mode workspace showcase card inspired by the clean white device/card frame.
 */
export function DashboardMockup() {
    return (
        <div className="relative w-full max-w-[360px] mx-auto">
            <div className="bg-white border border-slate-200/90 rounded-[28px] p-5 shadow-[0_24px_60px_-12px_rgba(15,23,42,0.12)]">
                {/* Top Header */}
                <div className="flex items-center justify-between pb-4 border-b border-slate-100">
                    <div>
                        <p className="text-xs text-[#6B7280]">Welcome back,</p>
                        <p className="text-sm font-semibold text-[#111827]">Crystal Workspace</p>
                    </div>
                    <span className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[#DCFCE7] text-[#15803D] text-[11px] font-semibold">
                        <span className="w-1.5 h-1.5 rounded-full bg-[#22C55E]" />
                        Live Sync
                    </span>
                </div>

                {/* Primary Metric + Donut-like Progress Ring */}
                <div className="py-5 flex items-center justify-between gap-4">
                    <div>
                        <p className="text-[11px] font-medium text-[#6B7280] uppercase tracking-wider">Active Workforce</p>
                        <p className="text-3xl font-bold text-[#111827] tracking-tight mt-1">1,248</p>
                        <span className="inline-flex items-center gap-1 text-xs font-medium text-[#16A34A] mt-1">
                            <TrendingUp className="size-3.5" />
                            +14.2% this month
                        </span>
                    </div>

                    {/* Visual Ring */}
                    <div className="relative w-20 h-20 shrink-0 flex items-center justify-center">
                        <svg viewBox="0 0 36 36" className="w-full h-full -rotate-90">
                            <circle cx="18" cy="18" r="15" fill="none" stroke="#F1F5F9" strokeWidth="4" />
                            <circle
                                cx="18"
                                cy="18"
                                r="15"
                                fill="none"
                                stroke="#22C55E"
                                strokeWidth="4"
                                strokeDasharray="68 100"
                                strokeLinecap="round"
                            />
                            <circle
                                cx="18"
                                cy="18"
                                r="15"
                                fill="none"
                                stroke="#38BDF8"
                                strokeWidth="4"
                                strokeDasharray="18 100"
                                strokeDashoffset="-72"
                                strokeLinecap="round"
                            />
                        </svg>
                        <span className="absolute text-xs font-bold text-[#111827]">94%</span>
                    </div>
                </div>

                {/* Mini Modules Breakdown */}
                <div className="space-y-2.5">
                    {[
                        { label: 'Attendance Checked In', value: '96.4%', icon: CheckCircle2, color: 'text-[#16A34A]', bg: 'bg-[#DCFCE7]' },
                        { label: 'Active Sprint Tasks', value: '142 open', icon: Clock, color: 'text-[#0284C7]', bg: 'bg-[#E0F2FE]' },
                        { label: 'Departments Online', value: '18 teams', icon: Users, color: 'text-[#D97706]', bg: 'bg-[#FEF3C7]' },
                    ].map((row) => (
                        <div
                            key={row.label}
                            className="flex items-center justify-between p-2.5 rounded-xl bg-[#F8FAFC] border border-slate-100"
                        >
                            <div className="flex items-center gap-2.5">
                                <span className={`w-7 h-7 rounded-lg ${row.bg} ${row.color} flex items-center justify-center`}>
                                    <row.icon className="size-3.5" />
                                </span>
                                <span className="text-xs font-medium text-[#374151]">{row.label}</span>
                            </div>
                            <span className="text-xs font-semibold text-[#111827]">{row.value}</span>
                        </div>
                    ))}
                </div>

                {/* Bottom Action Strip */}
                <div className="mt-4 pt-3 border-t border-slate-100 flex items-center justify-between text-[11px] text-[#6B7280]">
                    <span>Isolated tenant DB</span>
                    <span className="font-medium text-[#111827]">99.99% uptime</span>
                </div>
            </div>
        </div>
    )
}
