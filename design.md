# Design System — Project Management Dashboard

Extracted from three UI screens: **Map view**, **Project selector**, and **Kanban board**.

---

## 1. Color Palette

### Background Colors
| Token | Hex | Usage |
|---|---|---|
| `bg-base` | `#0D0F14` | Outermost app background |
| `bg-surface` | `#13161E` | Main content area background |
| `bg-sidebar` | `#0F1117` | Left sidebar background |
| `bg-card` | `#1A1D27` | Cards, panels, task blocks |
| `bg-card-hover` | `#1E2130` | Card hover / active state |
| `bg-topbar` | `#13161E` | Top bar / header background |
| `bg-right-panel` | `#0F1117` | Right alerts panel background |

### Text Colors
| Token | Hex | Usage |
|---|---|---|
| `text-primary` | `#FFFFFF` | Headings, page titles |
| `text-secondary` | `#9EA3B5` | Subtitles, metadata, timestamps |
| `text-muted` | `#5A5F73` | Placeholder text, dividers |
| `text-sidebar-active` | `#FFFFFF` | Active nav item label |
| `text-sidebar-inactive` | `#6B7280` | Inactive nav item label |

### Accent / Status Colors
| Token | Hex | Usage |
|---|---|---|
| `accent-red` | `#E84B4B` | "Not done" badge, left-border accent on tasks |
| `accent-yellow` | `#F5A623` | "In work" badge, Gantt bar accent |
| `accent-green` | `#4CAF50` | "Done" badge, Gantt bar accent |
| `accent-blue` | `#4A90E2` | Gantt bar (Prepare images task) |
| `accent-purple` | `#8B5CF6` | Gantt bar (Coding task), left-border accent |
| `accent-cyan` | `#06B6D4` | Gantt bar (Payment task) |
| `accent-orange` | `#F97316` | Misc highlight |

### Interactive / UI Colors
| Token | Hex | Usage |
|---|---|---|
| `border-default` | `#2A2D3A` | Card borders, dividers |
| `border-active` | `#3B3F52` | Active card / input focus border |
| `input-bg` | `#1A1D27` | Search bar background |
| `button-primary-bg` | `#2A2D3A` | "+ Create", "Import", "Remove" buttons |
| `button-primary-text` | `#FFFFFF` | Button label text |
| `sidebar-active-bg` | `#1E2130` | Active nav item pill background |

---

## 2. Typography

### Font Family
- **Primary:** `Google Sans`, `SF Pro Display`, or any modern sans-serif system font
- **Fallback:** `-apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif`

### Type Scale
| Token | Size | Weight | Line Height | Usage |
|---|---|---|---|---|
| `text-page-title` | 28–32px | 700 (Bold) | 1.2 | Page heading ("SOS Computer redesign", "Choose a project to work", "Canban board") |
| `text-section-label` | 13px | 500 (Medium) | 1.4 | "Project name:", "Edit your plan:" micro-labels above titles |
| `text-nav-item` | 14px | 400–500 | 1.5 | Sidebar navigation items |
| `text-card-title` | 15–16px | 600 (SemiBold) | 1.4 | Card/task titles |
| `text-body` | 13px | 400 (Regular) | 1.6 | Body copy inside cards (lorem ipsum blocks) |
| `text-meta` | 11–12px | 400 (Regular) | 1.4 | Timestamps, "Edited X days ago", badge counts |
| `text-column-header` | 18–20px | 700 (Bold) | 1.3 | Kanban column headers ("User story:", "To do:", "In progress:", "Done:") |
| `text-badge` | 10–11px | 600 | 1.0 | Status labels inside colored badges |
| `text-button` | 13px | 500 | 1.0 | Action buttons ("+ Create", "Import", "Remove") |
| `text-input` | 14px | 400 | 1.5 | Search placeholder and input text |

---

## 3. Spacing & Layout

### Grid
- **Layout type:** Fixed 3-column macro layout
  - Left sidebar: **~220px** fixed width
  - Main content area: **flex-grow** (fills remaining space)
  - Right alerts panel: **~260px** fixed width

### Spacing Scale (8px base grid)
| Token | Value | Usage |
|---|---|---|
| `space-1` | 4px | Tight inner padding, badge gaps |
| `space-2` | 8px | Icon-to-label gap, small gaps |
| `space-3` | 12px | Compact padding in nav items |
| `space-4` | 16px | Card internal padding |
| `space-5` | 20px | Section gaps, top bar padding |
| `space-6` | 24px | Column gaps in kanban |
| `space-8` | 32px | Large section separation |
| `space-10` | 40px | Page-level padding |

