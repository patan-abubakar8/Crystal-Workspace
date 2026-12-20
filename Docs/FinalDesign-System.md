# Crystal Workspace - Final Design System

**Status:** Authoritative UI foundation
**Product:** Crystal Workspace - Workforce & Operations CRM
**Source:** Crystal Workspace UI Design System

## 1. Product direction

Crystal Workspace is a calm, structured, white-first workforce and operations SaaS.
The interface prioritizes readable data, compact navigation, clear hierarchy, and efficient workflows.

### Design principles

- Use white surfaces over a subtle neutral application canvas.
- Use green as the brand accent, not as a page background.
- Keep decoration minimal: no unnecessary gradients, glass effects, oversized cards, or decorative shadows.
- Preserve clear loading, empty, error, success, disabled, and permission-restricted states.
- Reuse one application shell, header, sidebar, typography, spacing, tokens, and component architecture.
- Keep interactions accessible and responsive across desktop, tablet, and mobile.

## 2. Brand and colour tokens

### Primary green

- `--color-primary`: `#24C360`
- `--color-primary-hover`: `#19A84F`
- `--color-primary-active`: `#12823D`
- `--color-primary-light`: `#EAFBF0`

Primary green scale:

- 50: `#EAFBF0`
- 100: `#D1F5DE`
- 200: `#9BE8B7`
- 300: `#5ED889`
- 500: `#24C360`
- 600: `#19A84F`
- 700: `#12823D`

### Neutral palette

- `--bg-app`: `#F8FAF9`
- `--bg-surface`: `#FFFFFF`
- `--bg-subtle`: `#F0F2F1`
- `--text-primary`: `#17211B`
- `--text-secondary`: `#647067`
- `--text-muted`: `#87928A`
- `--border-default`: `#E5EAE6`
- `--border-strong`: `#D5DDD7`

### Semantic colours

- Success: `#16A34A`
- Warning: `#E9A23B`
- Danger: `#DC5555`
- Information: `#4789DC`

Status colours communicate meaning; readable labels or icons are required.

## 3. Typography

Use Google Sans throughout the application.

- Regular: `400`
- Medium: `500`
- Maximum font weight everywhere: `500`. Semibold/bold styles must remain at `500`; do not use heavier weights.

### Type scale

| Element | Size | Weight |
|---|---:|---:|
| Page heading | 26px | 500 |
| Section heading | 20px | 500 |
| Card heading | 16px | 500 |
| Body | 14px | 400 |
| Secondary text | 13px | 400 |
| Caption/helper | 12px | 400 |
| Button | 14px | 500 |

Use tabular numerals for metrics, amounts, and time values where practical.

## 4. Spacing, sizing, and shape

Use a 4px spacing scale:

- 4px
- 8px
- 12px
- 16px
- 20px
- 24px
- 32px

Radius:

- Small controls: `6px`
- Inputs/buttons: `8px`
- Cards/panels: `12px`
- Larger grouped surfaces: `16px`

Shadows:

- Card: `0 1px 3px rgba(20, 40, 25, 0.05)`
- Dropdown: `0 8px 24px rgba(20, 40, 25, 0.10)`

Prefer borders over shadows for ordinary card separation.

## 5. Application shell

Every authenticated page must use the same shell:

```text
WorkspaceLayout
├── Sidebar
└── MainArea
    ├── AppHeader
    └── PageContent
        ├── PageHeading
        ├── FilterToolbar
        ├── QuickFilters
        └── PageBody
```

### Dimensions

- Expanded sidebar: `228px`
- Collapsed sidebar: `64px`
- Global toolbar: approximately `64px`
- Desktop content padding: `28px-32px`
- Application background: `#F8FAF9`
- Content surfaces: `#FFFFFF`

The global header stays sticky. Sidebar and header must not compete for screen space.

## 6. Sidebar

- Use Lucide icons exclusively.
- Support expanded and collapsed states.
- Show tooltips in collapsed mode.
- Keep labels short and navigation dense.
- Use active items with light-green background and primary-green icon/text.
- Navigation is permission-aware.

Dimensions:

