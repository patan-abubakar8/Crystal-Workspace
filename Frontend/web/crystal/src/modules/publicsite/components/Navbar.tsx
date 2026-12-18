import { Link } from '@tanstack/react-router'
import { ArrowUpRight, Menu, Sparkles, X } from 'lucide-react'
import { useState, useEffect } from 'react'

const NAV_LINKS = [
    { label: 'Home', href: '/' },
    { label: 'Features', href: '#features' },
    { label: 'Jobs', href: '/jobs' },
    { label: 'Pricing', href: '#pricing' },
    { label: 'Contact', href: '/contact' },
]

export function Navbar() {
    const [scrolled, setScrolled] = useState(false)
    const [menuOpen, setMenuOpen] = useState(false)

    useEffect(() => {
        const handleScroll = () => setScrolled(window.scrollY > 12)
        window.addEventListener('scroll', handleScroll)
        return () => window.removeEventListener('scroll', handleScroll)
    }, [])

    return (
        <div className="sticky top-0 left-0 right-0 z-50 flex flex-col items-center px-4 pt-3">
            {/* Floating navbar container */}
            <header
                className={`w-full max-w-7xl rounded-2xl transition-all duration-200 ${scrolled
                    ? 'bg-white/90 backdrop-blur-md border border-slate-200/80 shadow-[0_4px_24px_rgba(15,23,42,0.08)]'
                    : 'bg-white/80 backdrop-blur-sm border border-slate-200/60 shadow-[0_2px_12px_rgba(15,23,42,0.06)]'
                    }`}
            >
                <div className="px-4 sm:px-5 h-14 flex items-center justify-between">
                    {/* Brand Logo */}
                    <Link to="/" className="flex items-center gap-2.5 font-semibold text-[18px] text-[#111827] shrink-0">
                        <span className="w-8 h-8 rounded-xl bg-[#22C55E] text-white flex items-center justify-center shadow-xs">
                            <Sparkles className="size-4" />
                        </span>
                        <span className="tracking-tight">Crystal</span>
                    </Link>

                    {/* Desktop Nav */}
                    <nav className="hidden md:flex items-center gap-8">
                        {NAV_LINKS.map((link) => (
                            <a
                                key={link.label}
                                href={link.href}
                                className="text-[16px] font-medium text-[#4B5563] hover:text-[#111827] transition-colors"
                            >
                                {link.label}
                            </a>
                        ))}
                    </nav>

                    {/* Desktop Actions */}
                    <div className="hidden md:flex items-center gap-3 shrink-0">
                        <Link
                            to="/login"
                            className="text-[16px] font-medium px-4 py-2 text-[#111827] hover:text-[#16A34A] transition-colors"
                        >
                            Sign In
                        </Link>
                        <a
                            href="/register"
                            className="inline-flex items-center gap-2 pl-4 pr-2 py-1.5 bg-[#111827] text-white text-[16px] font-medium rounded-full hover:bg-[#1F2937] transition-colors"
                        >
                            <span>Get Started</span>
                            <span className="w-6 h-6 rounded-full bg-white/15 flex items-center justify-center">
                                <ArrowUpRight className="size-3.5" />
                            </span>
                        </a>
                    </div>

                    {/* Mobile Menu Toggle */}
                    <button
                        className="md:hidden p-2 text-[#4B5563] hover:text-[#111827] rounded-lg"
                        onClick={() => setMenuOpen(!menuOpen)}
                        aria-label="Toggle navigation menu"
                    >
                        {menuOpen ? <X className="size-5" /> : <Menu className="size-5" />}
                    </button>
                </div>

                {/* Mobile Dropdown */}
                {menuOpen && (
                    <div className="md:hidden border-t border-slate-100 p-3">
                        <div className="flex flex-col gap-1">
                            {NAV_LINKS.map((link) => (
                                <a
                                    key={link.label}
                                    href={link.href}
                                    className="px-3 py-2 text-[16px] font-medium text-[#4B5563] hover:text-[#111827] rounded-xl hover:bg-slate-50"
                                    onClick={() => setMenuOpen(false)}
                                >
                                    {link.label}
                                </a>
                            ))}
                            <div className="border-t border-slate-100 pt-3 mt-1 flex flex-col gap-2">
                                <Link
                                    to="/login"
                                    onClick={() => setMenuOpen(false)}
                                    className="px-4 py-2.5 text-[16px] font-medium text-[#111827] border border-slate-200 rounded-full text-center hover:bg-slate-50"
                                >
                                    Sign In
                                </Link>
                                <a
                                    href="/register"
                                    onClick={() => setMenuOpen(false)}
                                    className="px-4 py-2.5 bg-[#111827] text-white text-[16px] font-medium rounded-full text-center hover:bg-[#1F2937]"
                                >
                                    Get Started
                                </a>
                            </div>
                        </div>
                    </div>
                )}
            </header>
        </div>
    )
}
