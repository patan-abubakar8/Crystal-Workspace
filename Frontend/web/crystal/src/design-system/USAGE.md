# Crystal Workspace Design System - Usage Guide

## Overview

The Crystal Workspace Design System provides a consistent, professional set of design tokens, components, and utilities for building the HR platform. It's built on top of Tailwind CSS v4, Radix UI primitives, and TypeScript.

## Quick Start

### 1. Import Components

```tsx
// From the design system (recommended)
import { Button, Card, Input, Badge, Dialog, Avatar } from '@/design-system/components';

// Or from the UI folder (re-exports design system)
import { Button, Card, Input, Badge, Dialog, Avatar } from '@/components/ui';
```

### 2. Use Design Tokens

```tsx
import { tokens, cn } from '@/design-system';

// Access colors
const primaryColor = tokens.colors.ui.primary;

// Access spacing
const spacing = tokens.spacing[4]; // '1rem'

// Access typography
const headingStyle = tokens.typography.fontSize['2xl'];

// Utility for merging classes
const className = cn('base-classes', condition && 'conditional-classes');
```

### 3. Use the Design System Provider

The provider is already set up in `routes/__root.tsx`. It handles:
- Shared design-system configuration and utilities
- The CRM uses a fixed light theme; there is no theme toggle or persisted theme preference.

```tsx
// Access the shared design-system configuration
import { useDesignSystem } from '@/design-system/DesignSystemProvider';

function MyComponent() {
  const { config } = useDesignSystem();
  return <span>{config.name}</span>;
}
```

## Components

### Button

```tsx
import { Button } from '@/components/ui';

// Variants: primary, secondary, outline, ghost, destructive, link, success, warning
// Sizes: sm, md, lg, xl, icon, iconSm, iconLg

<Button variant="primary" size="md">
  Save Changes
</Button>

<Button variant="outline" size="sm" loading>
  Processing...
</Button>

<Button variant="destructive" asChild>
  <a href="/delete">Delete</a>
</Button>
```

### Card

```tsx
import { Card, CardHeader, CardTitle, CardDescription, CardContent, CardFooter } from '@/components/ui';

// Variants: default, elevated, outlined, filled, interactive
// Padding: none, sm, md, lg

<Card variant="default" padding="md">
  <CardHeader>
    <CardTitle size="md">Card Title</CardTitle>
    <CardDescription>Optional description</CardDescription>
  </CardHeader>
  <CardContent>Card content goes here</CardContent>
  <CardFooter>
    <Button variant="primary">Action</Button>
  </CardFooter>
</Card>
```

### Input

```tsx
import { Input } from '@/components/ui';

<Input
  label="Email"
  placeholder="you@example.com"
  type="email"
  error="Invalid email address"
  helperText="We'll never share your email"
  leftIcon={<Mail className="size-4" />}
  rightIcon={<Check className="size-4 text-green-500" />}
 />
```

### Badge

```tsx
import { Badge } from '@/components/ui';

// Variants: default, secondary, destructive, outline, success, warning, info, muted
// Status variants: active, inactive, draft, archived, suspended, terminated, onboarding, probation, confirmed, notice, exited
// Sizes: sm, md, lg

<Badge variant="success" size="md" dot>Active</Badge>
<Badge variant="warning" dot>Pending</Badge>
<Badge variant="archived" dot>Archived</Badge>
<Badge variant="destructive">Error</Badge>
```

### Dialog

```tsx
import {
  Dialog,
  DialogTrigger,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
  DialogFooter,
} from '@/components/ui';

// Sizes: sm, md, lg, xl, 2xl, full

<Dialog>
  <DialogTrigger asChild>
    <Button variant="outline">Open Dialog</Button>
  </DialogTrigger>
  <DialogContent size="lg">
    <DialogHeader>
      <DialogTitle>Confirm Action</DialogTitle>
      <DialogDescription>Are you sure you want to proceed?</DialogDescription>
    </DialogHeader>
    <DialogFooter>
      <Button variant="outline" onClick={() => setOpen(false)}>Cancel</Button>
      <Button variant="destructive" onClick={handleConfirm}>Confirm</Button>
    </DialogFooter>
  </DialogContent>
</Dialog>
```

### Avatar

