-- Migration: 20241031_organizational_hierarchy.sql
-- Organizational Structure and Department Management System
-- This migration adds hierarchical organizational support to the existing schema

-- ---------------------------------------------------------------------------
-- ALTER: Enhance existing departments table with hierarchical support
-- ---------------------------------------------------------------------------

ALTER TABLE departments ADD COLUMN IF NOT EXISTS parent_department_id INTEGER REFERENCES departments(id);
ALTER TABLE departments ADD COLUMN IF NOT EXISTS unit_type VARCHAR(20) DEFAULT 'department' CHECK (unit_type IN ('department', 'team', 'sub-team'));
ALTER TABLE departments ADD COLUMN IF NOT EXISTS status VARCHAR(20) DEFAULT 'active';
ALTER TABLE departments ADD COLUMN IF NOT EXISTS code VARCHAR(50) NOT NULL;

-- Create index for hierarchical queries
CREATE INDEX IF NOT EXISTS idx_departments_parent ON departments(parent_department_id);
CREATE INDEX IF NOT EXISTS idx_departments_unit_type ON departments(unit_type);
CREATE INDEX IF NOT EXISTS idx_departments_status ON departments(status);

-- ---------------------------------------------------------------------------
-- CREATE: organizational_units table (reusable hierarchy for dept/team/sub-team)
-- ---------------------------------------------------------------------------

