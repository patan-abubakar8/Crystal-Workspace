CREATE TABLE IF NOT EXISTS project_budget_adjustments (
    id SERIAL PRIMARY KEY,
    project_id INT NOT NULL REFERENCES projects(id) ON DELETE CASCADE,
    request_title VARCHAR(200) NOT NULL,
    description TEXT,
    requester_employee_id INT NOT NULL REFERENCES employees(id) ON DELETE RESTRICT,
    requested_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    client_requirement_change BOOLEAN NOT NULL DEFAULT FALSE,
    additional_estimated_hours NUMERIC(12,2) NOT NULL DEFAULT 0,
    impact_summary TEXT,
    budget_impact_hours NUMERIC(12,2) NOT NULL DEFAULT 0,
    approval_status VARCHAR(50) NOT NULL DEFAULT 'Pending',
    approver_employee_id INT REFERENCES employees(id) ON DELETE SET NULL,
    approval_comments TEXT,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX IF NOT EXISTS idx_project_budget_adjustments_project_id
    ON project_budget_adjustments(project_id);
CREATE INDEX IF NOT EXISTS idx_project_budget_adjustments_status
    ON project_budget_adjustments(approval_status);
