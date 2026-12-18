# Design System — Crystal Workspace

Shared visual language for the Crystal Workspace landing page, login experience, and authenticated CRM. The public pages establish the brand; the CRM applies the same palette and typography through semantic tokens, with denser layouts for day-to-day operations.

---

## 1. Color Palette

### Background & Surface Colors
| Token | Hex | Usage |
|---|---|---|
| `bg-base` | `#FFFFFF` | Outermost page canvas |
| `bg-surface` | `#F8FAFC` | Soft section containers, feature showcase cards, CTA banner, heatmap card |
| `bg-card` | `#FFFFFF` | Elevated inner UI cards, pricing cards, floating hero cards, integration icon tiles |
| `bg-card-subtle` | `#F1F5F9` | Muted icon wells, secondary pills, table/chart tracks |
| `aura-mint` | `#DCFCE7` | Soft radial gradient glow (`rgba(134, 239, 172, 0.38)`) behind hero & sections |
| `aura-sky` | `#E0F2FE` | Soft radial gradient glow (`rgba(125, 211, 252, 0.32)`) behind hero & sections |
| `aura-lavender` | `#F3E8FF` | Subtle accent gradient tint (`rgba(216, 180, 254, 0.22)`) |

### Text Colors
| Token | Hex | Usage |
|---|---|---|
| `text-primary` | `#111827` | Main hero headlines, section headings, card titles, pricing figures |
| `text-secondary` | `#4B5563` | Subtitles, card descriptions, nav links, feature list items |
| `text-muted` | `#6B7280` | Captions, billing intervals (`/ month`), metadata, footer copyright |
| `text-eyebrow` | `#16A34A` | Uppercase micro-labels (`#IMPACT`, `#POWERFUL FEATURES`, `#PRICING PLAN`) |

### Brand & Accent Colors
| Token | Hex | Usage |
|---|---|---|
| `accent-mint` | `#22C55E` | Primary brand mark, active heatmap cells, positive metric badges, checkmarks |
| `accent-emerald` | `#10B981` | Secondary green accent, status indicators, chart highlights |
| `accent-mint-soft` | `#DCFCE7` | Soft mint icon backgrounds, active badge pills |
| `accent-sky` | `#38BDF8` | Analytics chart bars/areas, secondary module icons |
| `accent-amber` | `#F59E0B` | 5-star review badges, warning/highlight accents |
| `accent-coral` | `#FB7185` | Donut/pie chart segment accents |

### Interactive & Border Colors
| Token | Hex | Usage |
|---|---|---|
| `btn-primary-bg` | `#111827` | Primary pill CTA buttons (`Start Free Trial`, `Select This Plan`, `Subscribe`) |
| `btn-primary-hover` | `#1F2937` | Primary button hover state |
| `btn-primary-text` | `#FFFFFF` | Primary button label & arrow icon |
| `btn-secondary-bg` | `#FFFFFF` | Secondary outlined pill button (`Explore Features`) |
| `btn-secondary-border` | `#E5E7EB` | Secondary button & card hairline border |
| `border-default` | `#E5E7EB` | Card borders, pricing card outlines, section dividers |
| `border-subtle` | `#F1F5F9` | Inner card dividers and row separators |

### Inner CRM Token Mapping
The authenticated app uses the same colors through shared CSS variables and Tailwind semantic utilities. Keep feature code on these tokens instead of copying landing-page hex values into CRM screens.

| CRM token | Light value | Use |
|---|---|---|
| `bg-base` | `#FFFFFF` | App canvas and primary surfaces |
| `bg-surface` | `#F8FAFC` | Workspace canvas behind cards |
| `bg-card` | `#FFFFFF` | Sidebar, dialogs, and content cards |
| `bg-card-hover` | `#F8FAFC` | Hover and muted control surfaces |
| `text-strong` | `#111827` | Headings, primary labels, and primary button fill |
| `text-sub` | `#4B5563` | Body copy and secondary controls |
| `text-soft` | `#6B7280` | Metadata and supporting labels |
| `border-default` | `#E5E7EB` | Input, card, and divider borders |
| `primary` / `ring` | `#22C55E` | Brand accent, progress, selected states, and focus rings |
| `secondary` | `#F1F5F9` | Quiet controls and selected backgrounds |

Primary CRM actions use the landing page's near-black fill with a white label. Mint remains the interactive and positive accent; it is not used as the default button fill. Status colors (success, warning, info, destructive, muted) remain semantic and must not be repurposed as brand colors.

---

## 2. Typography

### Font Family
- **Primary:** `'Google Sans', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif`
- **Monospace:** `'JetBrains Mono', ui-monospace, SFMono-Regular, monospace`

