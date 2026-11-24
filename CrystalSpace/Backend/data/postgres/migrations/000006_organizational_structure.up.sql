CREATE TABLE IF NOT EXISTS organizational_units (
    id BIGSERIAL PRIMARY KEY,
    department_id INTEGER REFERENCES departments(id) ON DELETE RESTRICT,
    parent_id BIGINT REFERENCES organizational_units(id) ON DELETE RESTRICT,
    unit_type VARCHAR(24) NOT NULL,
    name VARCHAR(120) NOT NULL,
    code VARCHAR(30) NOT NULL,
    description TEXT NOT NULL DEFAULT '',
    status VARCHAR(16) NOT NULL DEFAULT 'active',
    created_by UUID REFERENCES users(id) ON DELETE SET NULL,
    updated_by UUID REFERENCES users(id) ON DELETE SET NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT organizational_units_type_check
        CHECK (unit_type IN ('department', 'team', 'sub-team')),
    CONSTRAINT organizational_units_status_check
        CHECK (status IN ('active', 'archived')),
    CONSTRAINT organizational_units_department_required_check
        CHECK (department_id IS NOT NULL),
    CONSTRAINT organizational_units_not_own_parent_check
        CHECK (parent_id IS NULL OR parent_id <> id)
);

CREATE UNIQUE INDEX IF NOT EXISTS uq_organizational_units_type_code
    ON organizational_units (unit_type, lower(code));
CREATE UNIQUE INDEX IF NOT EXISTS uq_organizational_units_department
    ON organizational_units (department_id) WHERE unit_type = 'department';
CREATE INDEX IF NOT EXISTS idx_organizational_units_parent
    ON organizational_units (parent_id, status);
CREATE INDEX IF NOT EXISTS idx_organizational_units_type_status
    ON organizational_units (unit_type, status);

CREATE OR REPLACE FUNCTION sync_department_organizational_unit()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO organizational_units (
        department_id, parent_id, unit_type, name, code, description, created_at, updated_at
    )
    VALUES (
        NEW.id, NULL, 'department', NEW.name, NEW.code, COALESCE(NEW.description, ''),
        NEW.created_at, NEW.updated_at
    )
    ON CONFLICT (department_id) WHERE unit_type = 'department' DO UPDATE
       SET name = EXCLUDED.name,
           code = EXCLUDED.code,
           description = EXCLUDED.description,
           updated_at = EXCLUDED.updated_at;
    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS departments_sync_organizational_unit ON departments;
CREATE TRIGGER departments_sync_organizational_unit
AFTER INSERT OR UPDATE OF name, code, description ON departments
FOR EACH ROW EXECUTE FUNCTION sync_department_organizational_unit();

CREATE TABLE IF NOT EXISTS organizational_leadership_assignments (
    id BIGSERIAL PRIMARY KEY,
    organizational_unit_id BIGINT NOT NULL REFERENCES organizational_units(id) ON DELETE RESTRICT,
    employee_id INTEGER NOT NULL REFERENCES employees(id) ON DELETE RESTRICT,
    leadership_type VARCHAR(32) NOT NULL,
    is_primary BOOLEAN NOT NULL DEFAULT TRUE,
    effective_from TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    effective_to TIMESTAMPTZ,
    assigned_by UUID REFERENCES users(id) ON DELETE SET NULL,
    notes TEXT NOT NULL DEFAULT '',
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT org_leadership_type_check CHECK (
        leadership_type IN ('department_head', 'team_lead', 'project_manager', 'functional_lead')
    ),
    CONSTRAINT org_leadership_dates_check CHECK (
        effective_to IS NULL OR effective_to > effective_from
    )
);
CREATE UNIQUE INDEX IF NOT EXISTS uq_org_unit_primary_leadership
    ON organizational_leadership_assignments (organizational_unit_id, leadership_type)
    WHERE is_primary AND effective_to IS NULL;
CREATE INDEX IF NOT EXISTS idx_org_leadership_employee
    ON organizational_leadership_assignments (employee_id, effective_to);

CREATE TABLE IF NOT EXISTS employee_organizational_assignments (
    id BIGSERIAL PRIMARY KEY,
    employee_id INTEGER NOT NULL REFERENCES employees(id) ON DELETE RESTRICT,
    organizational_unit_id BIGINT NOT NULL REFERENCES organizational_units(id) ON DELETE RESTRICT,
    unit_type VARCHAR(24) NOT NULL,
    assignment_type VARCHAR(16) NOT NULL,
    effective_from TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    effective_to TIMESTAMPTZ,
    assigned_by UUID REFERENCES users(id) ON DELETE SET NULL,
    notes TEXT NOT NULL DEFAULT '',
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT employee_org_assignment_type_check
        CHECK (unit_type IN ('department', 'team', 'sub-team')),
    CONSTRAINT employee_org_assignment_kind_check
        CHECK (assignment_type IN ('primary', 'secondary')),
    CONSTRAINT employee_org_assignment_dates_check CHECK (
        effective_to IS NULL OR effective_to > effective_from
    )
);
CREATE UNIQUE INDEX IF NOT EXISTS uq_employee_primary_org_assignment
    ON employee_organizational_assignments (employee_id, unit_type)
    WHERE assignment_type = 'primary' AND effective_to IS NULL;
