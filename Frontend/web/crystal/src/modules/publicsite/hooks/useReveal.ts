import { useEffect, useRef } from 'react'

/**
 * Attaches an IntersectionObserver to a container ref.
 * Any child with the `.reveal` class gets `.visible` added
 * when it enters the viewport.
 */
export function useReveal(threshold = 0.12) {
    const ref = useRef<HTMLElement>(null)

    useEffect(() => {
        const container = ref.current
        if (!container) return

        const targets = Array.from(container.querySelectorAll<HTMLElement>('.reveal'))

        const observer = new IntersectionObserver(
            (entries) => {
                entries.forEach((entry) => {
                    if (entry.isIntersecting) {
                        entry.target.classList.add('visible')
                        observer.unobserve(entry.target)
                    }
                })
            },
            { threshold }
        )

        targets.forEach((el) => observer.observe(el))

        return () => observer.disconnect()
    }, [threshold])

    return ref
}