CREATE TABLE organizational_units (
  id SERIAL PRIMARY KEY,
  name VARCHAR(255) NOT NULL,
  code VARCHAR(50) NOT NULL UNIQUE,
  unit_type VARCHAR(20) NOT NULL CHECK (unit_type IN ('department', 'team', 'sub-team')),
  parent_id INTEGER REFERENCES organizational_units(id) ON DELETE CASCADE,
  department_id INTEGER UNIQUE REFERENCES departments(id) ON DELETE CASCADE,
  description TEXT,
  status VARCHAR(20) DEFAULT 'active',
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create indexes for organizational unit hierarchy
CREATE INDEX IF NOT EXISTS idx_organizational_units_parent ON organizational_units(parent_id);
CREATE INDEX IF NOT EXISTS idx_organizational_units_type ON organizational_units(unit_type);
CREATE INDEX IF NOT EXISTS idx_organizational_units_department ON organizational_units(department_id);
CREATE INDEX IF NOT EXISTS idx_organizational_units_status ON organizational_units(status);

-- ---------------------------------------------------------------------------
-- CREATE: employee_organizational_assignments table
-- ---------------------------------------------------------------------------

CREATE TABLE employee_organizational_assignments (
  id SERIAL PRIMARY KEY,
  employee_id INTEGER NOT NULL REFERENCES employees(id) ON DELETE CASCADE,
  organizational_unit_id INTEGER NOT NULL REFERENCES organizational_units(id) ON DELETE CASCADE,
  assignment_type VARCHAR(20) NOT NULL DEFAULT 'primary' CHECK (assignment_type IN ('primary', 'secondary')),
  effective_from TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  effective_to TIMESTAMP NULL,
  assigned_by VARCHAR(255),
  notes TEXT,
  status VARCHAR(20) DEFAULT 'active',
  CONSTRAINT unique_primary_assignment UNIQUE (employee_id, organizational_unit_id, assignment_type 'primary')
);

-- Create indexes for employee assignments
CREATE INDEX IF NOT EXISTS idx_employee_assignments_employee ON employee_organizational_assignments(employee_id);
CREATE INDEX IF NOT EXISTS idx_employee_assignments_unit ON employee_organizational_assignments(organizational_unit_id);
CREATE INDEX IF NOT EXISTS idx_employee_assignments_type ON employee_organizational_assignments(assignment_type);
CREATE INDEX IF NOT EXISTS idx_employee_assignments_effective ON employee_organizational_assignments(effective_from, effective_to);

-- ---------------------------------------------------------------------------
-- CREATE: leadership_assignments table
-- ---------------------------------------------------------------------------

CREATE TABLE leadership_assignments (
  id SERIAL PRIMARY KEY,
  organizational_unit_id INTEGER NOT NULL REFERENCES organizational_units(id) ON DELETE CASCADE,
  employee_id INTEGER NOT NULL REFERENCES employees(id) ON DELETE CASCADE,
  leadership_type VARCHAR(30) NOT NULL CHECK (leadership_type IN ('department_head', 'team_lead', 'project_manager', 'functional_lead')),
  effective_from TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  effective_to TIMESTAMP NULL,
  assigned_by VARCHAR(255),
  notes TEXT,
  status VARCHAR(20) DEFAULT 'active',
  CONSTRAINT unique_current_leadership UNIQUE (organizational_unit_id, leadership_type, effective_from)
);

-- Create indexes for leadership assignments
CREATE INDEX IF NOT EXISTS idx_leadership_assignments_unit ON leadership_assignments(organizational_unit_id);
CREATE INDEX IF NOT EXISTS idx_leadership_assignments_type ON leadership_assignments(leadership_type);
CREATE INDEX IF NOT EXISTS idx_leadership_assignments_employee ON leadership_assignments(employee_id);
CREATE INDEX IF NOT EXISTS idx_leadership_assignments_effective ON leadership_assignments(effective_from, effective_to);

-- ---------------------------------------------------------------------------
-- CREATE: reporting_relationships table
-- ---------------------------------------------------------------------------

CREATE TABLE reporting_relationships (
  id SERIAL PRIMARY KEY,
  employee_id INTEGER NOT NULL REFERENCES employees(id) ON DELETE CASCADE,
  manager_id INTEGER NOT NULL REFERENCES employees(id) ON DELETE CASCADE,
  effective_from TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  effective_to TIMESTAMP NULL,
  reason TEXT,
  status VARCHAR(20) DEFAULT 'active',
  CONSTRAINT no_self_reporting CHECK (employee_id != manager_id)
);

-- Create indexes for reporting relationships
CREATE INDEX IF NOT EXISTS idx_reporting_relationships_employee ON reporting_relationships(employee_id);
CREATE INDEX IF NOT EXISTS idx_reporting_relationships_manager ON reporting_relationships(manager_id);
CREATE INDEX IF NOT EXISTS idx_reporting_relationships_effective ON reporting_relationships(effective_from, effective_to);

-- Add exclusion constraint to prevent circular reporting (PostgreSQL 14+)
-- Uncomment if PG version supports it:
-- CREATE EXCLUSION USING gist (
--   employee_id WITH =,
--   manager_id WITH =
--   WITH &&
-- );

-- ---------------------------------------------------------------------------
-- CREATE: organizational_history table
-- ---------------------------------------------------------------------------

CREATE TABLE organizational_history (
  id SERIAL PRIMARY KEY,
  entity_type VARCHAR(30) NOT NULL CHECK (entity_type IN ('department', 'team', 'sub-team', 'employee_assignment', 'leadership', 'reporting')),
  entity_id INTEGER NOT NULL,
  action VARCHAR(30) NOT NULL CHECK (action IN ('create', 'update', 'archive', 'reassign', 'transfer', 'head_change')),
  previous_value JSONB,
  new_value JSONB,
  changed_by VARCHAR(255) NOT NULL,
  changed_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  notes TEXT
);

-- Create indexes for organizational history
CREATE INDEX IF NOT EXISTS idx_organizational_history_entity ON organizational_history(entity_type, entity_id);
CREATE INDEX IF NOT EXISTS idx_organizational_history_changed_at ON organizational_history(changed_at DESC);
CREATE INDEX IF NOT EXISTS idx_organizational_history_action ON organizational_history(action);

-- ---------------------------------------------------------------------------
-- MIGRATE: Existing departments data to organizational_units
-- ---------------------------------------------------------------------------

-- Move existing departments into the new organizational_units table
-- Each department becomes a organizational_unit of type 'department'

INSERT INTO organizational_units (id, name, code, unit_type, parent_id, department_id, description, status, created_at, updated_at)
SELECT
  id,
  name,
  code,
  'department'::varchar,
  parent_department_id,
  id::integer,
  description,
  status,
  created_at,
  updated_at
FROM departments;

-- ---------------------------------------------------------------------------
-- MIGRATE: Existing department manager → leadership_assignments
-- ---------------------------------------------------------------------------

-- Create leadership assignments from departments.manager_id
INSERT INTO leadership_assignments (organizational_unit_id, employee_id, leadership_type, effective_from, assigned_by, notes, status)
SELECT
  o.id,
  d.manager_id,
  'department_head'::varchar,
  d.created_at,
  'system_migration'::varchar,
  'Migrated from departments.manager_id'::varchar,
  'active'::varchar
FROM departments d
JOIN organizational_units o ON d.id = o.department_id
WHERE d.manager_id IS NOT NULL;

-- ---------------------------------------------------------------------------
-- MIGRATE: Existing employees → primary organizational assignments
-- ---------------------------------------------------------------------------

-- Map existing employees.department_id to primary assignments
INSERT INTO employee_organizational_assignments (employee_id, organizational_unit_id, assignment_type, effective_from, assigned_by, notes, status)
SELECT
  e.id AS employee_id,
  o.id AS organizational_unit_id,
  'primary'::varchar AS assignment_type,
  e.date_of_joining AS effective_from,
  'system_migration'::varchar AS assigned_by,
  'Migrated from employees.department_id'::varchar,
  e.status::varchar
FROM employees e
JOIN organizational_units o ON e.department_id = o.department_id
WHERE e.department_id IS NOT NULL;

-- ---------------------------------------------------------------------------
-- MIGRATE: Existing employees.manager_id → reporting_relationships
-- ---------------------------------------------------------------------------

-- Map existing employees.manager_id to reporting relationships
INSERT INTO reporting_relationships (employee_id, manager_id, effective_from, reason, status)
SELECT
  e.id AS employee_id,
  e.manager_id AS manager_id,
  e.date_of_joining AS effective_from,
  'Migrated from employees.manager_id'::varchar,
  'active'::varchar
FROM employees e
WHERE e.manager_id IS NOT NULL;

-- ---------------------------------------------------------------------------
-- UPDATE: Departments table — populate unit_type and status from migrated data
-- ---------------------------------------------------------------------------

-- Set unit_type based on organizational_units mapping (all are 'department')
UPDATE departments d
SET unit_type = 'department',
    status = 'active'
FROM organizational_units o
WHERE d.id = o.department_id;

-- ---------------------------------------------------------------------------
-- ADD: Constraints and finalizations
-- ---------------------------------------------------------------------------

-- Make code column on organizational_units enforced as unique (already done in CREATE)
-- Add check constraint on assignment_type in employee_organizational_assignments
-- (already done in CREATE with CHECK clause)

-- Add comment on tables for documentation
COMMENT ON TABLE organizational_units IS 'Reusable hierarchy: departments, teams, sub-teams';
COMMENT ON TABLE employee_organizational_assignments IS 'Primary and secondary employee organizational assignments';
COMMENT ON TABLE leadership_assignments IS 'Department head, team lead, project manager, functional lead assignments';
COMMENT ON TABLE reporting_relationships IS 'Employee reporting relationships with effective dates';
COMMENT ON TABLE organizational_history IS 'Audit trail for all organizational changes';

-- ---------------------------------------------------------------------------
-- Migration complete
-- ---------------------------------------------------------------------------

-- Verification queries (run after migration):
--
-- 1. Check organizational unit hierarchy:
--    SELECT * FROM organizational_units ORDER BY id;
--
-- 2. Check leadership assignments:
--    SELECT la.leadership_type, e.first_name || ' ' || e.last_name AS leader
--    FROM leadership_assignments la
--    JOIN employees e ON la.employee_id = e.id
--    WHERE la.leadership_type = 'department_head';
--
-- 3. Check employee primary assignments:
--    SELECT eao.assignment_type, o.name AS unit, e.first_name || ' ' || e.last_name AS employee
--    FROM employee_organizational_assignments eao
--    JOIN organizational_units o ON eao.organizational_unit_id = o.id
--    JOIN employees e ON eao.employee_id = e.id
--    WHERE eao.assignment_type = 'primary';
--
-- 4. Check reporting relationships:
--    SELECT r.employee_id, m.first_name || ' ' || m.last_name AS manager
--    FROM reporting_relationships r
--    JOIN employees m ON r.manager_id = m.id;
--
-- 5. Check organizational history:
--    SELECT * FROM organizational_history ORDER BY changed_at DESC LIMIT 10;