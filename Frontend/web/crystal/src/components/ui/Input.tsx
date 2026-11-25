import * as React from 'react'
import { cn } from '@/lib/utils'

interface InputRootProps extends React.HTMLAttributes<HTMLDivElement> {}
interface InputWrapperProps extends React.HTMLAttributes<HTMLDivElement> {
  error?: boolean
}
interface InputFieldProps extends React.InputHTMLAttributes<HTMLInputElement> {}
interface InputHintProps extends React.HTMLAttributes<HTMLParagraphElement> {
  error?: boolean
}

const Root = React.forwardRef<HTMLDivElement, InputRootProps>(
  ({ className, ...props }, ref) => {
    return (
      <div
        ref={ref}
        className={cn('flex flex-col gap-1.5 w-full', className)}
        {...props}
      />
    )
  }
)
Root.displayName = 'Input.Root'

const Wrapper = React.forwardRef<HTMLDivElement, InputWrapperProps>(
  ({ className, error = false, ...props }, ref) => {
    return (
      <div
        ref={ref}
        className={cn(
          'flex items-center gap-2 w-full',
          'h-10 px-3 rounded-lg',
          'bg-bg-base border',
          'transition-colors duration-150',
          'focus-within:border-accent-blue',
          error
            ? 'border-accent-red focus-within:border-accent-red'
            : 'border-border-default',
          className
        )}
        {...props}
      />
    )
  }
)
Wrapper.displayName = 'Input.Wrapper'

const InputField = React.forwardRef<HTMLInputElement, InputFieldProps>(
  ({ className, ...props }, ref) => {
    return (
      <input
        ref={ref}
        className={cn(
          'flex-1 min-w-0 bg-transparent outline-none',
          'text-sm text-text-strong placeholder:text-text-soft',
          'disabled:cursor-not-allowed disabled:opacity-50',
          className
        )}
        {...props}
      />
    )
  }
)
InputField.displayName = 'Input.Input'

const Hint = React.forwardRef<HTMLParagraphElement, InputHintProps>(
  ({ className, error = false, children, ...props }, ref) => {
    return (
      <p
        ref={ref}
        className={cn(
          'text-xs',
          error ? 'text-accent-red' : 'text-text-soft',
          className
        )}
        {...props}
      >
        {children}
      </p>
    )
  }
)
Hint.displayName = 'Input.Hint'

export const Input = { Root, Wrapper, Input: InputField, Hint }
