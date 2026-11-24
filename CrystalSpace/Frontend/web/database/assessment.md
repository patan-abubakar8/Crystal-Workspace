# Database Assessment — Organizational Structure Module

## 1. Existing Tables (discovered from code analysis)

### `departments` table (inferred from API and types)
| Column | Type | Nullable | Default |
|--------|------|----------|---------|
| id | SERIAL | NO | auto-generated |
| name | VARCHAR(255) | NO | - |
| description | TEXT | YES | NULL |
| code | VARCHAR(50) | NO | - |
| manager_id | INTEGER | YES | NULL |
| created_at | TIMESTAMP | NO | CURRENT_TIMESTAMP |
| updated_at | TIMESTAMP | NO | CURRENT_TIMESTAMP |

**Relationships:**
- `manager_id` → references `employees.id` (the department manager/department head)
- Departments are flat — no inherent parent-child hierarchy

### `employees` table (inferred from types)
| Column | Type | Nullable | Default |
|--------|------|----------|---------|
| id | SERIAL | NO | auto-generated |
| user_id | UUID | YES | NULL |
| first_name | VARCHAR(255) | NO | - |
| last_name | VARCHAR(255) | NO | - |
| email | VARCHAR(255) | NO | - |
| phone_number | VARCHAR(255) | YES | NULL |
| designation | VARCHAR(255) | NO | - |
| department_id | INTEGER | NO | - |
| department_name | VARCHAR(255) | YES | NULL |
| manager_id | INTEGER | YES | NULL |
| employee_code | VARCHAR(50) | NO | - |
| office_location | VARCHAR(255) | YES | NULL |
| date_of_joining | DATE | NO | - |
| status | VARCHAR(50) | NO | 'Active' |

