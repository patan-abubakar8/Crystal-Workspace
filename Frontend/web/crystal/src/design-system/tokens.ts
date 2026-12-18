/**
 * Crystal Workspace Design System Tokens
 * Single source of truth for all design tokens used across the application.
 * These tokens map directly to CSS variables defined in globals.css.
 */

// ============================================
// COLOR TOKENS
// ============================================

/** Semantic color roles - used by components */
export const semanticColors = {
  // Backgrounds
  background: {
    base: 'var(--bg-base)',
    surface: 'var(--bg-surface)',
    sidebar: 'var(--bg-sidebar)',
    card: 'var(--bg-card)',
    cardHover: 'var(--bg-card-hover)',
    topbar: 'var(--bg-topbar)',
  },

  // Text
  text: {
    strong: 'var(--text-strong)',
    sub: 'var(--text-sub)',
    soft: 'var(--text-soft)',
    disabled: 'var(--text-disabled)',
    onPrimary: 'var(--primary-foreground)',
    onDestructive: 'var(--destructive-foreground)',
  },

  // Borders
  border: {
    default: 'var(--border-default)',
    active: 'var(--border-active)',
    input: 'var(--input)',
    focus: 'var(--ring)',
  },

  // Brand
  brand: {
    ink: 'var(--brand-ink)',
    mint: 'var(--brand-mint)',
    mintSoft: 'var(--brand-mint-soft)',
    sky: 'var(--brand-sky)',
  },

  // Accents
  accent: {
    blue: 'var(--accent-blue)',
    purple: 'var(--accent-purple)',
    cyan: 'var(--accent-cyan)',
    green: 'var(--accent-green)',
    yellow: 'var(--accent-yellow)',
    red: 'var(--accent-red)',
    orange: 'var(--accent-orange)',
  },

  // Status colors (semantic - for states, not branding)
  status: {
    success: {
      bg: 'var(--success-bg, rgba(34, 197, 94, 0.15))',
      fg: 'var(--success-fg, #22C55E)',
      border: 'var(--success-border, rgba(34, 197, 94, 0.3))',
    },
    warning: {
      bg: 'var(--warning-bg, rgba(245, 158, 11, 0.15))',
      fg: 'var(--warning-fg, #F59E0B)',
      border: 'var(--warning-border, rgba(245, 158, 11, 0.3))',
    },
    info: {
      bg: 'var(--info-bg, rgba(6, 182, 212, 0.15))',
      fg: 'var(--info-fg, #06B6D4)',
      border: 'var(--info-border, rgba(6, 182, 212, 0.3))',
    },
    destructive: {
      bg: 'var(--destructive-bg, rgba(232, 75, 75, 0.15))',
      fg: 'var(--destructive-fg, #E84B4B)',
      border: 'var(--destructive-border, rgba(232, 75, 75, 0.3))',
    },
    muted: {
      bg: 'var(--muted-bg, var(--muted))',
      fg: 'var(--muted-fg, var(--muted-foreground))',
      border: 'var(--muted-border, var(--border))',
    },
  },

  // shadcn/ui semantic tokens (HSL format for Tailwind)
  ui: {
    background: 'hsl(var(--background))',
    foreground: 'hsl(var(--foreground))',
    card: 'hsl(var(--card))',
    cardForeground: 'hsl(var(--card-foreground))',
    popover: 'hsl(var(--popover))',
    popoverForeground: 'hsl(var(--popover-foreground))',
    primary: 'hsl(var(--primary))',
    primaryForeground: 'hsl(var(--primary-foreground))',
    secondary: 'hsl(var(--secondary))',
    secondaryForeground: 'hsl(var(--secondary-foreground))',
    muted: 'hsl(var(--muted))',
    mutedForeground: 'hsl(var(--muted-foreground))',
    accent: 'hsl(var(--accent))',
    accentForeground: 'hsl(var(--accent-foreground))',
    destructive: 'hsl(var(--destructive))',
    destructiveForeground: 'hsl(var(--destructive-foreground))',
    border: 'hsl(var(--border))',
    input: 'hsl(var(--input))',
    ring: 'hsl(var(--ring))',
  },
} as const;

