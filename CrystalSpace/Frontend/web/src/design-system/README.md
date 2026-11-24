# CrystalSpace design system

The design system is an opt-in shared UI layer. It does not replace existing module styles or business logic.

## Importing components

```tsx
import { Button, Calendar, Card, DropdownMenu, Toast } from '../../design-system';
```

The public barrel is `src/design-system/index.ts`. Components are typed React controls; use controlled values for inputs, selection, tabs, and dates. Calendar accepts `Date` values and optional min/max/disabled dates. Dropdown items use an explicit `onSelect` callback. Dialog handles Escape, outside dismissal, initial focus, focus trapping, and focus restoration.

## Foundations

`theme.css` owns the `--ds-*` CSS custom properties: semantic palettes, typography, 4px spacing scale, radius, elevation, semantic surfaces, focus, motion, breakpoints, icon sizes, and stacking order. The existing app theme is not overridden. Dark mode maps semantic surface, text, border, focus, and elevation tokens when `[data-theme='dark']` is active.

## Shared components

Atoms include buttons, avatars, badges, text inputs, currency inputs, textareas, checkbox, radio, switch, select, multiselect, segmented controls, status, tooltip, spinner, progress, rating, skeleton, divider, chips, links, and calendar/date inputs. Common patterns include form fields, search, tabs, empty states, pagination, toast notifications, dropdown menus, cards, and accessible dialogs. Organisms include account and filter panels, content cards, order summaries, search/filter toolbars, notification centers, data tables, page headers, and responsive navigation patterns.

## Showcase and integration

The authenticated application serves the component and token showcase at `/design-system`, also available in the sidebar. Search filters the showcase categories, anchors navigate to sections, examples are interactive, and code/color values have copy actions with visible permission failures.

The Departments module imports the shared button, card, search, input, textarea, empty-state, dropdown, and toast components. Calendar is intentionally not forced into the department forms, which have no date-entry workflow. Existing `core/ui` exports remain available to avoid disrupting other modules.

## Implementation progress

- Foundations: semantic color families, type, spacing, radius, elevation, surfaces, focus, motion, breakpoints, icon sizes, and stacking tokens.
- Shared components: reusable typed controls, molecules, dialogs, calendar/dropdown, and common organism patterns.
- Showcase: authenticated `/design-system` route and sidebar entry.
- Adoption: Departments page migrated to shared controls without changing its API calls, permissions, or CRUD flows.
- Validation: `npm run build` succeeds. The existing bundle-size warning and baseline Oxlint warnings remain.
