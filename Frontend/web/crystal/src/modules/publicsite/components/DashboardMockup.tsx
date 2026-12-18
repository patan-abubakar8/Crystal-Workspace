/**
 * Dashboard Mockup Component
 * Shows actual HRMS features - Employees, Leaves, Attendance, Payroll, etc.
 */

export function DashboardMockup() {
    return (
        <div className="relative w-full">
            {/* Main Dashboard Container */}
            <div className="relative w-full bg-[#13161E] border border-[#1A1D27] rounded-2xl overflow-hidden shadow-2xl">
                {/* Browser chrome */}
                <div className="flex items-center justify-between px-4 py-3 bg-[#0F1117] border-b border-[#1A1D27]">
                    <div className="flex items-center gap-3">
                        <div className="flex gap-1.5">
                            <div className="w-3 h-3 rounded-full bg-red-500/70" />
                            <div className="w-3 h-3 rounded-full bg-yellow-500/70" />
                            <div className="w-3 h-3 rounded-full bg-green-500/70" />
                        </div>
                        <span className="text-xs text-[#7A7E8A] font-mono">crystal.app</span>
                    </div>
                </div>

                {/* Dashboard Content */}
                <div className="p-6 space-y-5">
                    {/* Main Navigation - HR Features */}
                    <div className="flex items-center gap-4 pb-4 border-b border-[#1A1D27]">
                        {['Employees', 'Leaves', 'Attendance', 'Payroll'].map((item) => (
                            <div key={item} className={`text-xs font-medium px-3 py-1.5 rounded ${item === 'Employees' ? 'bg-[#10B981]/20 text-[#10B981]' : 'text-[#9EA3B5]'}`}>
                                {item}
                            </div>
                        ))}
                    </div>

                    {/* Employee Data View */}
                    <div className="space-y-4">
                        {/* Header with search */}
                        <div className="flex items-center justify-between">
                            <div className="h-5 w-32 bg-white/10 rounded" />
                            <div className="h-8 w-32 bg-white/5 rounded-lg border border-[#2A2D3A]" />
                        </div>

                        {/* Employee List - showing HR data */}
                        <div className="space-y-2">
                            {[
                                { name: 'John Doe', role: 'Senior Developer', status: 'âœ“ Present' },
                                { name: 'Sarah Smith', role: 'Product Manager', status: 'ðŸ”” On Leave' },
                                { name: 'Mike Johnson', role: 'Designer', status: 'âœ“ Present' },
                            ].map((emp, i) => (
                                <div key={i} className="bg-[#1A1D27] border border-[#2A2D3A] rounded-lg p-3 flex items-center justify-between">
                                    <div className="flex-1">
                                        <div className="flex items-center gap-3">
                                            <div className="w-8 h-8 rounded-full bg-[#10B981]/20 border border-[#10B981]/30" />
                                            <div className="space-y-1">
                                                <div className="h-2 w-24 bg-white/20 rounded" />
                                                <div className="h-1.5 w-32 bg-white/10 rounded" />
                                            </div>
                                        </div>
                                    </div>
                                    <div className="text-xs font-medium px-2 py-1 rounded" style={{ background: i === 1 ? '#06B6D4/20' : '#10B981/20', color: i === 1 ? '#06B6D4' : '#10B981' }}>
                                        {emp.status}
                                    </div>
                                </div>
                            ))}
                        </div>
                    </div>

                    {/* Key Metrics */}
                    <div className="grid grid-cols-3 gap-3 pt-4 border-t border-[#1A1D27]">
                        {[
                            { label: 'Total Employees', value: '245', icon: 'ðŸ‘¥' },
                            { label: 'On Leave Today', value: '12', icon: 'ðŸ“‹' },
                            { label: 'Pending Approvals', value: '8', icon: 'â³' },
                        ].map((metric) => (
                            <div key={metric.label} className="bg-[#1A1D27] border border-[#2A2D3A] rounded-lg p-3">
                                <div className="text-xs mb-1">{metric.icon}</div>
                                <div className="h-5 w-12 bg-white/15 rounded mb-1" />
                                <div className="h-1.5 w-20 bg-white/5 rounded" />
                            </div>
                        ))}
                    </div>

                    {/* Features Callout */}
                    <div className="bg-[#10B981]/5 border border-[#10B981]/20 rounded-lg p-3">
                        <div className="text-xs font-medium text-[#10B981] mb-2">âœ“ Smart Features</div>
                        <div className="text-xs text-[#9EA3B5]">Leave management â€¢ Attendance tracking â€¢ Payroll automation â€¢ Performance reviews</div>
                    </div>
                </div>
            </div>
        </div>
    )
}


