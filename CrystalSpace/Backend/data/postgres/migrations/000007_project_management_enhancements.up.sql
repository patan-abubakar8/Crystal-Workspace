ALTER TABLE projects
    ADD COLUMN IF NOT EXISTS project_code VARCHAR(50),
    ADD COLUMN IF NOT EXISTS client_name VARCHAR(200),
    ADD COLUMN IF NOT EXISTS priority VARCHAR(40) NOT NULL DEFAULT 'Medium',
    ADD COLUMN IF NOT EXISTS project_type VARCHAR(80),
    ADD COLUMN IF NOT EXISTS total_budgeted_hours NUMERIC(12,2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS billable_hours_budget NUMERIC(12,2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS non_billable_allowance NUMERIC(12,2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS budget_alert_thresholds VARCHAR(100) NOT NULL DEFAULT '50,75,90,100';

ALTER TABLE task_items
    ADD COLUMN IF NOT EXISTS estimated_hours NUMERIC(12,2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS actual_hours NUMERIC(12,2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS billable_hours NUMERIC(12,2) NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS non_billable_hours NUMERIC(12,2) NOT NULL DEFAULT 0;

CREATE UNIQUE INDEX IF NOT EXISTS idx_projects_project_code
    ON projects (project_code)
    WHERE project_code IS NOT NULL AND project_code <> '';

CREATE INDEX IF NOT EXISTS idx_projects_status
    ON projects (status);
CREATE INDEX IF NOT EXISTS idx_projects_manager
    ON projects (project_manager_employee_id);

CREATE INDEX IF NOT EXISTS idx_task_items_status
    ON task_items (status);