### Type Scale
| Token | Size | Weight | Line Height | Usage |
|---|---|---|---|---|
| `text-hero` | `44–56px` | `600` (SemiBold) | `1.12` | Hero headline (`tracking-tight`) |
| `text-section` | `32–40px` | `600` (SemiBold) | `1.18` | Section headings (`Unlock the Power of Crystal`, `Plans for Every Budget`) |
| `text-eyebrow` | `11px` | `600` (SemiBold) | `1.4` | Uppercase hashtag/category labels (`tracking-wider`) |
| `text-card-title` | `18–20px` | `600` (SemiBold) | `1.35` | Feature card titles, plan names, split-section subheadings |
| `text-price` | `36–40px` | `700` (Bold) | `1.1` | Pricing figures (`$29`, `$79`, `$199`) |
| `text-body-lg` | `15–16px` | `400` (Regular) | `1.6` | Hero & section subtitles |
| `text-body` | `14px` | `400` (Regular) | `1.6` | Card body copy, feature list items, testimonial quotes |
| `text-nav` | `13–14px` | `500` (Medium) | `1.4` | Top navbar links & pill buttons |
| `text-meta` | `12px` | `400–500` | `1.4` | Badges, timestamps, captions, footer links |

---

## 3. Layout & Section Structure

### Page Rhythm
- **Max Content Width:** `1152px` (`max-w-6xl`) centered with `px-4 sm:px-6`
- **Section Vertical Spacing:** `py-20 lg:py-28`
- **Aura Backdrop:** Soft blurred pastel radial gradients (`blur-3xl`, `opacity-50`–`70`) layered behind the Hero, Integrations, Testimonial, and Bottom CTA sections on a `#FFFFFF` canvas.

### Macro Sections (Top to Bottom)
1. **Top Navigation Bar:** Frosted white bar (`bg-white/80 backdrop-blur-md border-b border-gray-100`) with brand logo left, 4 centered links, and right-side actions (`Sign In` + dark pill `Get Started`).
2. **Hero Section:**
   - Centered eyebrow pill + large Google Sans headline + concise subtitle.
   - Dual pill CTAs: `#111827` primary pill + `#FFFFFF` bordered secondary pill.
   - **3-Column Showcase:** Left floating metric/avatar card + Center elevated workspace device/dashboard preview + Right floating 5-star trust card.
   - **Trusted By Strip:** Muted monochrome partner/team logos below the showcase.
3. **Impact & Visual Split Section:**
   - Left column: Eyebrow, heading, description, and 2 bold KPI stats (`2,000+` Teams, `99.9%` Uptime).
   - Right column: `#F8FAFC` rounded-3xl container housing an elevated white activity/attendance heatmap card with mint-green circular dots.
4. **Feature Showcase (2-Column Bento + Module Grid):**
   - Centered eyebrow + heading + subtitle.
   - 2 large `#F8FAFC` `rounded-3xl` cards with embedded crisp white UI previews (Goal & Task Tracking, Workforce Analytics).
   - Clean 3-column grid for core Crystal modules (Projects, Employees, Leaves, Expenses, Payroll, RBAC).
5. **Seamless Integrations Grid:**
   - Centered eyebrow + heading + subtitle.
   - 2 rows of `64x64px` (`rounded-2xl`) white icon tiles with `1px solid #E5E7EB` border and soft shadow.
6. **Pricing Section:**
   - Centered eyebrow + heading + Monthly/Yearly pill toggle.
   - 3-column pricing cards (`rounded-2xl`, `#FFFFFF` / `#F8FAFC`), bold price, full-width `#111827` pill CTA button with arrow circle, and checkmarked feature list.
7. **Testimonial Section:**
   - Centered 5 amber stars, platform label, large quote in `Google Sans`, and author avatar + name + title.
8. **Newsletter / Final CTA Banner:**
   - `#F8FAFC` `rounded-3xl` card with subtle mint/sky aura, left-aligned copy + email/CTA action, right-aligned crisp preview card.
9. **Footer:**
   - Crisp white footer with `1px solid #E5E7EB` top border, 4-column links, compliance badges, and copyright bar.

---

## 4. Border Radius & Elevation

| Token | Value | Usage |
|---|---|---|
| `radius-pill` | `9999px` | Primary/secondary buttons, eyebrow badges, status pills, avatars |
| `radius-xl` | `16px` (`rounded-2xl`) | Inner UI cards, pricing cards, integration tiles |
| `radius-2xl` | `24px` (`rounded-3xl`) | Large bento feature containers, heatmap wrapper, CTA banner |
| `shadow-card` | `0 4px 20px -2px rgba(15, 23, 42, 0.05)` | Floating hero cards, embedded UI previews, and restrained CRM card elevation |
| `shadow-showcase` | `0 24px 60px -12px rgba(15, 23, 42, 0.12)` | Center hero workspace mockup |