// ============================================
// TYPOGRAPHY TOKENS
// ============================================

export const typography = {
  fontFamily: {
    sans: "'Google Sans', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif",
    mono: "'JetBrains Mono', ui-monospace, SFMono-Regular, monospace",
  },

  fontSize: {
    xs: ['0.75rem', { lineHeight: '1.4' }],     // 12px
    sm: ['0.8125rem', { lineHeight: '1.5' }],   // 13px
    base: ['0.875rem', { lineHeight: '1.6' }],  // 14px
    lg: ['1rem', { lineHeight: '1.6' }],        // 16px
    xl: ['1.125rem', { lineHeight: '1.5' }],    // 18px
    '2xl': ['1.25rem', { lineHeight: '1.4' }],  // 20px
    '3xl': ['1.5rem', { lineHeight: '1.3' }],   // 24px
    '4xl': ['2rem', { lineHeight: '1.2' }],     // 32px
    '5xl': ['2.5rem', { lineHeight: '1.1' }],   // 40px
    '6xl': ['3rem', { lineHeight: '1.1' }],     // 48px
    '7xl': ['3.5rem', { lineHeight: '1.1' }],   // 56px
  },

  fontWeight: {
    normal: '400',
    medium: '500',
    semibold: '500',
    bold: '500',
  },

  letterSpacing: {
    tight: '-0.02em',
    normal: '0',
    wide: '0.02em',
    wider: '0.1em',
  },
} as const;

// ============================================
// SPACING TOKENS
// ============================================

export const spacing = {
  0: '0',
  1: '0.25rem',   // 4px
  2: '0.5rem',    // 8px
  3: '0.75rem',   // 12px
  4: '1rem',      // 16px
  5: '1.25rem',   // 20px
  6: '1.5rem',    // 24px
  8: '2rem',      // 32px
  10: '2.5rem',   // 40px
  12: '3rem',     // 48px
  16: '4rem',     // 64px
  20: '5rem',     // 80px
  24: '6rem',     // 96px
} as const;

// ============================================
// BORDER RADIUS TOKENS
// ============================================

export const borderRadius = {
  none: '0',
  sm: 'calc(var(--radius) - 4px)',   // 4px
  md: 'calc(var(--radius) - 2px)',   // 6px
  lg: 'var(--radius)',                // 8px
  xl: '1rem',                         // 16px
  '2xl': '1.5rem',                    // 24px
  full: '9999px',
} as const;

// ============================================
// SHADOW TOKENS
// ============================================

export const shadows = {
  none: 'none',
  sm: '0 1px 2px 0 rgba(15, 23, 42, 0.05)',
  base: '0 4px 20px -2px rgba(15, 23, 42, 0.05)',
  md: '0 10px 40px -10px rgba(15, 23, 42, 0.08)',
  lg: '0 24px 60px -12px rgba(15, 23, 42, 0.12)',
  xl: '0 32px 80px -16px rgba(15, 23, 42, 0.15)',
  inner: 'inset 0 2px 4px 0 rgba(15, 23, 42, 0.06)',
  focus: '0 0 0 2px hsl(var(--ring))',
} as const;

// ============================================
// TRANSITION TOKENS
// ============================================

export const transitions = {
  fast: '150ms cubic-bezier(0.4, 0, 0.2, 1)',
  base: '200ms cubic-bezier(0.4, 0, 0.2, 1)',
  slow: '300ms cubic-bezier(0.4, 0, 0.2, 1)',
  spring: '550ms cubic-bezier(0.22, 1, 0.36, 1)',
} as const;

// ============================================
// Z-INDEX TOKENS
// ============================================