### Top Bar
- Height: **~56px**
- Contains: hamburger menu, page title area, search bar (centered), right-side actions (Create / Import / Remove or time-view tabs)

### Left Sidebar
- Width: **~220px**
- Contains: logo/globe icon, navigation items with icons and labels, "+ Add section" at bottom
- Active item has a rounded pill background highlight

### Right Alerts Panel
- Width: **~260px**
- Header: "New alerts:" label
- List of avatar + name + timestamp rows, with a bell icon in top-right corner of each row

---

## 4. Iconography

- **Style:** Outline / stroke icons (not filled)
- **Size:** 16–20px
- **Color:** `text-secondary` (#9EA3B5) for inactive, `#FFFFFF` for active
- **Icons used:**
  - Hamburger menu (≡) — top-left
  - Globe / World icon — Project 1 indicator
  - Map icon — Map nav item
  - Grid/Board icon — Board nav item
  - People/Team icon — Command nav item
  - Files/Layers icon — Files nav item
  - Person icon — My account nav item
  - Chat/Speech bubble icon — Chat nav item
  - Plus (+) — Add section, Create button
  - Calendar/Date icon — Date range indicator
  - Search (magnifier) icon — Search bar right side
  - Bell icon — Alerts panel
  - Trash icon — Remove action button
  - Import/Upload icon — Import action button
  - Zoom-in (+) / Zoom-out (−) floating buttons — bottom-right corner on Map/Kanban views

---

## 5. Components

### 5.1 Sidebar Navigation Item
```
[Icon]  [Label]
```
- Padding: 10px 16px
- Border-radius: 8px
- Active state: `bg-sidebar-active` background + white text
- Inactive state: transparent background + muted text
- Icon size: 18px

### 5.2 Search Bar
- Background: `bg-card` (#1A1D27)
- Border: 1px solid `border-default`
- Border-radius: 8px
- Height: 36–38px
- Width: ~380–420px (centered in top bar)
- Search icon pinned to right edge, 16px
- Placeholder: "Search"

### 5.3 Action Buttons (+ Create / Import / Remove)
- Background: `bg-card` (#1A1D27)
- Border: 1px solid `border-default`
- Border-radius: 6–8px
- Padding: 6px 14px
- Font: 13px, weight 500
- Icon + label inline, gap: 6px
- Grouped in a row with ~8px gaps between them

### 5.4 Time View Toggle (Hours / Day / Week / Month)
- Pill-style segmented control
- Background: `bg-card`
- Active segment: slightly lighter fill (#2A2D3A) with white text
- Inactive: transparent with muted text
- Border-radius: 6px for each segment
- Height: ~32px

### 5.5 Date Range Indicator
- Calendar icon + date text inline
- Followed by a horizontal dotted/dashed progress line
- Text: "12.04.2021"
- Color: `text-secondary`

### 5.6 Gantt Bar (Map View)
- Background: `bg-card` (#1A1D27)
- Left colored border: 3–4px wide accent color (red, blue, yellow, purple, green, cyan)
- Height: ~40px
- Border-radius: 6px
- Contains: task label text (left-aligned) + avatar stack (right-aligned)
- Connected by thin dark connector lines/arrows between tasks

### 5.7 Project Card (Project Selector View)
- Background: `bg-card` (#1A1D27)
- Border: 1px solid `border-default`
- Border-radius: 12px
- Padding: 0 (image fills top portion), 12px for text below
- Structure:
  - Preview image (top 70% of card, thumbnail of the project)
  - Project name: 14px, weight 600
  - "Edited X days ago": 11px, `text-secondary`
  - Avatar stack: bottom-right of name row
- Colored dot badges (red/yellow/green) on top-left corner of image preview: 18px circles with counts

### 5.8 Kanban Card
- Background: `bg-card` (#1A1D27)
- Border: 1px solid `border-default`
- Border-radius: 10px
- Padding: 16px
- Header row: card title (left) + avatar stack (right)
- Body: 13px regular body text, `text-secondary`, multi-line
- No colored left border (plain dark card)

### 5.9 Kanban Column
- No background (transparent column container)
- Column header: bold white text, 18–20px, e.g. "User story:", "To do:"
- Cards stacked vertically with ~12px gap
- "+ Create" and "Remove" buttons at column bottom (visible in User Story column)

### 5.10 Avatar Stack
- Circular avatars: 24–28px diameter
- Overlapping: each avatar offset ~-8px from previous
- Border: 2px solid `bg-card` to create separation
- Max shown: 3–4 avatars, then "+N" overflow indicator

### 5.11 Status Badge (Team Cards in Map View)
- Pill shape, border-radius: 999px
- Height: ~18px, padding: 2px 8px
- Colors:
  - Red (#E84B4B) + white text: "Not done"
  - Yellow (#F5A623) + white text: "In work"
  - Green (#4CAF50) + white text: "Done"
- Count number displayed inside badge

### 5.12 Alerts Panel Row
- Height: ~52px
- Avatar: 36px circle, left-aligned
- Name: 13px, weight 600, white
- Timestamp: 11px, `text-secondary`, e.g. "5 min ago"
- Bell/notification icon: 16px, right-aligned, muted color
- Divider: subtle 1px line or just spacing between rows

### 5.13 Team Summary Card (Bottom of Map View)
- Background: `bg-card`
- Border-radius: 10px
- Padding: 16px
- Header: team name + avatar stack
- Status badges (Not done / In work / Done) with counts
- Sparkline/mini chart at the bottom
- Footer: hours, persons, task count icons with values

### 5.14 Floating Zoom Controls (Kanban / Map)
- Positioned: bottom-right corner, fixed
- Two stacked buttons: `+` (zoom in) and `−` (zoom out)
- Background: `bg-card`
- Border: 1px solid `border-default`
- Border-radius: 8px each
- Size: 36x36px
- Icon: 16px, white

---

## 6. Motion & Interaction

| Interaction | Behavior |
|---|---|
| Nav item hover | Background shifts to `bg-sidebar-active`, subtle transition ~150ms ease |
| Card hover | Slight background lighten + 1px border brighten, ~150ms ease |
| Button hover | Background lightens by ~10%, cursor: pointer |
| Search focus | Border color brightens to `border-active`, no box-shadow |
| Kanban drag | Card lifts with subtle shadow, placeholder appears in drop zone |
| Tooltip | Appears on avatar hover, 200ms delay, dark bg, white text, border-radius 6px |

---

## 7. Elevation & Shadows

The design is relatively flat — elevation is communicated through background color contrast rather than box-shadows.

| Level | Treatment |
|---|---|
| Base | No shadow, `bg-base` background |
| Surface | No shadow, slightly lighter `bg-surface` |
| Card | 1px border `border-default`, optional `box-shadow: 0 2px 8px rgba(0,0,0,0.3)` |
| Floating (zoom btns) | `box-shadow: 0 4px 16px rgba(0,0,0,0.5)` |

---

## 8. Border Radius Scale

| Token | Value | Usage |
|---|---|---|
| `radius-sm` | 4px | Badges, small pills |
| `radius-md` | 8px | Buttons, inputs, nav items |
| `radius-lg` | 10–12px | Cards, Kanban cards, project cards |
| `radius-xl` | 16px | Larger panels or modals |
| `radius-full` | 9999px | Status badges, avatars |

---

## 9. Layout Patterns Per Screen

### Screen 1 — Map / Gantt View
- 3-column shell (sidebar + content + alerts)
- Top bar with page title + search + time-view toggle
- Date range bar below top bar
- Gantt-style task bars in staggered horizontal layout with connector arrows
- Team summary cards in a horizontal row at the bottom

### Screen 2 — Project Selector
- Same 3-column shell
- Action buttons (+ Create, Import, Remove) replace time toggle in top bar
- Main area: CSS grid of project cards, 3 columns top row / 2 columns bottom row
- Card grid gap: ~20px

### Screen 3 — Kanban Board
- Same 3-column shell
- Action buttons in top bar (+ Create, Import, Remove) + avatar stack
- Main content: 4-column Kanban layout
  - Columns: "User story" / "To do" / "In progress" / "Done"
  - Column gap: ~24px
  - Cards stacked vertically with ~12px gap
- Floating zoom controls bottom-right

---

## 10. Design Principles

1. **Dark-first** — All surfaces use near-black backgrounds; no light mode variant visible.
2. **Information density** — Compact spacing to show maximum content without feeling cramped.
3. **Color as status signal** — The red/yellow/green trio is used consistently for task status across all views.
4. **Minimal chrome** — Very few heavy borders or shadows; depth is created by background tone differences.
5. **Consistent shell** — Sidebar, top bar, and right panel are identical across all three screens, reinforcing the persistent navigation pattern.
6. **Avatar-centric collaboration** — Grouped avatar stacks appear on every task, card, and team item to surface people prominently.
