import { Badge, Button, Card } from '@/components/ui'
import { Shield, Lock, Globe } from 'lucide-react'

const FEATURES = [
    {
        icon: '◩',
        color: 'text-[#10B981]',
        bg: 'bg-[#10B981]/10',
        badge: 'blue',
        badgeText: 'Core',
        title: 'Project Management',
        desc: 'Gantt charts, Kanban boards, task assignments, and team tracking — all in one workspace.',
        features: ['Gantt & Kanban views', 'Task dependencies', 'Team workload view', 'Real-time updates'],
    },
    {
        icon: '◈',
        color: 'text-[#059669]',
        bg: 'bg-[#059669]/10',
        badge: 'purple',
        badgeText: 'Core',
        title: 'Employee Management',
        desc: 'Complete employee lifecycle from onboarding to offboarding, with profiles, documents, and org charts.',
        features: ['Employee profiles', 'Document storage', 'Organization chart', 'Role assignment'],
    },
    {
        icon: '◷',
        color: 'text-[#06B6D4]',
        bg: 'bg-[#06B6D4]/10',
        badge: 'cyan',
        badgeText: 'HR',
        title: 'Leave Management',
        desc: 'Configurable leave types, accrual policies, multi-level approval workflows, and balance tracking.',
        features: ['Custom leave types', 'Accrual policies', 'Approval workflows', 'Balance tracking'],
    },
    {
        icon: '◲',
        color: 'text-[#F5A623]',
        bg: 'bg-[#F5A623]/10',
        badge: 'yellow',
        badgeText: 'Finance',
        title: 'Expense Management',
        desc: 'Submit, review, and approve expenses with category management and auto-generated reports.',
        features: ['Expense submissions', 'Category rules', 'Manager approvals', 'PDF reports'],
    },
    {
        icon: '◬',
        color: 'text-[#4CAF50]',
        bg: 'bg-[#4CAF50]/10',
        badge: 'green',
        badgeText: 'Finance',
        title: 'Salary Management',
        desc: 'Build salary structures, run payroll, and generate payslips with one-click for your entire org.',
        features: ['Salary structures', 'Payroll runs', 'Payslip generation', 'Tax calculations'],
    },
    {
        icon: '◑',
        color: 'text-[#F97316]',
        bg: 'bg-[#F97316]/10',
        badge: 'orange',
        badgeText: 'Admin',
        title: 'Dynamic Role Creation',
        desc: 'Build fully custom RBAC — create any role with granular permission control, no code needed.',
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
        desc: 'Your workspace lives at yourcompany.crystal.com — a branded URL that feels like your own product.',
        color: 'text-[#06B6D4]',
    },
]

export function FeaturesSection() {
    return (
        <section className="py-24 bg-white" id="features">
            <div className="max-w-6xl mx-auto px-4">
                {/* Heading */}
                <div className="text-center mb-16">
                    <h2 className="text-3xl sm:text-4xl font-bold tracking-tight mb-4 text-black">
                        Powerful Features
                    </h2>
                    <p className="text-lg text-black max-w-2xl mx-auto leading-relaxed py-4">
                        Crystal Workspace covers your entire employee lifecycle with purpose-built modules that actually talk to each other.
                    </p>
                </div>

                {/* Feature grid */}
                <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
                    {FEATURES.map((f) => (
                        <div key={f.title} className="bg-white border border-gray-150 rounded-lg p-6 hover:border-gray-300 hover:shadow-md transition-all duration-300">
                            <div className="mb-4">
                                <div className={`w-10 h-10 rounded-lg ${f.bg} flex items-center justify-center`}>
                                    <span className={`text-xl ${f.color}`}>{f.icon}</span>
                                </div>
                            </div>
                            <h3 className="text-base font-semibold mb-2 text-black">{f.title}</h3>
                            <p className="text-sm text-[#9EA3B5] mb-4">{f.desc}</p>
                            <ul className="space-y-2.5">
                                {f.features.map((feature) => (
                                    <li key={feature} className="flex items-center gap-2 text-sm text-[#9EA3B5]">
                                        <svg width="4" height="4" viewBox="0 0 4 4" fill="currentColor" className="flex-shrink-0">
                                            <circle cx="2" cy="2" r="2" />
                                        </svg>
                                        {feature}
                                    </li>
                                ))}
                            </ul>
                        </div>
                    ))}
                </div>

                {/* Trust section */}
                <div className="mt-20 bg-[#13161E] border border-[#2A2D3A] rounded-2xl p-8 md:p-12">
                    <div className="text-center mb-12">
                        <h2 className="text-3xl sm:text-4xl font-bold tracking-tight mb-4 text-black">
                            Built for trust and <span className="gradient-text">privacy</span>
                        </h2>
                        <p className="text-lg text-[#9EA3B5] max-w-2xl mx-auto">
                            We went further than most SaaS tools. Every tenant gets full isolation
                            — not just row-level security.
                        </p>
                    </div>

                    <div className="grid md:grid-cols-3 gap-8">
                        {TRUST_FEATURES.map((t) => (
                            <div key={t.title} className="bg-[#1A1D27] border border-[#2A2D3A] rounded-xl p-6 hover:bg-[#1E2130] transition-colors">
                                <div className={`w-14 h-14 rounded-xl bg-[#1E2130] flex items-center justify-center mb-4`}>
                                    <t.icon className={`w-7 h-7 ${t.color}`} />
                                </div>
                                <h3 className="text-base font-semibold mb-2 text-black">{t.title}</h3>
                                <p className="text-sm text-[#9EA3B5] leading-relaxed">{t.desc}</p>
                            </div>
                        ))}
                    </div>
                </div>
            </div>
        </section>
    )
}

