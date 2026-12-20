# Project UI and Coding Standards

## Page headers

- Put the primary page heading in the shared application header.
- Follow the existing `PageHeaderContext` pattern used by the Employees and Departments pages.
- Avoid repeating the page heading in the page body.

## Tabs

- Display page tabs as pill-shaped controls in the header's second row when the page uses the shared header.
- Use the existing tab styling and keep tab labels at a normal (400) font weight.
- Keep tab navigation horizontally scrollable on narrow screens and hide the scrollbar without disabling scrolling.
- Expose the selected tab accessibly with the appropriate ARIA state.

## Implementation

- Before building a feature, inspect how related modules are structured and follow their established patterns.
- Reuse existing components, API clients, permission checks, and error notifications instead of introducing parallel implementations.
- Follow the repository's coding conventions and keep changes focused, typed, and behaviorally consistent.
- Run the relevant linter and build or tests after changes.
