import {
    BarChart3,
    Briefcase,
    CalendarCheck,
    CreditCard,
    FolderKanban,
    Globe,
    Layers,
    Lock,
    Receipt,
    Shield,
    ShieldCheck,
    TrendingUp,
    Users,
    Zap,
} from 'lucide-react'

const FEATURES = [
    {
        icon: FolderKanban,
        color: 'text-[#16A34A]',
        bg: 'bg-[#DCFCE7]',
        title: 'Project Management',
        desc: 'Gantt charts, Kanban boards, task assignments, and team tracking — all in one workspace.',
        features: ['Gantt & Kanban views', 'Task dependencies', 'Workload view', 'Real-time updates'],
    },
    {
        icon: Users,
        color: 'text-[#0284C7]',
        bg: 'bg-[#E0F2FE]',
        title: 'Employee Management',
        desc: 'Complete employee lifecycle from onboarding to offboarding, with profiles, documents, and org charts.',
        features: ['Employee profiles', 'Document storage', 'Org chart', 'Role assignment'],
    },
    {
        icon: CalendarCheck,
        color: 'text-[#0D9488]',
        bg: 'bg-[#CCFBF1]',
        title: 'Leave Management',
        desc: 'Configurable leave types, accrual policies, multi-level approval workflows, and balance tracking.',
        features: ['Custom leave types', 'Accrual policies', 'Approval workflows', 'Balance tracking'],
    },
    {
        icon: Receipt,
        color: 'text-[#D97706]',
        bg: 'bg-[#FEF3C7]',
        title: 'Expense Management',
        desc: 'Submit, review, and approve expenses with category management and auto-generated reports.',
        features: ['Expense claims', 'Category rules', 'Manager approvals', 'PDF reports'],
    },
    {
        icon: CreditCard,
        color: 'text-[#16A34A]',
        bg: 'bg-[#DCFCE7]',
        title: 'Salary Management',
        desc: 'Build salary structures, run payroll, and generate payslips with one click for your entire org.',
        features: ['Salary structures', 'Payroll runs', 'Payslip generation', 'Tax calculations'],
    },
    {
        icon: ShieldCheck,
        color: 'text-[#7C3AED]',
        bg: 'bg-[#EDE9FE]',
        title: 'Dynamic Role Creation',
        desc: 'Build fully custom RBAC — create any role with granular permission control, no code needed.',
        features: ['Unlimited roles', 'Granular permissions', 'Role inheritance', 'Per-module access'],
    },
]

const TRUST_FEATURES = [
    {
        icon: Shield,
        title: 'Isolated Database Per Tenant',
        desc: 'Each organization gets a completely separate PostgreSQL database. Zero shared tables, zero data leakage.',
        color: 'text-[#16A34A]',
        bg: 'bg-[#DCFCE7]',
    },
    {
        icon: Lock,
        title: 'Data Privacy First',
        desc: "Your data never touches another company's workspace. Encrypted at rest and in transit.",
        color: 'text-[#0284C7]',
        bg: 'bg-[#E0F2FE]',
    },
    {
        icon: Globe,
        title: 'Custom Subdomain',
        desc: 'Your workspace lives at yourcompany.crystal.com — a branded URL that feels like your own product.',
        color: 'text-[#7C3AED]',
        bg: 'bg-[#EDE9FE]',
    },
]

const HEATMAP_ROWS = [
    [1, 2, 3, 2, 1, 1, 2],
    [2, 3, 3, 2, 2, 1, 1],
    [1, 2, 2, 3, 3, 2, 1],
]

