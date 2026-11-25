import * as React from 'react'
import { cn } from '@/lib/utils'

type AvatarSize = 'xs' | 'sm' | 'md' | 'lg' | 'xl'

interface AvatarRootProps extends React.HTMLAttributes<HTMLDivElement> {
  size?: AvatarSize
}

interface AvatarImageProps extends React.ImgHTMLAttributes<HTMLImageElement> {}

interface AvatarFallbackProps extends React.HTMLAttributes<HTMLSpanElement> {}

interface AvatarUser {
  id?: string | number
  name: string
  avatar?: string
}

interface AvatarStackProps extends React.HTMLAttributes<HTMLDivElement> {
  users: AvatarUser[]
  max?: number
  size?: AvatarSize
}

const sizeClasses: Record<AvatarSize, string> = {
  xs: 'size-5  text-[9px]',
  sm: 'size-6  text-[10px]',
  md: 'size-8  text-xs',
  lg: 'size-10 text-sm',
  xl: 'size-12 text-base',
}

const Root = React.forwardRef<HTMLDivElement, AvatarRootProps>(
  ({ size = 'md', className, children, ...props }, ref) => {
    return (
      <div
        ref={ref}
        className={cn(
          'relative inline-flex shrink-0 items-center justify-center',
          'rounded-full overflow-hidden',
          'bg-bg-card-hover border border-border-default',
          'select-none',
          sizeClasses[size],
          className
        )}
        {...props}
      >
        {children}
      </div>
    )
  }
)
Root.displayName = 'Avatar.Root'

const Image = React.forwardRef<HTMLImageElement, AvatarImageProps>(
  ({ src, alt = '', className, ...props }, ref) => {
    return (
      <img
        ref={ref}
        src={src}
        alt={alt}
        className={cn('absolute inset-0 size-full object-cover', className)}
        {...props}
      />
    )
  }
)
Image.displayName = 'Avatar.Image'

const Fallback = React.forwardRef<HTMLSpanElement, AvatarFallbackProps>(
  ({ className, children, ...props }, ref) => {
    return (
      <span
        ref={ref}
        className={cn('font-semibold text-text-sub uppercase tracking-wide', className)}
        {...props}
      >
        {children}
      </span>
    )
  }
)
Fallback.displayName = 'Avatar.Fallback'

function Stack({
  size = 'sm',
  users,
  max = 3,
  className,
}: AvatarStackProps) {
  const visible = users.slice(0, max)
  const overflow = users.length - max

  return (
    <div className={cn('flex items-center', className)}>
      {visible.map((user, i) => (
        <Root
          key={user.id ?? i}
          size={size}
          className={cn('ring-2 ring-bg-card', i > 0 && '-ml-2')}
          title={user.name}
        >
          {user.avatar ? (
            <Image src={user.avatar} alt={user.name} />
          ) : (
            <Fallback>{user.name.slice(0, 2)}</Fallback>
          )}
        </Root>
      ))}
      {overflow > 0 && (
        <Root
          size={size}
          className="-ml-2 ring-2 ring-bg-card bg-border-active text-text-sub"
        >
          <Fallback>+{overflow}</Fallback>
        </Root>
      )}
    </div>
  )
}
Stack.displayName = 'Avatar.Stack'

export const Avatar = { Root, Image, Fallback, Stack }