## 5. Inner CRM Foundation

The CRM inherits the public brand colors and Google Sans typography, but keeps its own information density and interaction scale.

- **Canvas and shell:** use `bg-bg-surface` for the workspace canvas and `bg-bg-card` surfaces for navigation, cards, and dialogs. Separate them with `border-border`; avoid large decorative gradients behind data-heavy screens.
- **Typography:** use the shared Google Sans stack. Page titles are typically 20–28px/600, card titles 14–16px/600, body and control text 12–14px, and metadata 11–12px. Keep dense tables readable and avoid applying the public site's oversized hero scale inside the CRM.
- **Actions:** primary buttons use near-black (`text-strong`) with the base surface color as text in light mode, and invert with the theme in dark mode; secondary actions are white or muted with a border. Mint is reserved for focus, selected/progress states, and positive emphasis.
- **Controls:** use consistent 40px control height, restrained rounded corners, and the shared green focus ring. Disabled controls use the disabled text token and reduced opacity.
- **Cards:** use semantic card surfaces, a subtle 1px border, 12–16px radius, and restrained elevation. Do not hard-code white backgrounds; cards must follow the selected theme.
- **Data states:** loading, empty, error, and status badges retain the module conventions below. Use semantic success, warning, info, destructive, and muted tokens rather than the brand accent to communicate state.
- **Dark mode:** the existing theme toggle applies the same hierarchy to dark surfaces and text. Define colors in both theme token sets and use semantic utilities so cards, controls, borders, and focus states remain legible.

### Shared CRM primitives

| Primitive | Convention |
|---|---|
| `Button` | Near-black default action, outlined/quiet secondary actions, semantic destructive action; visible keyboard focus |
| `Card` | Theme-aware card surface, subtle border and shadow, no inline fixed background color |
| `Input` / `Label` | Shared semantic foreground, border, muted placeholder, and focus ring |
| `Badge` | Semantic state colors; brand green only for positive or selected states |

---

## 6. Employee Module UI

The workforce module lives inside the authenticated app shell and uses the shared semantic tokens
(`bg-base`, `bg-card`, `bg-surface`, `bg-card-hover`, `border`, `text-strong`, `text-sub`,
`text-soft`, `primary`) defined above.

### Page patterns
| Screen | Layout |
|---|---|
| Workforce dashboard | Full-width KPI row (8 tiles, `rounded-xl border bg-bg-card`, label in `text-[10px] uppercase tracking-wide text-text-soft`, value in `text-base font-semibold text-text-strong`), then a 12-column grid: distributions and attention lists in `Card`, joiners/birthdays/anniversaries in narrow cards |
| Directory | Summary strip → toolbar (search, sort, view toggle, filters, page size) → responsive 1/2/3-column card grid or dense list → pagination footer. Selection enables a floating bulk-action bar |
| Creation wizard | Two-column `lg:grid-cols-[minmax(0,1fr)_280px]`: form card left, guidance rail right (completion meter, tips, duplicate check). Step header uses numbered pills, cyan-emerald gradient for the completion bar |
| Profile | Identity header card with avatar, status badge, meta grid and lifecycle actions → horizontally scrollable tab strip → tab content cards |

### Component conventions
- Status badges reuse `EmployeeStatusBadge`: success for Active/Confirmed, warning for Probation/
  Onboarding/NoticePeriod, destructive for Suspended/Terminated/Resigned, muted for Draft/Exited.
- Tables inside profile tabs use `text-[10px] uppercase` headers and `text-xs` body cells with
  `border-border/60` row separators; horizontal scroll is contained by `overflow-x-auto` with a
  `min-w-[…]` table.
- Loading states are skeleton rows (`animate-pulse rounded-lg bg-bg-card-hover`), never spinners for
  page-level content. Empty states use a dashed `border-border` panel with a title and one hint line.
- Restricted data renders an amber `ShieldAlert` panel instead of hiding the section, so users learn
  why the content is unavailable.
- Metric tiles and summary blocks stay square (`rounded-lg`/`rounded-xl`) while primary containers
  use `rounded-2xl`, matching the shell's card hierarchy.
- All icons come from `lucide-react` at `size-3.5`–`size-4`; the app rail requires a `title` for
  icon-only navigation entries.