CREATE UNIQUE INDEX IF NOT EXISTS uq_employee_active_org_assignment
    ON employee_organizational_assignments (employee_id, organizational_unit_id, assignment_type)
    WHERE effective_to IS NULL;
CREATE INDEX IF NOT EXISTS idx_employee_org_assignments_unit
    ON employee_organizational_assignments (organizational_unit_id, effective_to);
CREATE INDEX IF NOT EXISTS idx_employee_org_assignments_employee
    ON employee_organizational_assignments (employee_id, effective_to);

CREATE TABLE IF NOT EXISTS reporting_relationships (
    id BIGSERIAL PRIMARY KEY,
    employee_id INTEGER NOT NULL REFERENCES employees(id) ON DELETE RESTRICT,
    manager_id INTEGER NOT NULL REFERENCES employees(id) ON DELETE RESTRICT,
    effective_from TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    effective_to TIMESTAMPTZ,
    assigned_by UUID REFERENCES users(id) ON DELETE SET NULL,
    reason TEXT NOT NULL DEFAULT '',
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT reporting_relationship_not_self_check CHECK (employee_id <> manager_id),
    CONSTRAINT reporting_relationship_dates_check CHECK (
        effective_to IS NULL OR effective_to > effective_from
    )
);
CREATE UNIQUE INDEX IF NOT EXISTS uq_reporting_relationship_current
    ON reporting_relationships (employee_id)
    WHERE effective_to IS NULL;
CREATE INDEX IF NOT EXISTS idx_reporting_relationship_manager
    ON reporting_relationships (manager_id, effective_to);

