import { useState, useEffect } from 'react'
import { Button, Card } from '@/components/ui'
import { Badge } from '@/components/ui'
import axios from 'axios'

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
        name: 'Starter',
        price_monthly: 29,
        price_yearly: 290,
        max_users: 10,
        features: ['Up to 10 employees', 'Employee Management', 'Leave Management', 'Attendance Tracking', 'Basic Reports', 'Email Support'],
        popular: false,
        cta: 'Get Started',
        color: '#10B981',
    },
    {
        id: 'pro',
        name: 'Pro',
        price_monthly: 79,
        price_yearly: 790,
        max_users: 50,
        features: ['Up to 50 employees', 'Everything in Starter', 'Expense Management', 'Salary & Payroll', 'Project Management', 'Recruitment Module', 'Custom Roles & RBAC', 'Priority Support'],
        popular: true,
        cta: 'Start Free Trial',
        color: '#059669',
    },
    {
        id: 'enterprise',
        name: 'Enterprise',
        price_monthly: 199,
        price_yearly: 1990,
        max_users: null,
        features: ['Unlimited employees', 'Everything in Pro', 'Custom Subdomain', 'Dedicated Database', 'Advanced Analytics', 'API Access', 'SLA Guarantee', 'Dedicated Account Manager'],
        popular: false,
        cta: 'Contact Sales',
        color: '#06B6D4',
    },
]

export function PricingSection() {
    const [billing, setBilling] = useState<'monthly' | 'yearly'>('monthly')
    const [plans, setPlans] = useState<Plan[]>(FALLBACK_PLANS)
    const [loading, setLoading] = useState(false)

    useEffect(() => {
        const base = import.meta.env.VITE_API_URL
        if (!base) return
        setLoading(true)
        axios
            .get(`${base}/public/plans`)
            .then((res) => {
                if (res.data?.plans?.length) setPlans(res.data.plans)
            })
            .catch(() => {/* keep fallback */ })
            .finally(() => setLoading(false))
    }, [])

    return (
        <section className="py-24 bg-[#0D0F14]" id="pricing">
            <div className="max-w-6xl mx-auto px-4">
                <div className="text-center mb-16">
                    <span className="inline-block px-3 py-1 rounded-full bg-[#4CAF50]/20 text-[#4CAF50] text-xs font-medium mb-4">
                        Simple pricing
                    </span>
                    <h2 className="text-3xl sm:text-4xl font-bold tracking-tight mb-4 text-white">
                        Plans that grow with you
                    </h2>
                    <p className="text-lg text-[#9EA3B5] max-w-2xl mx-auto mb-8">
                        No hidden fees. Cancel anytime. Every plan includes an isolated database
                        and your own subdomain.
                    </p>

                    <div className="inline-flex bg-[#1A1D27] border border-[#2A2D3A] rounded-lg p-1">
                        <button
                            className={`px-6 py-2 rounded-md text-sm font-medium transition-all ${billing === 'monthly'
                                ? 'bg-[#1E2130] text-white shadow-sm'
                                : 'text-[#9EA3B5] hover:text-white'
                                }`}
                            onClick={() => setBilling('monthly')}
                        >
                            Monthly
                        </button>
                        <button
                            className={`px-6 py-2 rounded-md text-sm font-medium transition-all ${billing === 'yearly'
                                ? 'bg-[#1E2130] text-white shadow-sm'
                                : 'text-[#9EA3B5] hover:text-white'
                                }`}
                            onClick={() => setBilling('yearly')}
                        >
                            Yearly
                            <span className="ml-2 px-2 py-0.5 text-[10px] font-bold rounded-full bg-[#4CAF50]/30 text-[#4CAF50]">
                                Save 17%
                            </span>
                        </button>
                    </div>
                </div>

                <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-8 max-w-6xl mx-auto">
                    {plans.map((plan) => (
                        <Card.Root key={plan.id} hover={plan.popular}>
                            <Card.Body className="pt-6">
                                <div className="flex items-center gap-2 mb-2">
                                    <div className="w-3 h-3 rounded-full" style={{ background: plan.color }} />
                                    <span className="text-base font-semibold text-white">{plan.name}</span>
                                </div>
                                <p className="text-sm text-[#9EA3B5] mb-6">Perfect for growing teams.</p>

                                <div className="flex items-end mb-6">
                                    <span className="text-lg font-medium text-[#5A5F73]">$</span>
                                    <span className="text-4xl font-extrabold text-white">
                                        {billing === 'monthly'
                                            ? plan.price_monthly
                                            : Math.round((plan.price_yearly || plan.price_monthly * 10) / 12)}
                                    </span>
                                    <span className="text-[#5A5F73] mb-1">/ mo</span>
                                </div>
                                {billing === 'yearly' && (
                                    <p className="text-xs text-[#5A5F73] mb-6">
                                        Billed ${plan.price_yearly || plan.price_monthly * 10} / year
                                    </p>
                                )}

                                <div className="h-px bg-[#2A2D3A] mb-6" />

                                <ul className="space-y-3 mb-8">
                                    {plan.features.map((f) => (
                                        <li key={f} className="flex items-start gap-2 text-sm text-[#9EA3B5]">
                                            <span className="w-5 h-5 rounded-full flex items-center justify-center flex-shrink-0 mt-0.5" style={{ background: `${plan.color}22` }}>
                                                <svg width="10" height="10" viewBox="0 0 24 24" fill="none" stroke={plan.color} strokeWidth="3">
                                                    <path d="M20 6L9 17l-5-5" />
                                                </svg>
                                            </span>
                                            {f}
                                        </li>
                                    ))}
                                </ul>

                                <Button
                                    variant={plan.popular ? 'primary' : 'secondary'}
                                    className="w-full justify-center"
                                    style={plan.popular ? {} : { borderColor: plan.color, color: plan.color }}
                                >
                                    {plan.cta}
                                </Button>
                            </Card.Body>
                        </Card.Root>
                    ))}
                </div>

                <p className="text-center text-xs text-[#5A5F73] mt-10 max-w-lg mx-auto">
                    All plans include a 14-day free trial · No credit card required ·
                    Every workspace has an isolated database
                </p>
            </div>
        </section>
    )
}