const INTEGRATIONS = [
    { name: 'Slack', color: 'text-[#16A34A]', bg: 'bg-[#DCFCE7]', icon: Zap },
    { name: 'Projects', color: 'text-[#0284C7]', bg: 'bg-[#E0F2FE]', icon: FolderKanban },
    { name: 'HRIS', color: 'text-[#D97706]', bg: 'bg-[#FEF3C7]', icon: Users },
    { name: 'Payroll', color: 'text-[#7C3AED]', bg: 'bg-[#EDE9FE]', icon: CreditCard },
    { name: 'Attendance', color: 'text-[#0D9488]', bg: 'bg-[#CCFBF1]', icon: CalendarCheck },
    { name: 'Analytics', color: 'text-[#E11D48]', bg: 'bg-[#FFE4E6]', icon: BarChart3 },
    { name: 'Recruitment', color: 'text-[#2563EB]', bg: 'bg-[#DBEAFE]', icon: Briefcase },
    { name: 'Expenses', color: 'text-[#16A34A]', bg: 'bg-[#DCFCE7]', icon: Receipt },
    { name: 'RBAC', color: 'text-[#7C3AED]', bg: 'bg-[#EDE9FE]', icon: ShieldCheck },
    { name: 'Layers', color: 'text-[#0284C7]', bg: 'bg-[#E0F2FE]', icon: Layers },
]

