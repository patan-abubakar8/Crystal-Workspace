import * as React from 'react'
import { cn } from '@/lib/utils'

type BadgeVariant = 'default' | 'blue' | 'purple' | 'cyan' | 'green' | 'yellow' | 'red' | 'orange'
type BadgeSize = 'sm' | 'md'

interface BadgeProps extends React.HTMLAttributes<HTMLSpanElement> {
  variant?: BadgeVariant
  size?: BadgeSize
}

const variantClasses: Record<BadgeVariant, string> = {
  default: 'bg-border-default/50 text-text-sub',
  blue:    'bg-accent-blue/15   text-accent-blue',
  purple:  'bg-accent-purple/15 text-accent-purple',
  cyan:    'bg-accent-cyan/15   text-accent-cyan',
  green:   'bg-accent-green/15  text-accent-green',
  yellow:  'bg-accent-yellow/15 text-accent-yellow',
  red:     'bg-accent-red/15    text-accent-red',
  orange:  'bg-accent-orange/15 text-accent-orange',
}

const sizeClasses: Record<BadgeSize, string> = {
  sm: 'px-2 py-0.5 text-[10px]',
  md: 'px-2.5 py-1 text-xs',
}

export function Badge({
  variant = 'default',
  size = 'md',
  className,
  children,
  ...props
}: BadgeProps) {
  return (
    <span
      className={cn(
        'inline-flex items-center gap-1 font-semibold rounded-full',
        variantClasses[variant],
        sizeClasses[size],
        className
      )}
      {...props}
    >
      {children}
    </span>
  )
}
