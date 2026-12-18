/**
 * Design system configuration - customize these values to match your brand
 */
export const designSystemConfig = {
  name: 'Crystal Workspace',
  version: '1.1.0',
  description: 'Professional design system for Crystal Workspace HR platform',

  fonts: {
    sans: "'Google Sans', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif",
    mono: "'JetBrains Mono', ui-monospace, SFMono-Regular, monospace",
    loadGoogleFonts: true,
  },

  cssVariablePrefix: '',
  borderRadius: '0.5rem',

  animations: {
    enabled: true,
    respectReducedMotion: true,
  },

  a11y: {
    focusRing: true,
    focusRingOffset: 2,
    skipLinks: true,
  },
} as const;

export type DesignSystemConfig = typeof designSystemConfig;

export * from './components';
export * from './tokens';
export {
  focusRing,
  disabledState,
  transitionUtils,
  textStyles,
  spacingUtils,
  layout,
  interactive,
  cardVariants,
  avatarStyles,
  tableStyles,
  dialogStyles,
  formStyles,
  skeletonStyles,
  emptyStateStyles,
  tooltipStyles,
  scrollbarStyles,
  gridLayouts,
  createComponentClasses,
  getVariantClasses,
} from './utils';
