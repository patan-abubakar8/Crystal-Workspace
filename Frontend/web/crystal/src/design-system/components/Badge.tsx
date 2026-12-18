/**
 * Badge Component - Crystal Workspace Design System
 * A versatile badge component with multiple variants.
 */

'use client';

import * as React from 'react';
import { cva, type VariantProps } from 'class-variance-authority';
import { cn } from '../utils';

const badgeVariants = cva(
  'inline-flex items-center rounded-full border px-2.5 py-0.5 text-xs font-semibold transition-colors focus:outline-none focus:ring-2 focus:ring-ring focus:ring-offset-2',
  {
    variants: {
      variant: {
        default: 'border-transparent bg-primary text-primary-foreground hover:bg-primary/80',
        secondary: 'border-transparent bg-secondary text-secondary-foreground hover:bg-secondary/80',
        destructive: 'border-transparent bg-destructive text-destructive-foreground hover:bg-destructive/90',
        outline: 'text-foreground border-input',
        success: 'border-transparent bg-emerald-500/15 text-emerald-400',
        warning: 'border-transparent bg-amber-500/15 text-amber-400',
        info: 'border-transparent bg-sky-500/15 text-sky-400',
        muted: 'border-transparent bg-muted text-muted-foreground',
        // Employee status specific
        active: 'border-transparent bg-emerald-500/15 text-emerald-400',
        inactive: 'border-transparent bg-amber-500/15 text-amber-400',
        draft: 'border-transparent bg-sky-500/15 text-sky-400',
        archived: 'border-transparent bg-muted text-muted-foreground',
        suspended: 'border-transparent bg-rose-500/15 text-rose-400',
        terminated: 'border-transparent bg-rose-500/15 text-rose-400',
        onboarding: 'border-transparent bg-violet-500/15 text-violet-400',
        probation: 'border-transparent bg-amber-500/15 text-amber-400',
        confirmed: 'border-transparent bg-emerald-500/15 text-emerald-400',
        notice: 'border-transparent bg-orange-500/15 text-orange-400',
        exited: 'border-transparent bg-muted text-muted-foreground',
      },
      size: {
        sm: 'px-2 py-0.5 text-[10px]',
        md: 'px-2.5 py-0.5 text-xs',
        lg: 'px-3 py-0.5 text-sm',
      },
      dot: {
        true: 'relative pl-5',
        false: '',
      },
    },
    defaultVariants: {
      variant: 'default',
      size: 'md',
      dot: false,
    },
  }
);

interface BadgeProps
  extends React.HTMLAttributes<HTMLSpanElement>,
    VariantProps<typeof badgeVariants> {
  dot?: boolean;
  dotColor?: string;
}

const Badge = React.forwardRef<HTMLSpanElement, BadgeProps>(
  ({ className, variant, size, dot, dotColor, children, ...props }, ref) => {
    const showDot = dot || (variant && ['active', 'inactive', 'draft', 'archived', 'suspended', 'terminated', 'onboarding', 'probation', 'confirmed', 'notice', 'exited'].includes(variant));

    const dotStyle = showDot ? {
      backgroundColor: dotColor ||
        (variant === 'active' || variant === 'confirmed' ? 'var(--accent-green)' :
         variant === 'inactive' || variant === 'probation' || variant === 'notice' ? 'var(--accent-yellow)' :
         variant === 'draft' || variant === 'onboarding' ? 'var(--accent-cyan)' :
         variant === 'archived' || variant === 'exited' ? 'var(--text-disabled)' :
         variant === 'suspended' || variant === 'terminated' ? 'var(--accent-red)' :
         'var(--primary)')
    } : {};

    return (
      <span
        ref={ref}
        className={cn(badgeVariants({ variant, size, dot: showDot }), className)}
        {...props}
      >
        {showDot && (
          <span
            className="absolute left-2 top-1/2 -translate-y-1/2 size-1.5 rounded-full"
            style={dotStyle}
            aria-hidden="true"
          />
        )}
        {children}
      </span>
    );
  }
);
Badge.displayName = 'Badge';

export { Badge, badgeVariants };