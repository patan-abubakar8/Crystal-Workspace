import { useState, useEffect } from 'react'
import axios from 'axios'
import { ArrowUpRight, Check } from 'lucide-react'

interface Plan {
    id: string
    name: string
    price_monthly: number
    price_yearly: number
    max_users: number | null
    features: string[]
    popular: boolean
    cta: string
    color: string
}

const FALLBACK_PLANS: Plan[] = [
    {
        id: 'starter',
        name: 'Starter Plan',
        price_monthly: 29,
        price_yearly: 290,
        max_users: 10,
        features: [
            'Up to 10 employees',
            'Employee Management',
            'Leave Management',
            'Attendance Tracking',
            'Basic Reports',
            'Email Support',
        ],
        popular: false,
        cta: 'Select This Plan',
        color: '#22C55E',
    },
    {
        id: 'pro',
        name: 'Professional Plan',
        price_monthly: 79,
        price_yearly: 790,
        max_users: 50,
        features: [
            'Up to 50 employees',
            'Everything in Starter',
            'Expense Management',
            'Salary & Payroll',
            'Project Management',
            'Recruitment Module',
            'Custom Roles & RBAC',
            'Priority Support',
        ],
        popular: true,
        cta: 'Select This Plan',
        color: '#10B981',
    },
    {
        id: 'enterprise',
        name: 'Enterprise Plan',
        price_monthly: 199,
        price_yearly: 1990,
        max_users: null,
        features: [
            'Unlimited employees',
            'Everything in Pro',
            'Custom Subdomain',
            'Dedicated Database',
            'Advanced Analytics',
            'API Access',
            'SLA Guarantee',
            'Dedicated Account Manager',
        ],
        popular: false,
        cta: 'Contact Sales',
        color: '#0284C7',
    },
]

