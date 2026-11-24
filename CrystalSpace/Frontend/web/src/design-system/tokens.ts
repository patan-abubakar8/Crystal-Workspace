export const colorFamilies = [
  { name: 'Primary', prefix: 'primary', shades: ['lighter', 'light', 'main', 'dark', 'darker'] },
  { name: 'Info', prefix: 'info', shades: ['lighter', 'light', 'main', 'dark', 'darker'] },
  { name: 'Success', prefix: 'success', shades: ['lighter', 'light', 'main', 'dark', 'darker'] },
  { name: 'Warning', prefix: 'warning', shades: ['lighter', 'light', 'main', 'dark', 'darker'] },
  { name: 'Error', prefix: 'error', shades: ['lighter', 'light', 'main', 'dark', 'darker'] },
  { name: 'Neutral', prefix: 'neutral', shades: ['50', '100', '200', '400', '600', '800', '900'] },
] as const;

export const typographyTokens = [
  ['Display', '--ds-text-display'],
  ['Heading 1', '--ds-text-h1'],
  ['Heading 2', '--ds-text-h2'],
  ['Heading 3', '--ds-text-h3'],
  ['Heading 4', '--ds-text-h4'],
  ['Body large', '--ds-text-body-lg'],
  ['Body', '--ds-text-body'],
  ['Caption', '--ds-text-caption'],
  ['Small', '--ds-text-small'],
] as const;

export const spacingTokens = ['0', '1', '2', '3', '4', '6', '8', '10', '12', '14'] as const;
export const radiusTokens = ['0', '1', '2', '3', '4', '6', '8', '10', '14', 'full'] as const;

export const shadowTokens = [
  ['Card', '--ds-shadow-card'],
  ['Dialog', '--ds-shadow-dialog'],
  ['Dropdown', '--ds-shadow-dropdown'],
  ['Navigation', '--ds-shadow-navigation'],
] as const;
