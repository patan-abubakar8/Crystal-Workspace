export function Footer() {
    return (
        <footer className="bg-[#13161E] border-t border-[#2A2D3A] py-12">
            <div className="max-w-6xl mx-auto px-4">
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-8 mb-8">
                    {/* Brand */}
                    <div>
                        <div className="flex items-center gap-2 font-bold text-xs mb-4 text-white">
                            <span className="text-xs gradient-text">â—ˆ</span>
                            Crystal<span className="gradient-text">Workspace</span>
                        </div>
                        <p className="text-xs text-[#9EA3B5] mb-4">
                            A complete productive workspace for modern organizations.
                            Your data, your domain, your control.
                        </p>
                        <div className="flex gap-2">
                            <span className="text-xs px-2 py-1 rounded-full bg-[#10B981]/20 text-[#10B981]">
                                SOC 2 Ready
                            </span>
                            <span className="text-xs px-2 py-1 rounded-full bg-[#4CAF50]/20 text-[#4CAF50]">
                                GDPR Compliant
                            </span>
                        </div>
                    </div>

                    {/* Links */}
                    <div>
                        <h4 className="text-xs font-semibold mb-4 uppercase tracking-wide text-[#9EA3B5]">
                            Product
                        </h4>
                        <ul className="space-y-2 text-xs text-[#9EA3B5]">
                            <li><a href="#features" className="hover:text-white transition">Features</a></li>
                            <li><a href="/pricing" className="hover:text-white transition">Pricing</a></li>
                            <li><a href="/register" className="hover:text-white transition">Get Started</a></li>
                            <li><a href="/contact" className="hover:text-white transition">Book a Demo</a></li>
                        </ul>
                    </div>

                    <div>
                        <h4 className="text-xs font-semibold mb-4 uppercase tracking-wide text-[#9EA3B5]">
                            Modules
                        </h4>
                        <ul className="space-y-2 text-xs text-[#9EA3B5]">
                            <li>Project Management</li>
                            <li>Employee Management</li>
                            <li>Leave Management</li>
                            <li>Expense Management</li>
                            <li>Salary & Payroll</li>
                        </ul>
                    </div>

                    <div>
                        <h4 className="text-xs font-semibold mb-4 uppercase tracking-wide text-[#9EA3B5]">
                            Company
                        </h4>
                        <ul className="space-y-2 text-xs text-[#9EA3B5]">
                            <li><a href="/contact" className="hover:text-white transition">Contact</a></li>
                            <li><a href="/privacy" className="hover:text-white transition">Privacy Policy</a></li>
                            <li><a href="/terms" className="hover:text-white transition">Terms of Service</a></li>
                        </ul>
                    </div>
                </div>

                <div className="border-t border-[#2A2D3A] pt-8 flex flex-col md:flex-row justify-between items-center gap-4 text-xs text-[#5A5F73]">
                    <p>Â© {new Date().getFullYear()} Crystal Workspace. All rights reserved.</p>
                    <p>Built with isolated databases â€” your data never touches another tenant.</p>
                </div>
            </div>
        </footer>
    )
}





