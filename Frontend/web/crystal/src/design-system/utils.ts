/**
 * Crystal Workspace Design System Utilities
 * Helper functions for working with design tokens and generating consistent styles.
 */

import { clsx, type ClassValue } from 'clsx';
import { twMerge } from 'tailwind-merge';
import type { ComponentTokens, SemanticColors } from './tokens';

/**
 * Merges Tailwind classes safely.
 * Resolves conflicts (e.g. p-2 vs p-4 → p-4 wins) using tailwind-merge,
 * and handles conditional class logic via clsx.
 */
export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

/**
 * Creates a consistent focus ring style using design tokens.
 */
export function focusRing(offset = 2) {
  return `focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-${offset}`;
}

/**
 * Creates a consistent disabled state style.
 */
export function disabledState() {
  return 'disabled:pointer-events-none disabled:opacity-50';
}

/**
 * Creates consistent transition styles.
 */
export const transitionUtils = {
  colors: 'transition-colors duration-200 ease-out',
  all: 'transition-all duration-200 ease-out',
  transform: 'transition-transform duration-200 ease-out',
  opacity: 'transition-opacity duration-200 ease-out',
  shadow: 'transition-shadow duration-200 ease-out',
  spring: 'transition-all duration-550 ease-out [cubic-bezier(0.22,1,0.36,1)]',
} as const;

/**
 * Creates consistent text styles from design tokens.
 */
export const textStyles = {
  // Display styles
  display: {
    xl: 'text-6xl font-semibold tracking-tight leading-[1.1]',
    lg: 'text-5xl font-semibold tracking-tight leading-[1.1]',
    md: 'text-4xl font-semibold tracking-tight leading-[1.1]',
    sm: 'text-3xl font-semibold tracking-tight leading-[1.2]',
    xs: 'text-2xl font-semibold tracking-tight leading-[1.2]',
  },

  // Heading styles
  heading: {
    h1: 'text-3xl font-semibold tracking-tight leading-[1.2]',
    h2: 'text-2xl font-semibold tracking-tight leading-[1.3]',
    h3: 'text-xl font-semibold tracking-tight leading-[1.35]',
    h4: 'text-lg font-semibold tracking-tight leading-[1.4]',
    h5: 'text-base font-semibold tracking-tight leading-[1.4]',
    h6: 'text-sm font-semibold tracking-tight leading-[1.4]',
  },

  // Body styles
  body: {
    lg: 'text-lg font-normal leading-relaxed',
    base: 'text-base font-normal leading-relaxed',
    sm: 'text-sm font-normal leading-relaxed',
    xs: 'text-xs font-normal leading-relaxed',
  },

  // Label styles
  label: {
    lg: 'text-sm font-medium leading-normal',
    base: 'text-xs font-medium leading-normal',
    sm: 'text-[11px] font-medium leading-normal',
    xs: 'text-[10px] font-medium leading-normal',
  },

  // Metadata styles
  meta: {
    base: 'text-xs font-normal leading-normal text-muted-foreground',
    sm: 'text-[11px] font-normal leading-normal text-muted-foreground',
    xs: 'text-[10px] font-normal leading-normal text-muted-foreground',
  },

  // Special styles
  eyebrow: 'text-[10px] font-semibold uppercase tracking-wider leading-normal',
  price: 'text-4xl font-bold leading-[1.1]',
  code: 'font-mono text-xs',
} as const;

/**
 * Creates consistent spacing utilities.
 */
export const spacingUtils = {
  stack: (size: keyof typeof spacingScale = 'md') => `space-y-${size}`,
  inline: (size: keyof typeof spacingScale = 'md') => `space-x-${size}`,
  gap: (size: keyof typeof spacingScale = 'md') => `gap-${size}`,
  p: (size: keyof typeof spacingScale = 'md') => `p-${size}`,
  px: (size: keyof typeof spacingScale = 'md') => `px-${size}`,
  py: (size: keyof typeof spacingScale = 'md') => `py-${size}`,
  m: (size: keyof typeof spacingScale = 'md') => `m-${size}`,
  mx: (size: keyof typeof spacingScale = 'md') => `mx-${size}`,
  my: (size: keyof typeof spacingScale = 'md') => `my-${size}`,
} as const;

const spacingScale = {
  0: '0',
  1: '1',
  2: '2',
  3: '3',
  4: '4',
  5: '5',
  6: '6',
  8: '8',
  10: '10',
  12: '12',
  16: '16',
  20: '20',
  24: '24',
} as const;