```tsx
import { Avatar, AvatarImage, AvatarFallback } from '@/components/ui';

// Sizes: xs, sm, md, lg, xl

<Avatar size="md">
  <AvatarImage src="/user.jpg" alt="User" />
  <AvatarFallback>JD</AvatarFallback>
</Avatar>
```

### Select

```tsx
import { SelectField } from '@/components/ui';

<SelectField
  label="Department"
  placeholder="Select department"
  options={[
    { value: 'eng', label: 'Engineering' },
    { value: 'hr', label: 'Human Resources' },
    { value: 'sales', label: 'Sales' },
  ]}
  value={selectedValue}
  onValueChange={setSelectedValue}
  error="Department is required"
/>
```

### Textarea

```tsx
import { Textarea } from '@/components/ui';

<Textarea
  label="Description"
  placeholder="Enter description..."
  rows={4}
  helperText="Maximum 500 characters"
/>
```

### Tooltip

```tsx
import { Tooltip, TooltipTrigger, TooltipContent } from '@/components/ui';

<Tooltip>
  <TooltipTrigger asChild>
    <Button variant="ghost" size="icon">
      <HelpCircle className="size-4" />
    </Button>
  </TooltipTrigger>
  <TooltipContent>This is helpful information</TooltipContent>
</Tooltip>
```

## Design Tokens Reference

### Colors

All colors are available as CSS variables and Tailwind utilities:

```css
/* Backgrounds */
--bg-base, --bg-surface, --bg-sidebar, --bg-card, --bg-card-hover, --bg-topbar

/* Text */
--text-strong, --text-sub, --text-soft, --text-disabled

/* Borders */
--border-default, --border-active

/* Brand */
--brand-ink, --brand-mint, --brand-mint-soft, --brand-sky

/* Accents */
--accent-blue, --accent-purple, --accent-cyan, --accent-green, --accent-yellow, --accent-red, --accent-orange

/* Status */
--success-bg, --success-fg, --success-border
--warning-bg, --warning-fg, --warning-border
--info-bg, --info-fg, --info-border
--destructive-bg, --destructive-fg, --destructive-border
```

### Tailwind Utilities

```tsx
// Backgrounds
bg-bg-base, bg-bg-surface, bg-bg-sidebar, bg-bg-card, bg-bg-card-hover, bg-bg-topbar

// Text
text-text-strong, text-text-sub, text-text-soft, text-text-disabled

// Borders
border-border, border-border-active

// Brand
text-brand-ink, text-brand-mint, bg-brand-mint-soft, etc.

// Status
bg-success-bg, text-success-fg, border-success-border
bg-warning-bg, text-warning-fg, border-warning-border
// ... etc.
```

### Typography

```tsx
// Headings
textStyles.heading.h1  // text-3xl font-semibold tracking-tight leading-[1.2]
textStyles.heading.h2  // text-2xl font-semibold tracking-tight leading-[1.3]
textStyles.heading.h3  // text-xl font-semibold tracking-tight leading-[1.35]

// Body
textStyles.body.lg     // text-lg font-normal leading-relaxed
textStyles.body.base   // text-base font-normal leading-relaxed
textStyles.body.sm     // text-sm font-normal leading-relaxed

// Labels
textStyles.label.lg    // text-sm font-medium leading-normal
textStyles.label.base  // text-xs font-medium leading-normal

// Metadata
textStyles.meta.base   // text-xs font-normal leading-normal text-muted-foreground

// Special
textStyles.eyebrow     // text-[10px] font-semibold uppercase tracking-wider
textStyles.price       // text-4xl font-bold leading-[1.1]
```

### Spacing

```tsx
spacing[4]   // '1rem' (16px)
spacing[6]   // '1.5rem' (24px)
spacing[8]   // '2rem' (32px)
// ... etc.

// Utilities
spacingUtils.gap('md')    // 'gap-4'
spacingUtils.p('lg')      // 'p-6'
spacingUtils.stack('lg')  // 'space-y-6'
```

### Border Radius

```tsx
borderRadius.sm   // 'calc(var(--radius) - 4px)' = 4px
borderRadius.md   // 'calc(var(--radius) - 2px)' = 6px
borderRadius.lg   // 'var(--radius)' = 8px
borderRadius.xl   // '1rem' = 16px
borderRadius['2xl'] // '1.5rem' = 24px
borderRadius.full // '9999px'
```

