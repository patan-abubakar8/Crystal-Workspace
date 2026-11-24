CREATE TABLE IF NOT EXISTS project_members (
    id SERIAL PRIMARY KEY,
    project_id INT NOT NULL REFERENCES projects(id) ON DELETE CASCADE,
    employee_id INT NOT NULL REFERENCES employees(id) ON DELETE RESTRICT,
    project_role VARCHAR(80) NOT NULL DEFAULT 'Contributor',
    allocated_hours NUMERIC(12,2) NOT NULL DEFAULT 0,
    allocation_start TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    allocation_end TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT project_members_allocations_check CHECK (allocated_hours >= 0)
);

CREATE UNIQUE INDEX IF NOT EXISTS uq_project_member_active
    ON project_members (project_id, employee_id)
    WHERE allocation_end IS NULL;
CREATE INDEX IF NOT EXISTS idx_project_members_project_id
    ON project_members (project_id);
CREATE INDEX IF NOT EXISTS idx_project_members_employee_id
    ON project_members (employee_id);