/**
 * Creates consistent layout utilities.
 */
export const layout = {
  container: 'mx-auto max-w-6xl px-4 sm:px-6 lg:px-8',
  section: 'py-20 lg:py-28',
  card: 'rounded-2xl border border-border bg-card text-card-foreground shadow-sm',
  cardHover: 'transition-colors hover:bg-card-hover hover:border-border-active',
  divider: 'h-px bg-border',
  dividerVertical: 'w-px bg-border',
} as const;

/**
 * Creates consistent interactive states.
 */
export const interactive = {
  button: {
    base: 'inline-flex items-center justify-center whitespace-nowrap rounded-md text-xs font-medium ring-offset-background transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:pointer-events-none disabled:opacity-50',
    sizes: {
      sm: 'h-9 rounded-md px-3',
      md: 'h-10 px-4 py-2',
      lg: 'h-11 rounded-md px-8',
      icon: 'h-10 w-10',
    },
    variants: {
      primary: 'bg-text-strong text-bg-base hover:bg-text-strong/90',
      secondary: 'bg-secondary text-secondary-foreground hover:bg-secondary/80',
      outline: 'border border-input bg-background hover:bg-accent hover:text-accent-foreground',
      ghost: 'hover:bg-accent hover:text-accent-foreground',
      destructive: 'bg-destructive text-destructive-foreground hover:bg-destructive/90',
      link: 'text-primary underline-offset-4 hover:underline',
    },
  },

  link: {
    base: 'text-primary underline-offset-4 hover:underline transition-colors',
    muted: 'text-muted-foreground hover:text-foreground transition-colors',
  },

  input: {
    base: 'flex h-10 w-full rounded-md border border-input bg-background px-3 py-1 text-xs ring-offset-background file:border-0 file:bg-transparent file:text-xs file:font-medium placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50',
  },

  label: {
    base: 'text-xs font-medium text-muted-foreground',
  },
} as const;

/**
 * Creates consistent card variants.
 */
export const cardVariants = {
  default: 'rounded-xl border border-border bg-card text-card-foreground shadow-sm',
  elevated: 'rounded-xl border border-border bg-card text-card-foreground shadow-md',
  outlined: 'rounded-xl border border-border bg-transparent',
  filled: 'rounded-xl bg-muted/50',
  interactive: 'rounded-xl border border-border bg-card text-card-foreground shadow-sm transition-all hover:shadow-md hover:border-border-active',
} as const;

/**
 * Creates consistent avatar styles.
 */
export const avatarStyles = {
  base: 'relative flex shrink-0 items-center justify-center overflow-hidden rounded-full',
  sizes: {
    xs: 'h-6 w-6 text-[10px]',
    sm: 'h-8 w-8 text-xs',
    md: 'h-10 w-10 text-sm',
    lg: 'h-12 w-12 text-base',
    xl: 'h-16 w-16 text-lg',
  },
  fallback: 'flex items-center justify-center aspect-square h-full w-full font-sans text-muted-foreground',
} as const;

/**
 * Creates consistent table styles.
 */
export const tableStyles = {
  container: 'overflow-x-auto rounded-xl border border-border bg-bg-card',
  table: 'w-full min-w-[840px] text-left text-xs',
  header: 'border-b border-border text-[11px] uppercase tracking-wide text-text-soft',
  headerCell: 'px-4 py-2.5 font-medium',
  row: 'border-b border-border/60 transition-colors last:border-0 hover:bg-bg-card-hover/40',
  cell: 'px-4 py-2.5 text-text-sub',
  emptyState: 'border-t border-dashed border-border px-5 py-12 text-center',
} as const;

/**
 * Creates consistent modal/dialog styles.
 */
export const dialogStyles = {
  overlay: 'fixed inset-0 z-50 bg-black/70',
  content: 'fixed left-1/2 top-1/2 z-50 w-[calc(100%-2rem)] max-w-lg -translate-x-1/2 -translate-y-1/2 max-h-[85vh] overflow-y-auto rounded-xl border border-border bg-card p-6 text-card-foreground shadow-lg',
  header: 'mb-4 flex flex-col gap-1.5 pr-8',
  title: 'text-xs font-semibold text-foreground',
  description: 'text-xs text-muted-foreground',
  footer: 'mt-6 flex flex-col-reverse gap-2 sm:flex-row sm:justify-end',
  close: 'absolute right-4 top-4 rounded-md text-muted-foreground transition-colors hover:text-foreground focus:outline-none focus:ring-2 focus:ring-ring',
} as const;

