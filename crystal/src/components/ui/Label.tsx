import * as React from 'react'
import * as LabelPrimitive from '@radix-ui/react-label'
import { cn } from '@/lib/utils'

interface LabelRootProps extends React.ComponentPropsWithoutRef<typeof LabelPrimitive.Root> {
  required?: boolean
}

const Root = React.forwardRef<React.ElementRef<typeof LabelPrimitive.Root>, LabelRootProps>(
  ({ className, required = false, children, ...props }, ref) => {
    return (
      <LabelPrimitive.Root
        ref={ref}
        className={cn(
          'text-xs font-medium text-text-sub uppercase tracking-wide',
          'cursor-default select-none',
          className
        )}
        {...props}
      >
        {children}
        {required && (
          <span className="ml-0.5 text-accent-red" aria-hidden="true">*</span>
        )}
      </LabelPrimitive.Root>
    )
  }
)
Root.displayName = 'Label.Root'

export const Label = { Root }
