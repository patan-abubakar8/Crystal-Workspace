import { Sparkles } from 'lucide-react'

export function Footer() {
    return (
        <footer className="bg-white border-t border-slate-200/80 py-14">
            <div className="max-w-6xl mx-auto px-4 sm:px-6">
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-8 mb-10">
                    {/* Brand */}
                    <div>
                        <div className="flex items-center gap-2.5 font-semibold text-base mb-4 text-[#111827]">
                            <span className="w-7 h-7 rounded-lg bg-[#22C55E] text-white flex items-center justify-center">
                                <Sparkles className="size-3.5" />
                            </span>
                            <span>Crystal Workspace</span>
                        </div>
                        <p className="text-xs text-[#4B5563] leading-relaxed mb-4">
                            A complete productive workspace for modern organizations. Your data, your domain, your control.
                        </p>
                        <div className="flex gap-2">
                            <span className="text-[12px] font-medium px-2.5 py-1 rounded-full bg-[#DCFCE7] text-[#15803D]">
                                SOC 2 Ready
                            </span>
                            <span className="text-[12px] font-medium px-2.5 py-1 rounded-full bg-[#E0F2FE] text-[#0369A1]">
                                GDPR Compliant
                            </span>
                        </div>
                    </div>

                    {/* Product */}
                    <div>
                        <h4 className="text-xs font-semibold mb-4 uppercase tracking-wider text-[#111827]">
                            Product
                        </h4>
                        <ul className="space-y-2.5 text-xs text-[#4B5563]">
                            <li><a href="#features" className="hover:text-[#111827] transition-colors">Features</a></li>
                            <li><a href="#pricing" className="hover:text-[#111827] transition-colors">Pricing</a></li>
                            <li><a href="/register" className="hover:text-[#111827] transition-colors">Get Started</a></li>
                            <li><a href="/contact" className="hover:text-[#111827] transition-colors">Book a Demo</a></li>
                        </ul>
                    </div>

                    {/* Modules */}
                    <div>
                        <h4 className="text-xs font-semibold mb-4 uppercase tracking-wider text-[#111827]">
                            Modules
                        </h4>
                        <ul className="space-y-2.5 text-xs text-[#4B5563]">
                            <li>Project Management</li>
                            <li>Employee Management</li>
                            <li>Leave Management</li>
                            <li>Expense Management</li>
                            <li>Salary &amp; Payroll</li>
                        </ul>
                    </div>

                    {/* Company */}
                    <div>
                        <h4 className="text-xs font-semibold mb-4 uppercase tracking-wider text-[#111827]">
                            Company
                        </h4>
                        <ul className="space-y-2.5 text-xs text-[#4B5563]">
                            <li><a href="/contact" className="hover:text-[#111827] transition-colors">Contact</a></li>
                            <li><a href="/privacy" className="hover:text-[#111827] transition-colors">Privacy Policy</a></li>
                            <li><a href="/terms" className="hover:text-[#111827] transition-colors">Terms of Service</a></li>
                        </ul>
                    </div>
                </div>

                <div className="border-t border-slate-100 pt-8 flex flex-col md:flex-row justify-between items-center gap-4 text-xs text-[#6B7280]">
                    <p>&copy; {new Date().getFullYear()} Crystal Workspace. All rights reserved.</p>
                    <p>Built with isolated databases &mdash; your data never touches another tenant.</p>
                </div>
            </div>
        </footer>
    )
}