CREATE TABLE IF NOT EXISTS organizational_change_history (
    id BIGSERIAL PRIMARY KEY,
    entity_type VARCHAR(32) NOT NULL,
    entity_id BIGINT NOT NULL,
    action VARCHAR(48) NOT NULL,
    previous_value JSONB,
    new_value JSONB,
    changed_by UUID REFERENCES users(id) ON DELETE SET NULL,
    effective_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    reason TEXT NOT NULL DEFAULT '',
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX IF NOT EXISTS idx_org_history_entity
    ON organizational_change_history (entity_type, entity_id, effective_at DESC);
CREATE INDEX IF NOT EXISTS idx_org_history_recent
    ON organizational_change_history (effective_at DESC);

ALTER TABLE projects
    ADD COLUMN IF NOT EXISTS organizational_unit_id BIGINT
        REFERENCES organizational_units(id) ON DELETE SET NULL;
ALTER TABLE projects
    ADD COLUMN IF NOT EXISTS project_manager_employee_id INTEGER
        REFERENCES employees(id) ON DELETE SET NULL;
CREATE INDEX IF NOT EXISTS idx_projects_organizational_unit
    ON projects (organizational_unit_id);

INSERT INTO organizational_units (
    department_id, parent_id, unit_type, name, code, description, created_at, updated_at
)
SELECT d.id, NULL, 'department', d.name, d.code, COALESCE(d.description, ''),
       d.created_at, d.updated_at
FROM departments d
ON CONFLICT (department_id) WHERE unit_type = 'department' DO NOTHING;

INSERT INTO employee_organizational_assignments (
    employee_id, organizational_unit_id, unit_type, assignment_type, effective_from, notes
)
SELECT e.id, ou.id, 'department', 'primary',
       e.date_of_joining::timestamp AT TIME ZONE 'UTC',
       'Backfilled from employees.department_id'
FROM employees e
JOIN organizational_units ou ON ou.department_id = e.department_id AND ou.unit_type = 'department'
WHERE e.department_id IS NOT NULL
  AND NOT EXISTS (
      SELECT 1 FROM employee_organizational_assignments a
      WHERE a.employee_id = e.id AND a.unit_type = 'department'
        AND a.assignment_type = 'primary' AND a.effective_to IS NULL
  );

CREATE OR REPLACE FUNCTION sync_employee_department_assignment()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    target_unit_id BIGINT;
    previous_unit_id BIGINT;
    previous_starts_at TIMESTAMPTZ;
    effective_at TIMESTAMPTZ;
BEGIN
    IF TG_OP = 'UPDATE' AND NEW.department_id IS NOT DISTINCT FROM OLD.department_id THEN
        RETURN NEW;
    END IF;

    IF TG_OP = 'UPDATE' AND EXISTS (
        SELECT 1
        FROM employee_organizational_assignments a
        JOIN organizational_units u ON u.id = a.organizational_unit_id
        WHERE a.employee_id = NEW.id
          AND a.unit_type IN ('team', 'sub-team')
          AND a.effective_to IS NULL
          AND u.department_id IS DISTINCT FROM NEW.department_id
    ) THEN
        RAISE EXCEPTION 'reassign employee team memberships before changing departments';
    END IF;

    IF NEW.department_id IS NOT NULL THEN
        SELECT id INTO target_unit_id
        FROM organizational_units
        WHERE department_id = NEW.department_id
          AND unit_type = 'department'
          AND status = 'active';
    END IF;

    SELECT organizational_unit_id, effective_from
      INTO previous_unit_id, previous_starts_at
    FROM employee_organizational_assignments
    WHERE employee_id = NEW.id
      AND unit_type = 'department'
      AND assignment_type = 'primary'
      AND effective_to IS NULL
    FOR UPDATE;

    IF target_unit_id IS NULL THEN
        IF previous_starts_at IS NOT NULL THEN
            UPDATE employee_organizational_assignments
            SET effective_to = GREATEST(CURRENT_TIMESTAMP, previous_starts_at + INTERVAL '1 microsecond')
            WHERE employee_id = NEW.id
              AND unit_type = 'department'
              AND assignment_type = 'primary'
              AND effective_to IS NULL;
            INSERT INTO organizational_change_history (
                entity_type, entity_id, action, previous_value, changed_by
            ) VALUES (
                'employee', NEW.id, 'department_assignment_removed',
                jsonb_build_object('organizational_unit_id', previous_unit_id), NULL
            );
        END IF;
        RETURN NEW;
    END IF;

    IF previous_unit_id = target_unit_id THEN
        RETURN NEW;
    END IF;

    effective_at := GREATEST(CURRENT_TIMESTAMP, NEW.date_of_joining::timestamp AT TIME ZONE 'UTC');
    IF previous_starts_at IS NOT NULL THEN
        effective_at := GREATEST(effective_at, previous_starts_at + INTERVAL '1 microsecond');
        UPDATE employee_organizational_assignments
        SET effective_to = effective_at
        WHERE employee_id = NEW.id
          AND unit_type = 'department'
          AND assignment_type = 'primary'
          AND effective_to IS NULL;
    END IF;

    INSERT INTO employee_organizational_assignments (
        employee_id, organizational_unit_id, unit_type, assignment_type, effective_from, notes
    ) VALUES (
        NEW.id, target_unit_id, 'department', 'primary', effective_at,
        'Synchronized from employees.department_id'
    );
    INSERT INTO organizational_change_history (
        entity_type, entity_id, action, previous_value, new_value, changed_by
    ) VALUES (
        'employee', NEW.id, 'department_assignment_changed',
        CASE WHEN previous_unit_id IS NULL THEN NULL
             ELSE jsonb_build_object('organizational_unit_id', previous_unit_id) END,
        jsonb_build_object('organizational_unit_id', target_unit_id), NULL
    );
    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS employees_sync_department_assignment ON employees;
CREATE TRIGGER employees_sync_department_assignment
AFTER INSERT OR UPDATE OF department_id ON employees
FOR EACH ROW EXECUTE FUNCTION sync_employee_department_assignment();

INSERT INTO organizational_leadership_assignments (
    organizational_unit_id, employee_id, leadership_type, is_primary, effective_from, notes
)
SELECT ou.id, d.manager_id, 'department_head', TRUE, CURRENT_TIMESTAMP,
       'Backfilled from departments.manager_id'
FROM departments d
JOIN organizational_units ou ON ou.department_id = d.id AND ou.unit_type = 'department'
JOIN employees e ON e.id = d.manager_id AND e.status = 'Active'
WHERE d.manager_id IS NOT NULL
  AND NOT EXISTS (
      SELECT 1 FROM organizational_leadership_assignments l
      WHERE l.organizational_unit_id = ou.id
        AND l.leadership_type = 'department_head' AND l.effective_to IS NULL
  );

INSERT INTO reporting_relationships (employee_id, manager_id, effective_from, reason)
SELECT e.id, e.manager_id, e.date_of_joining::timestamp AT TIME ZONE 'UTC',
       'Backfilled from employees.manager_id'
FROM employees e
JOIN employees manager ON manager.id = e.manager_id
WHERE e.manager_id IS NOT NULL
  AND e.manager_id <> e.id
  AND NOT EXISTS (
      SELECT 1 FROM reporting_relationships r
      WHERE r.employee_id = e.id AND r.effective_to IS NULL
  );

CREATE OR REPLACE FUNCTION sync_employee_reporting_relationship()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
DECLARE
    previous_manager_id INTEGER;
    previous_starts_at TIMESTAMPTZ;
    effective_at TIMESTAMPTZ;
    creates_cycle BOOLEAN;
BEGIN
    IF TG_OP = 'UPDATE' AND NEW.manager_id IS NOT DISTINCT FROM OLD.manager_id THEN
        RETURN NEW;
    END IF;

    SELECT manager_id, effective_from
      INTO previous_manager_id, previous_starts_at
    FROM reporting_relationships
    WHERE employee_id = NEW.id AND effective_to IS NULL
    FOR UPDATE;

    IF previous_manager_id IS NOT DISTINCT FROM NEW.manager_id THEN
        RETURN NEW;
    END IF;

    IF NEW.manager_id IS NULL THEN
        IF previous_starts_at IS NOT NULL THEN
            UPDATE reporting_relationships
            SET effective_to = GREATEST(CURRENT_TIMESTAMP, previous_starts_at + INTERVAL '1 microsecond')
            WHERE employee_id = NEW.id AND effective_to IS NULL;
            INSERT INTO organizational_change_history (
                entity_type, entity_id, action, previous_value, changed_by
            ) VALUES (
                'employee', NEW.id, 'reporting_manager_removed',
                jsonb_build_object('manager_id', previous_manager_id), NULL
            );
        END IF;
        RETURN NEW;
    END IF;

    IF NEW.manager_id = NEW.id THEN
        RAISE EXCEPTION 'an employee cannot report to themselves';
    END IF;

    WITH RECURSIVE manager_chain(employee_id, manager_id, path) AS (
        SELECT employee_id, manager_id, ARRAY[employee_id, manager_id]
        FROM reporting_relationships
        WHERE employee_id = NEW.manager_id AND effective_to IS NULL
        UNION ALL
        SELECT r.employee_id, r.manager_id, c.path || r.manager_id
        FROM manager_chain c
        JOIN reporting_relationships r ON r.employee_id = c.manager_id AND r.effective_to IS NULL
        WHERE NOT r.manager_id = ANY(c.path) AND cardinality(c.path) < 100
    )
    SELECT EXISTS (SELECT 1 FROM manager_chain WHERE manager_id = NEW.id) INTO creates_cycle;
    IF creates_cycle THEN
        RAISE EXCEPTION 'reporting relationship would create a cycle';
    END IF;

    effective_at := CURRENT_TIMESTAMP;
    IF previous_starts_at IS NOT NULL THEN
        effective_at := GREATEST(effective_at, previous_starts_at + INTERVAL '1 microsecond');
        UPDATE reporting_relationships
        SET effective_to = effective_at
        WHERE employee_id = NEW.id AND effective_to IS NULL;
    END IF;

    INSERT INTO reporting_relationships (employee_id, manager_id, effective_from, reason)
    VALUES (NEW.id, NEW.manager_id, effective_at, 'Synchronized from employees.manager_id');
    INSERT INTO organizational_change_history (
        entity_type, entity_id, action, previous_value, new_value, changed_by
    ) VALUES (
        'employee', NEW.id, 'reporting_manager_changed',
        CASE WHEN previous_manager_id IS NULL THEN NULL
             ELSE jsonb_build_object('manager_id', previous_manager_id) END,
        jsonb_build_object('manager_id', NEW.manager_id), NULL
    );
    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS employees_sync_reporting_relationship ON employees;
CREATE TRIGGER employees_sync_reporting_relationship
AFTER INSERT OR UPDATE OF manager_id ON employees
FOR EACH ROW EXECUTE FUNCTION sync_employee_reporting_relationship();

INSERT INTO role_permissions (role, page, can_view, can_create, can_update, can_delete)
SELECT r.name, p.page,
       COALESCE(source.can_view, FALSE),
       COALESCE(source.can_create, FALSE),
       COALESCE(source.can_update, FALSE),
       COALESCE(source.can_delete, FALSE)
FROM roles r
CROSS JOIN (VALUES
    ('organizational_units'),
    ('organizational_assignments'),
    ('organizational_tree'),
    ('organizational_history')
) AS p(page)
LEFT JOIN role_permissions source
    ON source.role = r.name AND source.page = 'departments'
ON CONFLICT (role, page) DO NOTHING;