export const zIndex = {
  hide: -1,
  base: 0,
  dropdown: 100,
  sticky: 200,
  fixed: 300,
  modalBackdrop: 400,
  modal: 500,
  popover: 600,
  tooltip: 700,
  toast: 800,
} as const;

// ============================================
// BREAKPOINT TOKENS
// ============================================

export const breakpoints = {
  sm: '640px',
  md: '768px',
  lg: '1024px',
  xl: '1280px',
  '2xl': '1536px',
} as const;

// ============================================
// CONTAINER TOKENS
// ============================================

export const container = {
  maxWidth: '72rem', // 1152px
  padding: {
    default: '1.5rem', // 24px
    sm: '1.5rem',
    lg: '2rem',       // 32px
  },
} as const;

// ============================================
// COMPONENT TOKENS
// ============================================

export const componentTokens = {
  button: {
    height: {
      sm: '2.25rem',   // 36px
      md: '2.5rem',    // 40px
      lg: '2.75rem',   // 44px
      icon: '2.5rem',  // 40px
    },
    padding: {
      sm: '0 0.75rem',
      md: '0 1rem',
      lg: '0 1.5rem',
    },
    fontSize: {
      sm: '0.75rem',
      md: '0.8125rem',
      lg: '0.875rem',
    },
    borderRadius: 'var(--radius)',
  },

  input: {
    height: '2.5rem', // 40px
    padding: '0 0.75rem',
    fontSize: '0.8125rem',
    borderRadius: 'calc(var(--radius) - 2px)',
    borderWidth: '1px',
  },

  card: {
    borderRadius: '1rem', // 16px
    padding: '1.5rem',    // 24px
    borderWidth: '1px',
    shadow: shadows.base,
  },

  badge: {
    height: '1.25rem',    // 20px
    padding: '0 0.625rem',
    fontSize: '0.75rem',
    borderRadius: '9999px',
  },

  avatar: {
    size: {
      xs: '1.5rem',   // 24px
      sm: '2rem',     // 32px
      md: '2.5rem',   // 40px
      lg: '3rem',     // 48px
      xl: '4rem',     // 64px
    },
  },

  sidebar: {
    width: {
      expanded: '16.25rem',  // 260px
      collapsed: '4.75rem',  // 76px
      mobile: '18rem',       // 288px
    },
    headerHeight: '4rem',    // 64px
  },

  topbar: {
    height: '3.5rem', // 56px
    mobileHeight: '4rem', // 64px
  },
} as const;

// ============================================
// ANIMATION TOKENS
// ============================================

export const animations = {
  fadeIn: 'fadeIn 200ms ease-out',
  fadeOut: 'fadeOut 150ms ease-in',
  slideUp: 'slideUp 300ms cubic-bezier(0.22, 1, 0.36, 1)',
  slideDown: 'slideDown 300ms cubic-bezier(0.4, 0, 0.2, 1)',
  scaleIn: 'scaleIn 200ms cubic-bezier(0.22, 1, 0.36, 1)',
  spin: 'spin 1s linear infinite',
  pulse: 'pulse 2s cubic-bezier(0.4, 0, 0.6, 1) infinite',
  bounce: 'bounce 1s infinite',
} as const;

// ============================================
// EXPORT ALL TOKENS
// ============================================

export const tokens = {
  colors: semanticColors,
  typography,
  spacing,
  borderRadius,
  shadows,
  transitions,
  zIndex,
  breakpoints,
  container,
  components: componentTokens,
  animations,
} as const;

export type Tokens = typeof tokens;
export type SemanticColors = typeof semanticColors;
export type Typography = typeof typography;
export type Spacing = typeof spacing;
export type BorderRadius = typeof borderRadius;
export type Shadows = typeof shadows;
export type Transitions = typeof transitions;
export type ZIndex = typeof zIndex;
export type Breakpoints = typeof breakpoints;
export type ComponentTokens = typeof componentTokens;
export type Animations = typeof animations;