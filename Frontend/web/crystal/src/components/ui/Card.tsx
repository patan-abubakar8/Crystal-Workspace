import * as React from 'react'
import { cn } from '@/lib/utils'

interface CardRootProps extends React.HTMLAttributes<HTMLDivElement> {
  hover?: boolean
}

const Root = React.forwardRef<HTMLDivElement, CardRootProps>(
  ({ className, hover = false, ...props }, ref) => {
    return (
      <div
        ref={ref}
        className={cn(
          'rounded-xl border border-border-default bg-bg-card',
          'transition-colors duration-150',
          hover && 'hover:bg-bg-card-hover hover:border-border-active',
          className
        )}
        {...props}
      />
    )
  }
)
Root.displayName = 'Card.Root'

const Header = React.forwardRef<HTMLDivElement, React.HTMLAttributes<HTMLDivElement>>(
  ({ className, ...props }, ref) => {
    return (
      <div
        ref={ref}
        className={cn(
          'flex items-center justify-between',
          'px-5 py-4 border-b border-border-default',
          className
        )}
        {...props}
      />
    )
  }
)
Header.displayName = 'Card.Header'

const Title = React.forwardRef<HTMLHeadingElement, React.HTMLAttributes<HTMLHeadingElement>>(
  ({ className, ...props }, ref) => {
    return (
      <h3
        ref={ref}
        className={cn('text-sm font-semibold text-text-strong', className)}
        {...props}
      />
    )
  }
)
Title.displayName = 'Card.Title'

const Body = React.forwardRef<HTMLDivElement, React.HTMLAttributes<HTMLDivElement>>(
  ({ className, ...props }, ref) => {
    return <div ref={ref} className={cn('p-5', className)} {...props} />
  }
)
Body.displayName = 'Card.Body'

const Footer = React.forwardRef<HTMLDivElement, React.HTMLAttributes<HTMLDivElement>>(
  ({ className, ...props }, ref) => {
    return (
      <div
        ref={ref}
        className={cn(
          'flex items-center gap-3 px-5 py-4 border-t border-border-default',
          className
        )}
        {...props}
      />
    )
  }
)
Footer.displayName = 'Card.Footer'

export const Card = { Root, Header, Title, Body, Footer }