export function PricingSection() {
    const [billing, setBilling] = useState<'monthly' | 'yearly'>('monthly')
    const [plans, setPlans] = useState<Plan[]>(FALLBACK_PLANS)

    useEffect(() => {
        const base = import.meta.env.VITE_API_URL
        if (!base) return
        axios
            .get(`${base}/public/plans`)
            .then((res) => {
                if (res.data?.plans?.length) setPlans(res.data.plans)
            })
            .catch(() => {
                /* keep fallback */
            })
    }, [])

    return (
        <section className="relative py-20 lg:py-24 bg-white overflow-hidden" id="pricing">
            {/* Pricing gradient orbs */}
            <div className="absolute inset-0 pointer-events-none">
                <div className="absolute -top-24 -left-20 w-[520px] h-[520px] rounded-full blur-3xl opacity-45"
                    style={{ background: 'radial-gradient(circle, #DCFCE7 0%, rgba(220,252,231,0) 65%)' }} />
                <div className="absolute top-0 right-0 w-[460px] h-[460px] rounded-full blur-3xl opacity-40"
                    style={{ background: 'radial-gradient(circle, #DBEAFE 0%, rgba(219,234,254,0) 65%)' }} />
                <div className="absolute top-1/3 left-1/2 -translate-x-1/2 w-[600px] h-[400px] rounded-full blur-3xl opacity-30"
                    style={{ background: 'radial-gradient(ellipse, #EDE9FE 0%, rgba(237,233,254,0) 65%)' }} />
                <div className="absolute bottom-0 -left-16 w-[440px] h-[440px] rounded-full blur-3xl opacity-38"
                    style={{ background: 'radial-gradient(circle, #FEF3C7 0%, rgba(254,243,199,0) 65%)' }} />
                <div className="absolute bottom-0 right-0 w-[480px] h-[480px] rounded-full blur-3xl opacity-40"
                    style={{ background: 'radial-gradient(circle, #CCFBF1 0%, rgba(204,251,241,0) 65%)' }} />
            </div>

            <div className="relative z-10 max-w-6xl mx-auto px-4 sm:px-6">
                <div className="text-center max-w-2xl mx-auto mb-14">
                    <p className="text-[12px] font-semibold uppercase tracking-wider text-[#16A34A] mb-3">
                        #Pricing Plan
                    </p>
                    <h2 className="text-3xl sm:text-4xl font-semibold text-[#111827] tracking-tight">
                        Plans for Every Budget
                    </h2>
                    <p className="mt-4 text-sm sm:text-base text-[#4B5563] mb-8">
                        No hidden fees. Cancel anytime. Every plan includes an isolated database and your own custom subdomain.
                    </p>

                    {/* Billing Toggle */}
                    <div className="inline-flex bg-[#F8FAFC] border border-slate-200 rounded-full p-1">
                        <button
                            className={`px-5 py-2 rounded-full text-xs font-medium transition-all ${
                                billing === 'monthly'
                                    ? 'bg-[#111827] text-white shadow-xs'
                                    : 'text-[#4B5563] hover:text-[#111827]'
                            }`}
                            onClick={() => setBilling('monthly')}
                        >
                            Monthly
                        </button>
                        <button
                            className={`px-5 py-2 rounded-full text-xs font-medium transition-all flex items-center gap-2 ${
                                billing === 'yearly'
                                    ? 'bg-[#111827] text-white shadow-xs'
                                    : 'text-[#4B5563] hover:text-[#111827]'
                            }`}
                            onClick={() => setBilling('yearly')}
                        >
                            <span>Yearly</span>
                            <span
                                className={`px-2 py-0.5 text-[11px] font-semibold rounded-full ${
                                    billing === 'yearly'
                                        ? 'bg-[#22C55E] text-white'
                                        : 'bg-[#DCFCE7] text-[#15803D]'
                                }`}
                            >
                                Save 17%
                            </span>
                        </button>
                    </div>
                </div>

                <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-6 max-w-6xl mx-auto">
                    {plans.map((plan) => {
                        const displayPrice =
                            billing === 'monthly'
                                ? plan.price_monthly
                                : Math.round((plan.price_yearly || plan.price_monthly * 10) / 12)

                        return (
                            <div
                                key={plan.id}
                                className={`relative flex flex-col rounded-2xl p-7 transition-all duration-200 ${
                                    plan.popular
                                        ? 'bg-[#F8FAFC] border-2 border-[#111827] shadow-[0_16px_40px_rgba(15,23,42,0.08)]'
                                        : 'bg-white border border-slate-200/90 hover:border-slate-300 shadow-xs'
                                }`}
                            >
                                <div className="flex items-center justify-between mb-1">
                                    <h3 className="text-lg font-semibold text-[#111827]">{plan.name}</h3>
                                    {plan.popular && (
                                        <span className="px-2.5 py-0.5 rounded-full bg-[#DCFCE7] text-[#15803D] text-[12px] font-semibold">
                                            Popular
                                        </span>
                                    )}
                                </div>
                                <p className="text-xs text-[#6B7280] mb-6">
                                    {plan.max_users
                                        ? `Designed for teams up to ${plan.max_users} members.`
                                        : 'Built for scaling enterprise organizations.'}
                                </p>

                                <div className="flex items-baseline gap-1.5 mb-2">
                                    <span className="text-4xl font-bold text-[#111827] tracking-tight">
                                        ${displayPrice} USD
                                    </span>
                                    <span className="text-xs text-[#6B7280]">/ per month</span>
                                </div>
                                {billing === 'yearly' ? (
                                    <p className="text-xs text-[#16A34A] font-medium mb-6">
                                        Billed ${plan.price_yearly || plan.price_monthly * 10} / year
                                    </p>
                                ) : (
                                    <div className="mb-6" />
                                )}

                                <a
                                    href={plan.id === 'enterprise' ? '/contact' : '/register'}
                                    className="w-full inline-flex items-center justify-between pl-5 pr-2 py-2.5 bg-[#111827] text-white text-sm font-medium rounded-full hover:bg-[#1F2937] transition-colors mb-7"
                                >
                                    <span>{plan.cta}</span>
                                    <span className="w-7 h-7 rounded-full bg-white/15 flex items-center justify-center">
                                        <ArrowUpRight className="size-4" />
                                    </span>
                                </a>

                                <div className="h-px bg-slate-200/80 mb-6" />

                                <ul className="space-y-3 flex-1">
                                    {plan.features.map((feature) => (
                                        <li key={feature} className="flex items-start gap-2.5 text-sm text-[#4B5563]">
                                            <span className="w-5 h-5 rounded-full bg-[#DCFCE7] text-[#16A34A] flex items-center justify-center shrink-0 mt-0.5">
                                                <Check className="size-3 stroke-[2.5]" />
                                            </span>
                                            <span>{feature}</span>
                                        </li>
                                    ))}
                                </ul>
                            </div>
                        )
                    })}
                </div>
            </div>
        </section>
    )
}