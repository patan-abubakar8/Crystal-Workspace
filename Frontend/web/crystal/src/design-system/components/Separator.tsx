/**
 * Separator Component - Crystal Workspace Design System
 * A consistent separator/divider component.
 */

'use client';

import * as React from 'react';
import * as SeparatorPrimitive from '@radix-ui/react-separator';
import { cn } from '../utils';

interface SeparatorProps
  extends React.ComponentPropsWithoutRef<typeof SeparatorPrimitive.Root> {
  orientation?: 'horizontal' | 'vertical';
  variant?: 'default' | 'dashed' | 'subtle';
}

const Separator = React.forwardRef<
  React.ElementRef<typeof SeparatorPrimitive.Root>,
  SeparatorProps
>(({ className, orientation = 'horizontal', variant = 'default', ...props }, ref) => {
  const variantClasses = {
    default: 'bg-border',
    dashed: 'bg-border border-t border-dashed',
    subtle: 'bg-border/50',
  };

  const orientationClasses = {
    horizontal: 'h-px w-full',
    vertical: 'h-full w-px',
  };

  return (
    <SeparatorPrimitive.Root
      ref={ref}
      decorative={true}
      orientation={orientation}
      className={cn(
        'shrink-0',
        orientationClasses[orientation],
        variantClasses[variant],
        className
      )}
      {...props}
    />
  );
});
Separator.displayName = SeparatorPrimitive.Root.displayName;

export { Separator };