- Navigation item height: `34px-36px`
- Icon size: `17px-18px`
- Icon/label gap: `10px`
- Vertical item gap: `0px-2px`
- Horizontal item padding: `10px`
- Navigation label weight: `400`
- Account profile and sign-out controls belong in the global header, not the sidebar.

The navigation structure is permission-driven and may include:

- Dashboard
- Administration parent: Employees, Departments, Roles & permissions, Design System
- Projects
- Tasks
- Attendance
- Timesheets
- Calendar
- Chats
- Clients
- Documents
- Payroll
- Settings

Do not show modules or actions that the signed-in user is not authorized to use.
Show a parent group only when at least one child is visible, and expand it when one of its pages is active.

## 7. Page-aware global header

The global header is shared by the authenticated shell, but its content is supplied by the active page. Do not show a universal `Workspace / Page` breadcrumb.

- Keep shared shell controls, including mobile navigation, notifications, and the user menu.
- Allow each page to provide its title, contextual search, filters, and actions in the header.
- Use only controls relevant to the active page; do not show a generic create button where no meaningful action exists.
- Employee directory header: `Employees` title and secondary actions on the first row; quick-filter pills (`All`, `Active`, `Inactive`, `Drafts`) on the left of the second row, with employee search, Filters, and New Employee aligned to the right edge.
- Put employee totals in the quick-filter pills; do not add separate KPI cards or duplicate employee-count text.
- Use the full available width for the employee directory. Keep rows-per-page beside the bottom pagination controls.
- Employee cards use a portrait overlapping the top edge of the white card, colored accent shapes behind its sides, and a centered name/title. Keep status, contact/organization details, completion, join date, and actions available. Use a subtle staggered entrance and hover motion, disabled for reduced-motion preferences.
- Department directory follows the same two-row header pattern: `Departments` title with Overview and Export actions above; quick-filter pills (`All`, `Active`, `Inactive`, `Drafts`) on the left, with search, Filters, and New Department on the right. Show department totals in the pills, keep advanced filters (including sort and direction) inside Filters, and place rows-per-page beside bottom pagination.
- Export
- Column visibility/table settings

### Level 4 - quick filters

Use when status/category switching is useful:

- Employees: All, Active, Inactive, On Leave
- Projects: All, Active, Completed, Archived
- Tasks: All, My Tasks, Pending, Completed
- Attendance: All, Present, Absent, Late
- Clients: All, Active, Inactive
- Leaves: All, Pending, Approved, Rejected

Quick filters must be accurate, relevant, and not duplicated elsewhere.

## 8. Component standards

### Buttons

- Primary: green background, white text.
- Secondary: white surface, neutral border, dark text.
- Tertiary/ghost: no strong surface treatment.
- Destructive: semantic danger style.

Include clear hover, focus, active, disabled, and loading states.

### Inputs and forms

- Visible label above each field.
- Consistent height, border, radius, and spacing.
- Inline helper text and validation messages.
- Required/optional fields are explicit.
- Keyboard focus is visible.
- Preserve values after validation failures.

### Cards

- White surface on neutral application canvas.
- `12px` radius.
- Subtle border.
- Shadow only when elevation is meaningful.
- Avoid separate cards for every small statistic.

### Tables

- Shared table primitive.
- Clear sortable headers.
- Consistent row height and cell padding.
- Numeric values aligned consistently.
- Support hover, selected, loading, empty, and error states.
- Keep row actions predictable.
- Use an intentional mobile presentation or controlled horizontal scrolling.

### Badges

- Success: completed or approved.
- Warning: pending or in progress.
- Danger: overdue or rejected.
- Information: informational.
- Neutral: draft or archived.

Always include readable status text.

### Modals, drawers, menus, and popovers

- Shared surface, border, radius, shadow, and spacing.
- Predictable title and action positions.
- Modals for focused tasks.
- Drawers for longer contextual workflows.
- Consistent close and keyboard behavior.

## 9. Interaction states

Every reusable component and page must account for:

- Default
- Hover
- Focus
- Active/selected
- Disabled
- Loading
- Empty
- Error
- Success

Additional rules:

- Confirm destructive actions.
- Prevent duplicate submissions.
- Show clear success feedback.
- Use skeletons or appropriate loading indicators.
- Show useful empty states with a relevant next action.
- UI permission hiding does not replace server authorization.

## 10. Responsive behavior

### Desktop

- Expanded sidebar by default.
- Full global toolbar and page controls.
- Tables use available horizontal space.

### Tablet

- Sidebar may default to collapsed.
- Page heading and primary action remain accessible.
- Contextual controls wrap or move into overflow.

### Mobile

- Compact navigation.
- Stack heading and actions.
- Filters use a drawer or panel.
- Quick filters scroll horizontally.
- Forms remain usable at narrow widths.
- Tables use a deliberate mobile layout or horizontal scrolling.

## 11. Accessibility

- Use semantic HTML and correct control roles.
- Support keyboard navigation.
- Maintain visible focus indicators.
- Give icon-only controls labels and tooltips.
- Maintain accessible text/control contrast.
- Do not communicate status by colour alone.
- Respect reduced-motion preferences.
- Use comfortable touch targets.

## 12. Central implementation tokens

Components must consume centralized tokens rather than arbitrary colours or spacing:

```css
:root {
  --color-primary: #24C360;
  --color-primary-hover: #19A84F;
  --color-primary-active: #12823D;
  --color-primary-light: #EAFBF0;

  --bg-app: #F8FAF9;
  --bg-surface: #FFFFFF;
  --bg-subtle: #F0F2F1;

  --text-primary: #17211B;
  --text-secondary: #647067;
  --text-muted: #87928A;

  --border-default: #E5EAE6;
  --border-strong: #D5DDD7;

  --font-family: "Google Sans", sans-serif;
  --font-regular: 400;
  --font-medium: 500;

  --radius-sm: 6px;
  --radius-md: 8px;
  --radius-lg: 12px;
  --radius-xl: 16px;

  --shadow-card: 0 1px 3px rgba(20, 40, 25, 0.05);
  --shadow-dropdown: 0 8px 24px rgba(20, 40, 25, 0.10);
}
```

Load Google Sans with weights `400` and `500`, then inherit it globally.

## 13. Component architecture

Suggested authoritative structure:

```text
src/
  components/
    ui/
    layout/
  design-system/
    tokens
    components
    utils
    DesignSystemProvider
  theme/
    globals.css
```

The exact folders may adapt to the existing repository, but shared primitives and tokens remain centralized.

## 14. Dashboard page requirements

Dashboard is the first module implementation under this design system.

Required composition:

1. Page heading: `{Full Name}'s Dashboard`, styled consistently with other page titles, plus current date/context.
2. Compact summary cards for attendance, leave, tasks, and working hours.
3. Attendance overview with a readable month calendar.
4. Leave balance and recent actions.
5. Notifications and actionable pending items.
6. Primary time action:
   - `Clock In` before the first punch.
   - `Clock Out` while clocked in.

Dashboard rules:

- No large blue/green decorative hero.
- Prefer white cards and subtle neutral surfaces.
- Use the primary green only for the main action and positive emphasis.
- Calendar statuses use semantic colours and text labels.
- The current attendance time is prominent but compact.
- On mobile, summary cards stack and calendar controls remain usable.

## 15. Implementation sequence

1. Centralize the brand and neutral tokens.
2. Apply the shared application shell.
3. Implement the compact Lucide sidebar.
4. Implement the shared global toolbar.
5. Build shared UI primitives.
6. Restyle Dashboard.
7. Then proceed page by page through Employees, Departments, Projects, Tasks, Attendance, Leaves, Roles, and Settings.

## 16. Definition of done

- Google Sans 400/500 is loaded globally.
- Brand and neutral tokens are centralized.
- The CRM uses a fixed white/light theme with no dark-mode toggle or persisted theme preference.
- Sidebar is compact and responsive.
- Global header is consistent.
- Dashboard follows the page requirements.
- Shared buttons, inputs, cards, badges, tables, dialogs, menus, and skeleton states are reused.
- Focus, loading, empty, error, and success states are present.
- Pages do not introduce inconsistent module-specific visual systems.

**Core rule:** Every module must look and behave like one coherent Crystal Workspace CRM.