/**
 * Creates consistent form field styles.
 */
export const formStyles = {
  field: 'space-y-1.5',
  label: 'text-xs font-medium text-muted-foreground',
  input: 'flex h-10 w-full rounded-md border border-input bg-background px-3 py-1 text-xs ring-offset-background placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50',
  textarea: 'flex min-h-[80px] w-full rounded-md border border-input bg-background px-3 py-2 text-xs ring-offset-background placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50',
  select: 'flex h-10 w-full rounded-md border border-input bg-background px-3 py-1 text-xs ring-offset-background focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50',
  error: 'text-xs text-destructive',
  helper: 'text-xs text-muted-foreground',
  group: 'space-y-4',
} as const;

/**
 * Creates consistent loading/skeleton styles.
 */
export const skeletonStyles = {
  base: 'animate-pulse rounded-lg bg-muted',
  text: 'h-4 w-full animate-pulse rounded bg-muted',
  textSm: 'h-3 w-3/4 animate-pulse rounded bg-muted',
  textLg: 'h-5 w-full animate-pulse rounded bg-muted',
  circle: 'animate-pulse rounded-full bg-muted',
  card: 'animate-pulse rounded-xl border border-border bg-card',
  avatar: (size: keyof typeof avatarStyles.sizes = 'md') => `animate-pulse rounded-full bg-muted ${avatarStyles.sizes[size]}`,
  button: 'animate-pulse rounded-md bg-muted h-10 w-24',
  input: 'animate-pulse rounded-md border border-input bg-muted h-10 w-full',
} as const;

/**
 * Creates consistent empty state styles.
 */
export const emptyStateStyles = {
  container: 'rounded-lg border border-dashed border-border p-8 text-center',
  icon: 'mx-auto size-8 text-text-disabled',
  title: 'mt-3 text-sm font-medium text-text-strong',
  description: 'mt-1 text-xs text-text-sub',
  action: 'mt-4',
} as const;

/**
 * Creates consistent tooltip styles.
 */
export const tooltipStyles = {
  content: 'z-50 overflow-hidden rounded-md border border-border bg-popover px-3 py-1.5 text-xs text-popover-foreground shadow-md animate-in fade-in-0 zoom-in-95 data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=closed]:zoom-out-95 data-[side=bottom]:slide-in-from-top-2 data-[side=left]:slide-in-from-right-2 data-[side=right]:slide-in-from-left-2 data-[side=top]:slide-in-from-bottom-2',
} as const;

/**
 * Creates consistent scrollbar styles.
 */
export const scrollbarStyles = {
  thin: 'scrollbar-thin scrollbar-track-transparent scrollbar-thumb-border scrollbar-thumb-muted-foreground/30',
  none: 'scrollbar-none',
} as const;

/**
 * Creates consistent grid layouts.
 */
export const gridLayouts = {
  kpi: 'grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4',
  dashboard: 'grid grid-cols-1 gap-4 lg:grid-cols-2 xl:grid-cols-3',
  twoCol: 'grid grid-cols-1 gap-4 lg:grid-cols-2',
  threeCol: 'grid grid-cols-1 gap-4 lg:grid-cols-3',
  fourCol: 'grid grid-cols-1 gap-4 lg:grid-cols-4',
  sidebar: 'grid grid-cols-[1fr_280px] gap-4 lg:grid-cols-[1fr_320px]',
  form: 'grid grid-cols-1 gap-4 sm:grid-cols-2',
} as const;

/**
 * Utility to create consistent component class names from tokens.
 */
export function createComponentClasses<T extends Record<string, string>>(
  base: string,
  variants: T,
  defaultVariant?: keyof T
) {
  return {
    base,
    variants,
    defaultVariant,
  };
}

/**
 * Type-safe variant getter.
 */
export function getVariantClasses<T extends Record<string, string>>(
  config: { base: string; variants: T; defaultVariant?: keyof T },
  variant?: keyof T
) {
  const { base, variants, defaultVariant } = config;
  const activeVariant = variant ?? defaultVariant;
  return cn(base, activeVariant && variants[activeVariant]);
}

export type {
  ComponentTokens,
  SemanticColors,
} from './tokens';