### Phase 2 surfaces
| Surface | Pattern |
|---|---|
| Document upload dialog | Segmented `Upload file` / `External link` switch (`rounded-lg border p-1`, active segment `bg-text-strong text-bg-base`), dashed-border label acting as the file picker with the selected filename and KB size, then the shared title/category/expiry/notes fields |
| Documents table | Adds an authenticated download icon for stored files and a rose `Trash2` delete action; external links keep the `ExternalLink` anchor |
| Compensation revision dialog | Effective date and currency row, 8 component inputs in a two-column grid, a bordered summary strip showing live gross and net, then the reason field |
| Revision list | Each window keeps the `Active`/`Previous` badge and gains pencil and trash ghost buttons for `payroll.manage` holders |
| Onboarding tab | Header buttons `Start onboarding` / `Start offboarding`, then one bordered block per run: kind, status badge, `n/m done`, due date and a 1.5px `bg-primary` progress bar, followed by the item list |
| Checklist item | Round `CheckCircle2` toggle (emerald when complete, line-through title), required marker in rose, `category · owner · due · signed off by` meta line, trash action |

Checklist progress bars use `bg-bg-card-hover` track with `bg-primary` fill; status uses `success`
when completed and `info` while in progress, matching the status-badge palette.

---

## 7. Department Module UI

The department module reuses the app shell tokens and the employee-module card hierarchy
(`rounded-2xl` containers, `rounded-xl` tiles, `text-xs` body copy, `text-[11px]` meta lines).

### Page patterns
| Screen | Layout |
|---|---|
| Overview (`/departments/dashboard`) | KPI grid (8 tiles, same `KpiCard` pattern as the workforce dashboard) → two-column row of “Largest departments” bars and “Needs attention” list with category badges → two-column row of recently created departments and the activity feed |
| Directory (`/departments`) | Title and action row (Overview, Hierarchy, Export, New department) → four-column filter row (search, status, category, sort + direction) → checkbox strip (include archived, only without a head, total count) → dense `min-w-[840px]` table → pagination footer |
| Teams tab (`/departments/:id`) | Header with `Add team` → one bordered card per team: name plus status badge, `code · led by … · n members`, and ghost actions `Members` / `Edit` / `Archive` or `Restore` |
| Profile (`/departments/:departmentId`) | Breadcrumb → identity card (logo tile, name, status and archived badges, code/category line, meta with headcount, teams, location, email) with action buttons → archived notice strip → tab strip (Overview, Employees, Teams, Activity, Transfers) → tab cards |

### Component conventions
- `DepartmentStatusBadge` maps `Active` → success, `Inactive` → warning, `Draft` → info and
  `Archived` → muted.
- Unassigned heads render as amber `Unassigned` text inside the table instead of an empty cell, so
  the staffing gap is visible in the directory.
- The tab strip is a `border-b border-border` row of `text-xs` buttons; the active tab uses a
  `border-b-2 border-primary` underline, matching the employee profile.
- Tree nodes reuse the same bordered row as directory cards; chevrons rotate through
  `ChevronRight`/`ChevronDown` and only appear when a node has children.
- Leadership rows use the employee avatar/initials pattern plus `EmployeeStatusBadge`, and link to
  the employee profile.
- Destructive department actions (archive, delete) sit in the shared `Dialog` with a reason field;
  delete stays disabled with an explanatory `title` while employees or children remain.
- Transfer dialog: destination select, effective date and reason, with an `info` badge stating that
  history is preserved; the primary action reflects the selected headcount.
- Empty states keep the dashed-border panel with one hint line; loading uses `animate-pulse`
  skeletons for KPI tiles, table rows and tree rows.


---

## 8. Teams inside departments

Departments are presented flat: there is no sub-department tree and no parent picker. The structure
inside a department is its teams, so team surfaces sit in the department workspace.

- **Teams tab cards**: bordered `rounded-lg` rows, team name in `text-xs font-medium text-text-strong`,
  status badge (success/muted) beside it, and a `code · led by … · n members` meta line in
  `text-[11px] text-text-soft`. Actions are ghost buttons on the right; `Members` is always available,
  `Edit` only while the team is not archived, and `Archive`/`Restore` follow `departments.archive`.
- **Team dialog** (create/edit): two-column grid of name, code, status, leader, assistant leader,
  category, location, work mode, plus a full-width description. Leave the code blank to receive
  `TEAM-###`.
- **Members dialog**: active members as avatar rows with `role` and `Primary` badges and a ghost
  `Remove`; a separated “Former members” block keeps the history; below it, a search box over the
  department's employees with checkboxes, a membership-role select and a “primary team” toggle, and
  the primary action reads `Add n members`.
- Team counts replace sub-department counts in the directory table, the profile header and the
  overview detail grid.
- Empty teams use the shared dashed-border panel with one hint line; the dialog shows
  `animate-pulse` skeleton rows while the team loads.
