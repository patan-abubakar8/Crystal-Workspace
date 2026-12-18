import { Navbar } from '../components/Navbar'
import { Footer } from '../components/Footer'
import { HeroSection } from '../components/HeroSection'
import { FeaturesSection } from '../components/FeaturesSection'
import { PricingSection } from '../components/PricingSection'
import { CTASection } from '../components/CTASection'

export function HomePage() {
    return (
        <div className="min-h-screen bg-white text-[#111827] font-sans antialiased selection:bg-[#DCFCE7] selection:text-[#111827]">
            <Navbar />
            <main>
                <HeroSection />
                <FeaturesSection />
                <PricingSection />
                <CTASection />
            </main>
            <Footer />
        </div>
    )
}