**Relationships:**
- `department_id` → references `departments.id`
- `manager_id` → self-referencing (employee's reporting manager)

### Other inferred tables (from code search)
- `roles` — role records with name, description, is_system
- `user_roles` — many-to-many user-role assignments
- Various audit/leave/project tables

## 2. Existing Relationships

- **Department ↔ Employee**: One department has many employees (via `department_id`)
- **Employee ↔ Employee**: Self-referencing `manager_id` for reporting relationships
- **Department ↔ User**: Department has a `manager_id` pointing to an employee

## 3. Missing Organizational Entities

The current schema supports basic department→employee relationships but lacks:

- **Hierarchical department structure** (parent/child departments)
- **Teams** within departments
- **Sub-teams** within teams
- **Leadership assignments** (Team Lead, Project Manager, Functional Lead)
- **Secondary employee assignments** (dual team/department membership)
- **Reporting relationship tracking** with effective dates
- **Organizational history/audit** of changes
- **Organizational unit types** (department, team, sub-team)

## 4. Relationships That Need Modification

- `departments.manager_id` should reference a structured leadership assignment rather than directly `employees.id`
- `employees.department_id` needs to support primary + secondary assignments
- `employees.manager_id` needs to be decoupled from the organizational hierarchy into a proper `reporting_relationships` table

## 5. Recommended Schema Changes

### A. Enhance `departments` table
Add hierarchical support:
- `parent_department_id` → self-referencing for sub-departments
- `unit_type` → 'department' | 'team' | 'sub-team'
- `status` → 'active' | 'archived'

### B. Create `organizational_units` table
A reusable hierarchy table that departments, teams, and sub-teams all inherit from:

```sql
CREATE TABLE organizational_units (
  id SERIAL PRIMARY KEY,
  name VARCHAR(255) NOT NULL,
  code VARCHAR(50) NOT NULL,
  unit_type VARCHAR(20) NOT NULL CHECK (unit_type IN ('department', 'team', 'sub-team')),
  parent_id INTEGER REFERENCES organizational_units(id),
  description TEXT,
  status VARCHAR(20) DEFAULT 'active',
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

### C. Create `employee_organizational_assignments` table
Track primary and secondary assignments:

```sql
CREATE TABLE employee_organizational_assignments (
  id SERIAL PRIMARY KEY,
  employee_id INTEGER NOT NULL REFERENCES employees(id),
  organizational_unit_id INTEGER NOT NULL REFERENCES organizational_units(id),
  assignment_type VARCHAR(20) NOT NULL DEFAULT 'primary' CHECK (assignment_type IN ('primary', 'secondary')),
  effective_from TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  effective_to TIMESTAMP NULL,
  assigned_by VARCHAR(255) NULL,
  notes TEXT NULL,
  status VARCHAR(20) DEFAULT 'active'
);
```

### D. Create `leadership_assignments` table
Track department head, team lead, project manager, functional lead:

```sql
CREATE TABLE leadership_assignments (
  id SERIAL PRIMARY KEY,
  organizational_unit_id INTEGER NOT NULL REFERENCES organizational_units(id),
  employee_id INTEGER NOT NULL REFERENCES employees(id),
  leadership_type VARCHAR(30) NOT NULL CHECK (leadership_type IN ('department_head', 'team_lead', 'project_manager', 'functional_lead')),
  effective_from TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  effective_to TIMESTAMP NULL,
  assigned_by VARCHAR(255) NULL,
  notes TEXT NULL,
  status VARCHAR(20) DEFAULT 'active'
);
```

### E. Create `reporting_relationships` table
Track employee reporting relationships:

```sql
CREATE TABLE reporting_relationships (
  id SERIAL PRIMARY KEY,
  employee_id INTEGER NOT NULL REFERENCES employees(id),
  manager_id INTEGER NOT NULL REFERENCES employees(id),
  effective_from TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  effective_to TIMESTAMP NULL,
  reason TEXT NULL,
  status VARCHAR(20) DEFAULT 'active',
  CONSTRAINT no_self_reporting CHECK (employee_id != manager_id),
  CONSTRAINT no_circular_reporting EXCLUDE USING gist (
    employee_id WITH =,
    manager_id WITH =
    WITH &&
  )
);
```

### F. Create `organizational_history` table
Audit trail for all organizational changes:

```sql
CREATE TABLE organizational_history (
  id SERIAL PRIMARY KEY,
  entity_type VARCHAR(30) NOT NULL CHECK (entity_type IN ('department', 'team', 'sub-team', 'employee_assignment', 'leadership', 'reporting')),
  entity_id INTEGER NOT NULL,
  action VARCHAR(30) NOT NULL CHECK (action IN ('create', 'update', 'archive', 'reassign', 'transfer', 'head_change')),
  previous_value JSONB,
  new_value JSONB,
  changed_by VARCHAR(255) NOT NULL,
  changed_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  notes TEXT NULL
);
```

### G. Update existing `departments` table
Add hierarchical columns:

```sql
ALTER TABLE departments ADD COLUMN IF NOT EXISTS parent_department_id INTEGER REFERENCES departments(id);
ALTER TABLE departments ADD COLUMN IF NOT EXISTS unit_type VARCHAR(20) DEFAULT 'department';
ALTER TABLE departments ADD COLUMN IF NOT EXISTS status VARCHAR(20) DEFAULT 'active';
```

## 6. Data Migration Considerations

### Existing `departments` records
- All existing departments should be migrated to the `organizational_units` table
- `manager_id` in departments should be converted to `leadership_assignments` entries
- Existing `employees.department_id` → `employee_organizational_assignments` with `assignment_type = 'primary'`

### Existing `employees` records
- Each employee's current `department_id` becomes their primary organizational assignment
- Existing `employees.manager_id` → initial `reporting_relationships` entries
- `designation` field can map to `leadership_type` for existing managers

### Preservation Strategy
1. Create new tables first
2. Migrate existing data from `departments` → `organizational_units`
3. Create leadership assignments from `departments.manager_id`
4. Migrate employee assignments
5. Add foreign key constraints
6. Update application code to use new schema
7. Drop old columns once migration is verified

## 7. Backward Compatibility

- The existing `departmentApi` endpoints (`GET /departments`, `GET /departments/{id}`, `POST /departments`, `PUT /departments/{id}`, `DELETE /departments/{id}`) should continue to work
- Existing `employees.department_id` access should still return the primary department
- New hierarchical features should be opt-in via new endpoints
- All existing queries should remain functional during transition

## 8. Risks to Existing Functionality

- **Manager lookup breaking**: If `employees.manager_id` is dropped before new reporting relationships are in place, employees without managers would lose their reporting structure
- **Department lookup breaking**: If `departments.manager_id` is restructured, department detail pages may lose their head information
- **Employee transfer issues**: Simultaneous transfers of employee between departments could create conflicts without proper transaction handling
- **History loss**: If audit migration is not performed, historical department/employee relationship changes would be lost

## 9. Suggested Migration Order

1. Create new tables (`organizational_units`, `employee_organizational_assignments`, `leadership_assignments`, `reporting_relationships`, `organizational_history`)
2. Migrate existing `departments` data to `organizational_units`
3. Migrate existing `employees` data to `employee_organizational_assignments`
4. Create leadership assignments from `departments.manager_id`
5. Create initial reporting relationships from `employees.manager_id`
6. Add new columns to `departments` for hierarchy support
7. Update API endpoints to use new schema
8. Run integration tests
9. Optionally drop old columns after verification

## 10. Indexes Recommended

```sql
CREATE INDEX idx_organizational_units_parent ON organizational_units(parent_id);
CREATE INDEX idx_organizational_units_type ON organizational_units(unit_type);
CREATE INDEX idx_employee_assignments_employee ON employee_organizational_assignments(employee_id);
CREATE INDEX idx_employee_assignments_unit ON employee_organizational_assignments(organizational_unit_id);
CREATE INDEX idx_leadership_assignments_unit ON leadership_assignments(organizational_unit_id);
CREATE INDEX idx_leadership_assignments_type ON leadership_assignments(leadership_type);
CREATE INDEX idx_reporting_relationships_employee ON reporting_relationships(employee_id);
CREATE INDEX idx_reporting_relationships_manager ON reporting_relationships(manager_id);
CREATE INDEX idx_organizational_history_entity ON organizational_history(entity_type, entity_id);
CREATE INDEX idx_organizational_history_changed_at ON organizational_history(changed_at DESC);
```