### Shadows

```tsx
shadows.sm    // 0 1px 2px 0 rgba(15, 23, 42, 0.05)
shadows.base  // 0 4px 20px -2px rgba(15, 23, 42, 0.05)
shadows.md    // 0 10px 40px -10px rgba(15, 23, 42, 0.08)
shadows.lg    // 0 24px 60px -12px rgba(15, 23, 42, 0.12)
shadows.xl    // 0 32px 80px -16px rgba(15, 23, 42, 0.15)
shadows.focus // 0 0 0 2px hsl(var(--ring))
```

### Transitions

```tsx
transitions.fast  // 150ms cubic-bezier(0.4, 0, 0.2, 1)
transitions.base  // 200ms cubic-bezier(0.4, 0, 0.2, 1)
transitions.slow  // 300ms cubic-bezier(0.4, 0, 0.2, 1)
transitions.spring // 550ms cubic-bezier(0.22, 1, 0.36, 1)
```

### Breakpoints

```tsx
breakpoints.sm   // 640px
breakpoints.md   // 768px
breakpoints.lg   // 1024px
breakpoints.xl   // 1280px
breakpoints['2xl'] // 1536px
```

## Colors

The CRM uses a fixed white/light palette. Customize its centralized CSS variables in `globals.css`:

```css
:root {
  --primary: 142 71% 45%;        /* Mint green */
  --background: 0 0% 100%;       /* White */
  --foreground: 221 39% 11%;     /* Near black */
  /* ... other variables */
}
```

## Best Practices

### 1. Use Semantic Tokens

```tsx
// ✅ Good - uses semantic tokens
<div className="bg-bg-card text-text-strong border-border">

// ❌ Bad - hardcodes colors
<div className="bg-white text-gray-900 border-gray-200">
```

### 2. Use Component Variants

```tsx
// ✅ Good - uses variant system
<Button variant="primary" size="md">
<Card variant="elevated" padding="lg">
<Badge variant="success" dot>

// ❌ Bad - custom classes
<Button className="bg-blue-500 text-white px-4 py-2 rounded">
```

### 3. Compose Components

```tsx
// ✅ Good - composes primitive components
<Card variant="interactive">
  <CardHeader>
    <CardTitle>Title</CardTitle>
  </CardHeader>
  <CardContent>Content</CardContent>
</Card>

// ❌ Bad - single monolithic component
<CustomCardWithHeaderAndContent title="Title" content="Content" />
```

### 4. Responsive Design

```tsx
// ✅ Good - uses responsive utilities
<div className="grid grid-cols-1 gap-4 lg:grid-cols-2 xl:grid-cols-3">

// ❌ Bad - fixed layouts
<div className="grid grid-cols-3 gap-4">
```

### 5. Accessibility

```tsx
// ✅ Good - includes accessibility attributes
<Input
  label="Email"
  error="Invalid email"
  aria-describedby="email-error"
/>

<Button aria-label="Close dialog" onClick={close}>
  <X className="size-4" />
</Button>

// ❌ Bad - missing accessibility
<Input placeholder="Email" />
<Button onClick={close}><X /></Button>
```

## Migration from Old Components

If you're migrating from the old UI components:

| Old Import | New Import |
|------------|------------|
| `@/components/ui/Button` | `@/design-system/components/Button` or `@/components/ui` |
| `@/components/ui/Card` | `@/design-system/components/Card` or `@/components/ui` |
| `@/components/ui/Input` | `@/design-system/components/Input` or `@/components/ui` |
| `@/lib/utils` (cn) | `@/design-system/utils` (cn) or `@/components/ui` |

The old UI folder now re-exports from the design system, so existing imports will continue to work.

## Adding New Components

1. Create the component in `src/design-system/components/`
2. Export it from `src/design-system/components/index.ts`
3. Create a re-export in `src/components/ui/ComponentName.tsx`
4. Follow the existing patterns for variants, sizes, and accessibility

## Resources

- [Tailwind CSS v4 Documentation](https://tailwindcss.com/docs)
- [Radix UI Primitives](https://www.radix-ui.com/)
- [Class Variance Authority](https://cva.style/docs)
- [clsx](https://github.com/lukeed/clsx)
- [tailwind-merge](https://github.com/dcastil/tailwind-merge)