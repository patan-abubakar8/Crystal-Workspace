import { Badge, Button, Card } from '@/components/ui'
import { Shield, Lock, Globe } from 'lucide-react'

const FEATURES = [
    {
        icon: 'â—©',
        color: 'text-[#10B981]',
        bg: 'bg-[#10B981]/10',
        badge: 'blue',
        badgeText: 'Core',
        title: 'Project Management',
        desc: 'Gantt charts, Kanban boards, task assignments, and team tracking â€” all in one workspace.',
        features: ['Gantt & Kanban views', 'Task dependencies', 'Team workload view', 'Real-time updates'],
    },
    {
        icon: 'â—ˆ',
        color: 'text-[#059669]',
        bg: 'bg-[#059669]/10',
        badge: 'purple',
        badgeText: 'Core',
        title: 'Employee Management',
        desc: 'Complete employee lifecycle from onboarding to offboarding, with profiles, documents, and org charts.',
        features: ['Employee profiles', 'Document storage', 'Organization chart', 'Role assignment'],
    },
    {
        icon: 'â—·',
        color: 'text-[#06B6D4]',
        bg: 'bg-[#06B6D4]/10',
        badge: 'cyan',
        badgeText: 'HR',
        title: 'Leave Management',
        desc: 'Configurable leave types, accrual policies, multi-level approval workflows, and balance tracking.',
        features: ['Custom leave types', 'Accrual policies', 'Approval workflows', 'Balance tracking'],
    },
    {
        icon: 'â—²',
        color: 'text-[#F5A623]',
        bg: 'bg-[#F5A623]/10',
        badge: 'yellow',
        badgeText: 'Finance',
        title: 'Expense Management',
        desc: 'Submit, review, and approve expenses with category management and auto-generated reports.',
        features: ['Expense submissions', 'Category rules', 'Manager approvals', 'PDF reports'],
    },
    {
        icon: 'â—¬',
        color: 'text-[#4CAF50]',
        bg: 'bg-[#4CAF50]/10',
        badge: 'green',
        badgeText: 'Finance',
        title: 'Salary Management',
        desc: 'Build salary structures, run payroll, and generate payslips with one-click for your entire org.',
        features: ['Salary structures', 'Payroll runs', 'Payslip generation', 'Tax calculations'],
    },
    {
        icon: 'â—‘',
        color: 'text-[#F97316]',
        bg: 'bg-[#F97316]/10',
        badge: 'orange',
        badgeText: 'Admin',
        title: 'Dynamic Role Creation',
        desc: 'Build fully custom RBAC â€” create any role with granular permission control, no code needed.',
        features: ['Unlimited custom roles', 'Granular permissions', 'Role inheritance', 'Per-module access'],
    },
]

const TRUST_FEATURES = [
    {
        icon: Shield,
        title: 'Isolated Database Per Tenant',
        desc: 'Each organization gets a completely separate PostgreSQL database. Zero shared tables, zero data leakage.',
        color: 'text-[#10B981]',
    },
    {
        icon: Lock,
        title: 'Data Privacy First',
        desc: 'Your data never touches another company\'s workspace. Encrypted at rest and in transit, bcrypt passwords.',
        color: 'text-[#059669]',
    },
    {
        icon: Globe,
        title: 'Custom Subdomain',
        desc: 'Your workspace lives at yourcompany.crystal.com â€” a branded URL that feels like your own product.',
        color: 'text-[#06B6D4]',
    },
]

export function FeaturesSection() {
    return (
        <section className="py-24 bg-white" id="features">
            <div className="max-w-6xl mx-auto px-4">
                {/* Heading */}
                <div className="text-center mb-16">
                    <h2 className="text-xs sm:text-xs font-bold tracking-tight mb-4 text-black">
                        Powerful Features
                    </h2>
                    <p className="text-xs text-black max-w-2xl mx-auto leading-relaxed py-4">
                        Crystal Workspace covers your entire employee lifecycle with purpose-built modules that actually talk to each other.
                    </p>
                </div>

                {/* Feature grid */}
                <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
                    {FEATURES.map((f) => (
                        <div
                            key={f.title}
                            className="group relative flex flex-col bg-white border border-slate-200/80 rounded-2xl p-6 shadow-xs hover:shadow-xl hover:-translate-y-1 hover:border-slate-300 transition-all duration-300"
                        >
                            {/* Header: Icon + Feature Name */}
                            <div className="flex items-center gap-2.5 pb-3.5 mb-3.5 border-b border-slate-100">
                                <div className={`w-8 h-8 shrink-0 rounded-lg ${f.bg} flex items-center justify-center ring-1 ring-inset ring-black/5 group-hover:scale-105 transition-transform duration-300`}>
                                    <span className={`text-xs leading-none ${f.color}`}>{f.icon}</span>
                                </div>
                                <h3 className="text-xs font-semibold tracking-tight text-slate-900">
                                    {f.title}
                                </h3>
                            </div>

                            {/* Description */}
                            <p className="text-xs text-slate-600 leading-relaxed mb-5">
                                {f.desc}
                            </p>

                            {/* Feature Pills */}
                            <div className="mt-auto pt-4 border-t border-slate-100 flex flex-wrap gap-2">
                                {f.features.map((feature) => (
                                    <span
                                        key={feature}
                                        className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-medium bg-slate-50 text-slate-700 border border-slate-200/80 group-hover:border-slate-300/80 transition-colors"
                                    >
                                        <span className={`w-1.5 h-1.5 rounded-full bg-current shrink-0 ${f.color}`} />
                                        {feature}
                                    </span>
                                ))}
                            </div>
                        </div>
                    ))}
                </div>

                {/* Trust section */}
                <div className="mt-20 bg-[#13161E] border border-[#2A2D3A] rounded-2xl p-8 md:p-12">
                    <div className="text-center mb-12">
                        <h2 className="text-xs sm:text-xs font-bold tracking-tight mb-4 text-black">
                            Built for trust and <span className="gradient-text">privacy</span>
                        </h2>
                        <p className="text-xs text-[#9EA3B5] max-w-2xl mx-auto">
                            We went further than most SaaS tools. Every tenant gets full isolation
                            â€” not just row-level security.
                        </p>
                    </div>

                    <div className="grid md:grid-cols-3 gap-8">
                        {TRUST_FEATURES.map((t) => (
                            <div key={t.title} className="bg-[#1A1D27] border border-[#2A2D3A] rounded-xl p-6 hover:bg-[#1E2130] transition-colors">
                                <div className={`w-14 h-14 rounded-xl bg-[#1E2130] flex items-center justify-center mb-4`}>
                                    <t.icon className={`w-7 h-7 ${t.color}`} />
                                </div>
                                <h3 className="text-xs font-semibold mb-2 text-black">{t.title}</h3>
                                <p className="text-xs text-[#9EA3B5] leading-relaxed">{t.desc}</p>
                            </div>
                        ))}
                    </div>
                </div>
            </div>
        </section>
    )
}





