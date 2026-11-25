import * as React from 'react'
import { Slot } from '@radix-ui/react-slot'
import { cn } from '@/lib/utils'

type ButtonVariant = 'primary' | 'secondary' | 'ghost' | 'danger' | 'outline'
type ButtonSize = 'sm' | 'md' | 'lg' | 'xl' | 'icon'

interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
    variant?: ButtonVariant
    size?: ButtonSize
    asChild?: boolean
    loading?: boolean
}

const variantClasses: Record<ButtonVariant, string> = {
    primary:
        'gradient-bg text-white shadow-sm hover:opacity-90 active:opacity-80',
    secondary:
        'bg-bg-card text-text-strong border border-border-default hover:bg-bg-card-hover hover:border-border-active',
    ghost:
        'bg-transparent text-text-sub hover:bg-bg-card hover:text-text-strong',
    danger:
        'bg-accent-red/10 text-accent-red border border-accent-red/30 hover:bg-accent-red/20',
    outline:
        'bg-transparent text-text-strong border border-border-active hover:bg-bg-card',
}

const sizeClasses: Record<ButtonSize, string> = {
    sm: 'h-8  px-3   text-xs  gap-1.5 rounded-md',
    md: 'h-9  px-4   text-sm  gap-2   rounded-lg',
    lg: 'h-11 px-6   text-sm  gap-2   rounded-lg',
    xl: 'h-12 px-8   text-base gap-2.5 rounded-lg',
    icon: 'size-9 p-0  text-sm  rounded-lg',
}

export const Button = React.forwardRef<HTMLButtonElement, ButtonProps>(
    (
        {
            variant = 'primary',
            size = 'md',
            asChild = false,
            disabled = false,
            loading = false,
            className,
            children,
            ...props
        },
        ref
    ) => {
        const Comp = asChild ? Slot : 'button'

        return (
            <Comp
                ref={ref}
                disabled={disabled || loading}
                className={cn(
                    'inline-flex items-center justify-center font-medium',
                    'transition-all duration-150 cursor-pointer',
                    'focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-blue/60',
                    'disabled:opacity-50 disabled:pointer-events-none',
                    'select-none whitespace-nowrap',
                    variantClasses[variant],
                    sizeClasses[size],
                    className
                )}
                {...props}
            >
                {loading ? (
                    <>
                        <Spinner className="size-3.5 shrink-0" />
                        {children}
                    </>
                ) : (
                    children
                )}
            </Comp>
        )
    }
)
Button.displayName = 'Button'

function Spinner({ className }: { className?: string }) {
    return (
        <svg
            className={cn('animate-spin', className)}
            xmlns="http://www.w3.org/2000/svg"
            fill="none"
            viewBox="0 0 24 24"
        >
            <circle
                className="opacity-25"
                cx="12" cy="12" r="10"
                stroke="currentColor" strokeWidth="4"
            />
            <path
                className="opacity-75"
                fill="currentColor"
                d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z"
            />
        </svg>
    )
}