export function FeaturesSection() {
    return (
        <section className="bg-white relative overflow-hidden" id="features">
            {/* Global section-wide gradient orbs (behind all content) */}
            <div className="absolute inset-0 pointer-events-none overflow-hidden">
                <div className="absolute top-0 -left-32 w-[560px] h-[560px] rounded-full blur-3xl opacity-45"
                    style={{ background: 'radial-gradient(circle, #DCFCE7 0%, rgba(220,252,231,0) 65%)' }} />
                <div className="absolute top-0 right-0 w-[480px] h-[480px] rounded-full blur-3xl opacity-40"
                    style={{ background: 'radial-gradient(circle, #BAE6FD 0%, rgba(186,230,253,0) 65%)' }} />
                <div className="absolute top-[25%] left-1/2 -translate-x-1/2 w-[640px] h-[400px] rounded-full blur-3xl opacity-35"
                    style={{ background: 'radial-gradient(ellipse, #EDE9FE 0%, rgba(237,233,254,0) 65%)' }} />
                <div className="absolute top-[55%] -left-16 w-[440px] h-[440px] rounded-full blur-3xl opacity-38"
                    style={{ background: 'radial-gradient(circle, #CCFBF1 0%, rgba(204,251,241,0) 65%)' }} />
                <div className="absolute top-[55%] -right-16 w-[440px] h-[440px] rounded-full blur-3xl opacity-35"
                    style={{ background: 'radial-gradient(circle, #FEF3C7 0%, rgba(254,243,199,0) 65%)' }} />
                <div className="absolute bottom-[15%] left-1/3 w-[500px] h-[500px] rounded-full blur-3xl opacity-30"
                    style={{ background: 'radial-gradient(circle, #FCE7F3 0%, rgba(252,231,243,0) 65%)' }} />
                <div className="absolute bottom-0 right-1/4 w-[400px] h-[400px] rounded-full blur-3xl opacity-38"
                    style={{ background: 'radial-gradient(circle, #DBEAFE 0%, rgba(219,234,254,0) 65%)' }} />
            </div>

            {/* 1. Impact & Activity Heatmap Split Section */}
            <div className="relative z-10 max-w-6xl mx-auto px-4 sm:px-6 py-20 lg:py-24">
                <div className="grid grid-cols-1 lg:grid-cols-12 gap-12 items-center">
                    {/* Left Copy & Metrics */}
                    <div className="lg:col-span-5">
                        <p className="text-[13px] font-semibold uppercase tracking-wider text-[#16A34A] mb-3">
                            #Impact
                        </p>
                        <h2 className="text-3xl sm:text-4xl font-semibold text-[#111827] tracking-tight leading-tight">
                            How Crystal Has Helped Thousands Improve
                        </h2>
                        <p className="mt-4 text-[16px] sm:text-[18px] text-[#4B5563] leading-relaxed">
                            Join the global community of modern teams who have unified attendance, payroll, and project delivery into one calm workspace.
                        </p>

                        <div className="mt-8 grid grid-cols-2 gap-6 pt-6 border-t border-slate-100">
                            <div>
                                <p className="text-3xl font-bold text-[#111827] tracking-tight">2,000+</p>
                                <p className="text-[14px] text-[#6B7280] mt-1">Monthly Organizations</p>
                            </div>
                            <div>
                                <p className="text-3xl font-bold text-[#111827] tracking-tight">99.9%</p>
                                <p className="text-[14px] text-[#6B7280] mt-1">Attendance Accuracy</p>
                            </div>
                        </div>
                    </div>

                    {/* Right Soft Card with White Heatmap Widget */}
                    <div className="lg:col-span-7">
                        <div className="bg-[#F8FAFC] border border-slate-200/70 rounded-3xl p-6 sm:p-10">
                            <div className="bg-white border border-slate-200/80 rounded-2xl p-6 shadow-[0_8px_30px_rgba(15,23,42,0.04)]">
                                <div className="flex items-center justify-between mb-6">
                                    <div>
                                        <h3 className="text-[18px] font-semibold text-[#111827]">Team Attendance Consistency</h3>
                                        <p className="text-[14px] text-[#6B7280] mt-0.5">Quarterly presence snapshot</p>
                                    </div>
                                    <span className="px-3 py-1 rounded-full bg-[#F8FAFC] border border-slate-200 text-[14px] font-medium text-[#4B5563]">
                                        This Year
                                    </span>
                                </div>

                                <div className="space-y-3">
                                    {HEATMAP_ROWS.map((row, rIdx) => (
                                        <div key={rIdx} className="flex items-center justify-between gap-2">
                                            <div className="grid grid-cols-7 gap-2.5 flex-1">
                                                {row.map((level, cIdx) => {
                                                    const bg =
                                                        level === 3
                                                            ? 'bg-[#86EFAC]'
                                                            : level === 2
                                                                ? 'bg-[#DCFCE7]'
                                                                : 'bg-[#E0F2FE]'
                                                    return (
                                                        <div
                                                            key={cIdx}
                                                            className={`aspect-square rounded-full ${bg} transition-transform hover:scale-105`}
                                                        />
                                                    )
                                                })}
                                            </div>
                                            <span className="text-[13px] font-medium text-[#94A3B8] w-8 text-right">
                                                {['Jan', 'Feb', 'Mar'][rIdx]}
                                            </span>
                                        </div>
                                    ))}
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            {/* 2. Unlock the Power of Crystal (2-Column Bento + 6-Module Grid) */}
            <div className="relative z-10 max-w-6xl mx-auto px-4 sm:px-6 py-20 lg:py-24">
                <div className="text-center max-w-2xl mx-auto mb-14">
                    <p className="text-[13px] font-semibold uppercase tracking-wider text-[#16A34A] mb-3">
                        #Powerful Features
                    </p>
                    <h2 className="text-3xl sm:text-4xl font-semibold text-[#111827] tracking-tight">
                        Unlock the Power of Crystal
                    </h2>
                    <p className="mt-4 text-[16px] sm:text-[18px] text-[#4B5563] leading-relaxed">
                        Purpose-built modules that actually talk to each other — from daily check-ins to monthly payroll runs.
                    </p>
                </div>

                {/* Top 2 Large Bento Showcase Cards */}
                <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 mb-10">
                    {/* Bento Card 1: Goal & Task Tracking */}
                    <div className="bg-[#F8FAFC] border border-slate-200/70 rounded-3xl p-6 sm:p-8 flex flex-col">
                        <p className="text-[12px] font-semibold uppercase tracking-wider text-[#16A34A] mb-2">
                            #Sprint &amp; Goals
                        </p>
                        <h3 className="text-xl font-semibold text-[#111827]">
                            Project &amp; Task Tracking
                        </h3>
                        <p className="mt-2 text-sm text-[#4B5563] leading-relaxed mb-6">
                            Keep every department aligned with real-time Kanban boards, timelines, and automated progress tracking.
                        </p>

                        <div className="mt-auto bg-white border border-slate-200/80 rounded-2xl p-5 shadow-[0_6px_24px_rgba(15,23,42,0.04)]">
                            <div className="flex items-center justify-between mb-3">
                                <span className="text-xs font-medium text-[#6B7280]">Q4 Delivery Target</span>
                                <span className="px-2.5 py-0.5 rounded-full bg-[#DCFCE7] text-[#15803D] text-[12px] font-semibold">
                                    On Track
                                </span>
                            </div>
                            <p className="text-2xl font-bold text-[#111827] tracking-tight">84.8% Complete</p>
                            <div className="mt-3 h-2.5 w-full rounded-full bg-[#F1F5F9] overflow-hidden">
                                <div className="h-full w-[85%] rounded-full bg-[#22C55E]" />
                            </div>
                        </div>
                    </div>

                    {/* Bento Card 2: Workforce Analytics */}
                    <div className="bg-[#F8FAFC] border border-slate-200/70 rounded-3xl p-6 sm:p-8 flex flex-col">
                        <p className="text-[12px] font-semibold uppercase tracking-wider text-[#0284C7] mb-2">
                            #Key Metrics
                        </p>
                        <h3 className="text-xl font-semibold text-[#111827]">
                            Advanced Workforce Analytics
                        </h3>
                        <p className="mt-2 text-sm text-[#4B5563] leading-relaxed mb-6">
                            Leverage real-time insights on worked hours, leave balances, and payroll trends for smarter decisions.
                        </p>

                        <div className="mt-auto bg-white border border-slate-200/80 rounded-2xl p-5 shadow-[0_6px_24px_rgba(15,23,42,0.04)]">
                            <div className="flex items-center justify-between mb-4">
                                <span className="text-xs font-medium text-[#6B7280]">Monthly Payroll &amp; Hours</span>
                                <span className="inline-flex items-center gap-1 text-xs font-semibold text-[#0284C7]">
                                    <TrendingUp className="size-3.5" /> +12.4%
                                </span>
                            </div>
                            <div className="flex items-end gap-2 h-16">
                                {[35, 52, 46, 68, 60, 82, 92].map((h, i) => (
                                    <div key={i} className="flex-1 bg-[#E0F2FE] rounded-t-md relative overflow-hidden h-full flex items-end">
                                        <div
                                            className="w-full rounded-t-md bg-[#38BDF8]"
                                            style={{ height: `${h}%` }}
                                        />
                                    </div>
                                ))}
                            </div>
                        </div>
                    </div>
                </div>

                {/* 6 Core Modules Grid */}
                <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
                    {FEATURES.map((f) => (
                        <div
                            key={f.title}
                            className="group flex flex-col bg-white border border-slate-200/80 rounded-2xl p-6 hover:shadow-[0_12px_32px_rgba(15,23,42,0.06)] hover:-translate-y-0.5 hover:border-slate-300 transition-all duration-200"
                        >
                            <div className="flex items-center gap-3 mb-3">
                                <div className={`w-10 h-10 shrink-0 rounded-xl ${f.bg} ${f.color} flex items-center justify-center`}>
                                    <f.icon className="size-5" />
                                </div>
                                <h3 className="text-base font-semibold tracking-tight text-[#111827]">
                                    {f.title}
                                </h3>
                            </div>

                            <p className="text-sm text-[#4B5563] leading-relaxed mb-5">
                                {f.desc}
                            </p>

                            <div className="mt-auto pt-4 border-t border-slate-100 flex flex-wrap gap-1.5">
                                {f.features.map((feature) => (
                                    <span
                                        key={feature}
                                        className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-[12px] font-medium bg-[#F8FAFC] text-[#4B5563] border border-slate-200/70"
                                    >
                                        <span className={`w-1.5 h-1.5 rounded-full bg-current shrink-0 ${f.color}`} />
                                        {feature}
                                    </span>
                                ))}
                            </div>
                        </div>
                    ))}
                </div>
            </div>

            {/* 3. Seamless Connections / Modules Icon Grid */}
            <div className="relative z-10 py-20 lg:py-24 overflow-hidden">
                <div className="absolute inset-0 pointer-events-none">
                    {/* Left mint orb */}
                    <div
                        className="absolute top-1/2 -translate-y-1/2 -left-16 w-[480px] h-[480px] rounded-full blur-3xl opacity-50"
                        style={{ background: 'radial-gradient(circle, #DCFCE7 0%, rgba(220,252,231,0) 65%)' }}
                    />
                    {/* Center lavender orb */}
                    <div
                        className="absolute top-0 left-1/2 -translate-x-1/2 w-[500px] h-[500px] rounded-full blur-3xl opacity-40"
                        style={{ background: 'radial-gradient(circle, #EDE9FE 0%, rgba(237,233,254,0) 65%)' }}
                    />
                    {/* Right sky orb */}
                    <div
                        className="absolute top-1/2 -translate-y-1/2 -right-16 w-[480px] h-[480px] rounded-full blur-3xl opacity-50"
                        style={{ background: 'radial-gradient(circle, #E0F2FE 0%, rgba(224,242,254,0) 65%)' }}
                    />
                    {/* Bottom teal orb */}
                    <div
                        className="absolute bottom-0 left-1/3 w-[380px] h-[380px] rounded-full blur-3xl opacity-38"
                        style={{ background: 'radial-gradient(circle, #CCFBF1 0%, rgba(204,251,241,0) 65%)' }}
                    />
                    {/* Bottom-right amber orb */}
                    <div
                        className="absolute bottom-0 right-1/4 w-[320px] h-[320px] rounded-full blur-3xl opacity-30"
                        style={{ background: 'radial-gradient(circle, #FEF3C7 0%, rgba(254,243,199,0) 65%)' }}
                    />
                </div>

                <div className="max-w-5xl mx-auto px-4 sm:px-6 relative z-10 text-center">
                    <p className="text-[12px] font-semibold uppercase tracking-wider text-[#16A34A] mb-3">
                        #Integrations
                    </p>
                    <h2 className="text-3xl sm:text-4xl font-semibold text-[#111827] tracking-tight">
                        Seamless Connections Across Your Workflow
                    </h2>
                    <p className="mt-4 text-sm sm:text-base text-[#4B5563] max-w-xl mx-auto leading-relaxed">
                        Every module shares one unified tenant identity — no brittle webhooks or manual CSV imports.
                    </p>

                    <div className="mt-12 grid grid-cols-5 gap-4 sm:gap-5 max-w-2xl mx-auto">
                        {INTEGRATIONS.map((item) => (
                            <div
                                key={item.name}
                                title={item.name}
                                className="aspect-square bg-white border border-slate-200/80 rounded-2xl shadow-[0_6px_20px_rgba(15,23,42,0.04)] flex flex-col items-center justify-center gap-1.5 hover:-translate-y-1 transition-transform duration-200"
                            >
                                <span className={`w-10 h-10 rounded-xl ${item.bg} ${item.color} flex items-center justify-center`}>
                                    <item.icon className="size-5" />
                                </span>
                                <span className="hidden sm:block text-[12px] font-medium text-[#4B5563]">
                                    {item.name}
                                </span>
                            </div>
                        ))}
                    </div>
                </div>
            </div>

            {/* 4. Trust & Architecture Strip */}
            <div className="relative z-10 max-w-6xl mx-auto px-4 sm:px-6 pb-20">
                <div className="bg-[#F8FAFC] border border-slate-200/80 rounded-3xl p-8 md:p-12">
                    <div className="text-center max-w-2xl mx-auto mb-10">
                        <p className="text-[12px] font-semibold uppercase tracking-wider text-[#16A34A] mb-2">
                            #Enterprise Security
                        </p>
                        <h3 className="text-2xl sm:text-3xl font-semibold text-[#111827] tracking-tight">
                            Built for Trust and Privacy
                        </h3>
                        <p className="mt-3 text-sm text-[#4B5563]">
                            Every tenant gets full database isolation — not just row-level security.
                        </p>
                    </div>

                    <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                        {TRUST_FEATURES.map((item) => (
                            <div
                                key={item.title}
                                className="bg-white border border-slate-200/80 rounded-2xl p-6 shadow-xs"
                            >
                                <span className={`w-10 h-10 rounded-xl ${item.bg} ${item.color} flex items-center justify-center mb-4`}>
                                    <item.icon className="size-5" />
                                </span>
                                <h4 className="text-base font-semibold text-[#111827] mb-2">{item.title}</h4>
                                <p className="text-sm text-[#4B5563] leading-relaxed">{item.desc}</p>
                            </div>
                        ))}
                    </div>
                </div>
            </div>
        </section>
    )
}
