import { Link, useLocation } from 'react-router-dom'
import { Menu } from 'lucide-react'
import { useState, useEffect } from 'react'

const NAV_LINKS = [
    { label: 'Features', href: '#features' },
    { label: 'Jobs', href: '/jobs' },
    { label: 'Pricing', href: '/pricing' },
    { label: 'Contact', href: '/contact' },
]

export function Navbar() {
    const [scrolled, setScrolled] = useState(false)
    const [menuOpen, setMenuOpen] = useState(false)
    const location = useLocation()

    useEffect(() => {
        const handleScroll = () => {
            setScrolled(window.scrollY > 20)
        }
        window.addEventListener('scroll', handleScroll)
        return () => window.removeEventListener('scroll', handleScroll)
    }, [])

    return (
        <div className="fixed top-6 left-0 right-0 z-50 px-4">
            <div className="max-w-7xl mx-auto">
                {/* Nav Container with rounded corners */}
                <div className="bg-[#0D0F14]/95 backdrop-blur-md border border-[#2A2D3A] rounded-2xl px-6 py-3 flex items-center justify-between">
                    {/* Logo */}
                    <Link to="/" className="flex items-center gap-2 font-bold text-lg text-white flex-shrink-0">
                        <span className="text-xl gradient-text">◈</span>
                        Crystal<span className="gradient-text">Workspace</span>
                    </Link>

                    {/* Desktop Nav */}
                    <nav className="hidden md:flex items-center gap-6 mx-auto">
                        {NAV_LINKS.map((link) => (
                            <Link
                                key={link.label}
                                to={link.href}
                                className="text-sm font-medium text-[#9EA3B5] hover:text-white transition-colors"
                            >
                                {link.label}
                            </Link>
                        ))}
                    </nav>

                    {/* Desktop CTA */}
                    <div className="hidden md:flex items-center gap-3 flex-shrink-0">
                        <Link to="/login" className="text-sm font-medium px-5 py-2 text-white border border-[#10B981] rounded-lg hover:bg-[#10B981]/10 transition-colors">
                            Sign In
                        </Link>
                        <Link
                            to="/register"
                            className="px-5 py-2 bg-[#10B981] text-white text-sm font-medium rounded-lg hover:bg-[#059669] transition-colors"
                        >
                            Get Started
                        </Link>
                    </div>

                    {/* Mobile Menu Button */}
                    <button
                        className="md:hidden p-2 text-[#9EA3B5] hover:text-white flex-shrink-0"
                        onClick={() => setMenuOpen(!menuOpen)}
                    >
                        <Menu className="size-5" />
                    </button>
                </div>

                {/* Mobile Menu */}
                {menuOpen && (
                    <div className="md:hidden mt-3 bg-[#0D0F14]/95 backdrop-blur-md border border-[#2A2D3A] rounded-2xl p-4">
                        <div className="flex flex-col gap-3">
                            {NAV_LINKS.map((link) => (
                                <Link
                                    key={link.label}
                                    to={link.href}
                                    className="px-3 py-2 text-sm font-medium text-[#9EA3B5] hover:text-white"
                                    onClick={() => setMenuOpen(false)}
                                >
                                    {link.label}
                                </Link>
                            ))}
                            <div className="border-t border-[#2A2D3A] pt-3 flex flex-col gap-3 mt-2">
                                <Link to="/login" className="px-5 py-2 text-sm font-medium text-white border border-[#10B981] rounded-lg hover:bg-[#10B981]/10 transition-colors text-center">
                                    Sign In
                                </Link>
                                <Link
                                    to="/register"
                                    onClick={() => setMenuOpen(false)}
                                    className="px-5 py-2 bg-[#10B981] text-white text-sm font-medium rounded-lg hover:bg-[#059669] transition-colors text-center"
                                >
                                    Get Started
                                </Link>
                            </div>
                        </div>
                    </div>
                )}
            </div>
        </div>
    )
}

