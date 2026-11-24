package data

import (
	"context"
	"errors"
	"fmt"
	"strings"
	"time"

	"crystalspace/backend/core/interfaces"
	"crystalspace/backend/core/models"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

type projectRepository struct {
	pool *pgxpool.Pool
}

func NewProjectRepository(pool *pgxpool.Pool) interfaces.ProjectRepository {
	return &projectRepository{pool: pool}
}

func (r *projectRepository) CreateProject(ctx context.Context, p *models.Project) error {
	if p.ProjectManagerEmployeeID == nil || *p.ProjectManagerEmployeeID <= 0 {
		return errors.New("an eligible team lead must be assigned as the project manager")
	}
	tx, err := r.pool.Begin(ctx)
	if err != nil {
		return fmt.Errorf("failed to begin project creation: %w", err)
	}
	defer tx.Rollback(ctx)

	var unitDepartmentID *int
	if p.OrganizationalUnitID != nil {
		err := tx.QueryRow(ctx, `
			SELECT department_id FROM organizational_units
			WHERE id=$1 AND status='active' FOR SHARE
		`, *p.OrganizationalUnitID).Scan(&unitDepartmentID)
		if errors.Is(err, pgx.ErrNoRows) {
			return errors.New("active organizational unit not found")
		}
		if err != nil {
			return fmt.Errorf("failed to load project organizational unit: %w", err)
		}
	}
	{
		var managerStatus string
		err := tx.QueryRow(ctx, `
			SELECT status FROM employees WHERE id=$1 FOR SHARE
		`, *p.ProjectManagerEmployeeID).Scan(&managerStatus)
		if errors.Is(err, pgx.ErrNoRows) {
			return errors.New("project manager employee not found")
		}
		if err != nil {
			return fmt.Errorf("failed to load project manager: %w", err)
		}
		if managerStatus != "Active" {
			return errors.New("project manager must be an active employee")
		}
		var teamLeadMatch bool
		err = tx.QueryRow(ctx, `
			SELECT EXISTS (
				SELECT 1
				FROM organizational_leadership_assignments ola
				JOIN organizational_units ou ON ou.id = ola.organizational_unit_id
				WHERE ola.employee_id = $1
				  AND ola.leadership_type = 'team_lead'
				  AND ola.effective_to IS NULL
				  AND ola.effective_from <= CURRENT_TIMESTAMP
				  AND ou.status = 'active'
				  AND ($2::INTEGER IS NULL OR ou.department_id = $2)
			)
		`, *p.ProjectManagerEmployeeID, unitDepartmentID).Scan(&teamLeadMatch)
		if err != nil {
			return fmt.Errorf("failed to validate project manager team lead assignment: %w", err)
		}
		if !teamLeadMatch {
			return errors.New("project manager must have an active team lead assignment in the selected department")
		}
	}

	var existingID int
	err = tx.QueryRow(ctx, `SELECT id FROM projects WHERE project_code = $1`, p.ProjectCode).Scan(&existingID)
	if err == nil {
		return fmt.Errorf("project code %s is already in use", p.ProjectCode)
	}
	if !errors.Is(err, pgx.ErrNoRows) {
		return fmt.Errorf("failed to validate project code uniqueness: %w", err)
	}

	query := `
		INSERT INTO projects (
			name, project_code, client_name, description, priority, project_type,
			start_date, end_date, status, total_budgeted_hours,
			billable_hours_budget, non_billable_allowance, budget_alert_thresholds,
			organizational_unit_id, project_manager_employee_id, created_at, updated_at
		)
		VALUES ($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17)
		RETURNING id, created_at, updated_at
	`
	now := time.Now().UTC()
	err = tx.QueryRow(ctx, query,
		p.Name, p.ProjectCode, p.ClientName, p.Description, p.Priority, p.ProjectType,
		p.StartDate, p.EndDate, p.Status, p.TotalBudgetedHours,
		p.BillableHoursBudget, p.NonBillableAllowance, p.BudgetAlertThresholds,
		p.OrganizationalUnitID, p.ProjectManagerEmployeeID, now, now,
	).
		Scan(&p.ID, &p.CreatedAt, &p.UpdatedAt)
	if err != nil {
		return fmt.Errorf("failed to create project: %w", err)
	}
	if err := tx.Commit(ctx); err != nil {
		return fmt.Errorf("failed to commit project creation: %w", err)
	}
	return nil
}

func (r *projectRepository) GetProjectByID(ctx context.Context, id int) (*models.Project, error) {
	query := `
		SELECT id, name, project_code, client_name, description, priority, project_type,
		       start_date, end_date, status, total_budgeted_hours,
		       billable_hours_budget, non_billable_allowance, budget_alert_thresholds,
		       organizational_unit_id, project_manager_employee_id, created_at, updated_at
		FROM projects
		WHERE id = $1
	`
	var p models.Project
	err := r.pool.QueryRow(ctx, query, id).
		Scan(&p.ID, &p.Name, &p.ProjectCode, &p.ClientName, &p.Description, &p.Priority, &p.ProjectType,
			&p.StartDate, &p.EndDate, &p.Status, &p.TotalBudgetedHours,
			&p.BillableHoursBudget, &p.NonBillableAllowance, &p.BudgetAlertThresholds,
			&p.OrganizationalUnitID, &p.ProjectManagerEmployeeID, &p.CreatedAt, &p.UpdatedAt)
	if err != nil {
		if errors.Is(err, pgx.ErrNoRows) {
			return nil, errors.New("project not found")
		}
		return nil, fmt.Errorf("failed to get project: %w", err)
	}
	return &p, nil
}

func (r *projectRepository) ListProjects(ctx context.Context) ([]*models.Project, error) {
	query := `
		SELECT id, name, project_code, client_name, description, priority, project_type,
		       start_date, end_date, status, total_budgeted_hours,
		       billable_hours_budget, non_billable_allowance, budget_alert_thresholds,
		       organizational_unit_id, project_manager_employee_id, created_at, updated_at
		FROM projects
		ORDER BY created_at DESC
	`
	rows, err := r.pool.Query(ctx, query)
	if err != nil {
		return nil, fmt.Errorf("failed to list projects: %w", err)
	}
	defer rows.Close()

	var projects []*models.Project
	for rows.Next() {
		var p models.Project
		if err := rows.Scan(&p.ID, &p.Name, &p.ProjectCode, &p.ClientName, &p.Description, &p.Priority, &p.ProjectType,
			&p.StartDate, &p.EndDate, &p.Status, &p.TotalBudgetedHours,
			&p.BillableHoursBudget, &p.NonBillableAllowance, &p.BudgetAlertThresholds,
			&p.OrganizationalUnitID, &p.ProjectManagerEmployeeID, &p.CreatedAt, &p.UpdatedAt); err != nil {
			return nil, err
		}
		projects = append(projects, &p)
	}
	return projects, nil
}

func (r *projectRepository) CreateTask(ctx context.Context, t *models.TaskItem) error {
	query := `
		INSERT INTO task_items (
			project_id, title, description, status, priority,
			estimated_hours, actual_hours, billable_hours, non_billable_hours,
			assigned_to_employee_id, due_date, created_at, updated_at
		) VALUES ($1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13)
		RETURNING id, created_at, updated_at
	`
	now := time.Now().UTC()
	err := r.pool.QueryRow(ctx, query,
		t.ProjectID, t.Title, t.Description, t.Status, t.Priority,
		t.EstimatedHours, t.ActualHours, t.BillableHours, t.NonBillableHours,
		t.AssignedToEmployeeID, t.DueDate, now, now,
	).Scan(&t.ID, &t.CreatedAt, &t.UpdatedAt)
	if err != nil {
		return fmt.Errorf("failed to create task: %w", err)
	}
	return nil
}

func (r *projectRepository) ListTasksByProject(ctx context.Context, projectID int) ([]*models.TaskItem, error) {
	query := `
		SELECT 
			t.id, t.project_id, p.name, t.title, COALESCE(t.description, ''),
			t.status, t.priority, t.estimated_hours, t.actual_hours,
			t.billable_hours, t.non_billable_hours, t.assigned_to_employee_id,
			COALESCE(e.first_name || ' ' || e.last_name, ''),
			t.due_date, t.created_at, t.updated_at
		FROM task_items t
		JOIN projects p ON t.project_id = p.id
		LEFT JOIN employees e ON t.assigned_to_employee_id = e.id
		WHERE t.project_id = $1
		ORDER BY t.created_at DESC
	`
	rows, err := r.pool.Query(ctx, query, projectID)
	if err != nil {
		return nil, fmt.Errorf("failed to list tasks: %w", err)
	}
	defer rows.Close()

	var tasks []*models.TaskItem
	for rows.Next() {
		var t models.TaskItem
		if err := rows.Scan(
			&t.ID, &t.ProjectID, &t.ProjectName, &t.Title, &t.Description,
			&t.Status, &t.Priority, &t.EstimatedHours, &t.ActualHours,
			&t.BillableHours, &t.NonBillableHours, &t.AssignedToEmployeeID, &t.AssigneeName,
			&t.DueDate, &t.CreatedAt, &t.UpdatedAt,
		); err != nil {
			return nil, err
		}
		tasks = append(tasks, &t)
	}
	return tasks, nil
}

func (r *projectRepository) ListTasks(ctx context.Context, filter models.TaskFilter) (*models.TaskPage, error) {
	args := make([]interface{}, 0, 12)
	conditions := make([]string, 0, 12)
	addCondition := func(expression string, value interface{}) {
		args = append(args, value)
		conditions = append(conditions, fmt.Sprintf(expression, len(args)))
	}

	if filter.Search != "" {
		args = append(args, "%"+filter.Search+"%")
		conditions = append(conditions, fmt.Sprintf(
			"(t.title ILIKE $%d OR COALESCE(t.description, '') ILIKE $%d)",
			len(args), len(args),
		))
	}
	if filter.ProjectID != nil {
		addCondition("t.project_id = $%d", *filter.ProjectID)
	}
	if filter.EmployeeID != nil {
		addCondition("t.assigned_to_employee_id = $%d", *filter.EmployeeID)
	}
	if filter.DepartmentID != nil {
		addCondition(`EXISTS (
			SELECT 1 FROM employees e_filter
			WHERE e_filter.id = t.assigned_to_employee_id AND e_filter.department_id = $%d
		)`, *filter.DepartmentID)
	}
	if filter.TeamID != nil {
		addCondition(`EXISTS (
			SELECT 1
			FROM employee_organizational_assignments a_filter
			WHERE a_filter.employee_id = t.assigned_to_employee_id
			  AND a_filter.organizational_unit_id = $%d
			  AND a_filter.unit_type IN ('team', 'sub-team')
			  AND a_filter.effective_to IS NULL
			  AND a_filter.effective_from <= CURRENT_TIMESTAMP
		)`, *filter.TeamID)
	}
	if filter.Status != nil {
		addCondition("t.status = $%d", *filter.Status)
	}
	if filter.Priority != "" {
		addCondition("t.priority = $%d", filter.Priority)
	}
	if filter.DueFrom != nil {
		addCondition("t.due_date >= $%d", *filter.DueFrom)
	}
	if filter.DueTo != nil {
		addCondition("t.due_date <= $%d", *filter.DueTo)
	}
	if filter.CreatedFrom != nil {
		addCondition("t.created_at >= $%d", *filter.CreatedFrom)
	}
	if filter.CreatedTo != nil {
		addCondition("t.created_at < $%d", filter.CreatedTo.AddDate(0, 0, 1))
	}
	if filter.Overdue {
		conditions = append(conditions, "t.due_date < CURRENT_DATE AND t.status <> 'Done'")
	}
	if filter.Unassigned {
		conditions = append(conditions, "t.assigned_to_employee_id IS NULL")
	}

	where := ""
	if len(conditions) > 0 {
		where = "WHERE " + strings.Join(conditions, " AND ")
	}

	var total int
	countQuery := "SELECT COUNT(*) FROM task_items t " + where
	if err := r.pool.QueryRow(ctx, countQuery, args...).Scan(&total); err != nil {
		return nil, fmt.Errorf("failed to count tasks: %w", err)
	}

	sortColumns := map[string]string{
		"title":           "t.title",
		"project":         "p.name",
		"priority":        "t.priority",
		"status":          "t.status",
		"due_date":        "t.due_date",
		"created_at":      "t.created_at",
		"updated_at":      "t.updated_at",
		"estimated_hours": "t.estimated_hours",
		"actual_hours":    "t.actual_hours",
		"assignee":        "assignee_name",
	}
	sortColumn, ok := sortColumns[filter.SortBy]
	if !ok {
		sortColumn = "t.created_at"
	}
	sortDirection := "DESC"
	if strings.EqualFold(filter.SortDir, "asc") {
		sortDirection = "ASC"
	}

	page := filter.Page
	if page < 1 {
		page = 1
	}
	pageSize := filter.PageSize
	if pageSize < 1 {
		pageSize = 25
	}
	if pageSize > 100 {
		pageSize = 100
	}

	listArgs := append(append([]interface{}{}, args...), pageSize, (page-1)*pageSize)
	limitPosition := len(args) + 1
	offsetPosition := len(args) + 2
	query := fmt.Sprintf(`
		SELECT t.id, t.project_id, p.name, t.title, COALESCE(t.description, ''),
		       t.status, t.priority, t.estimated_hours, t.actual_hours,
		       t.billable_hours, t.non_billable_hours, t.assigned_to_employee_id,
		       COALESCE(e.first_name || ' ' || e.last_name, '') AS assignee_name,
		       t.due_date, t.created_at, t.updated_at
		FROM task_items t
		JOIN projects p ON t.project_id = p.id
		LEFT JOIN employees e ON e.id = t.assigned_to_employee_id
		%s
		ORDER BY %s %s, t.id DESC
		LIMIT $%d OFFSET $%d
	`, where, sortColumn, sortDirection, limitPosition, offsetPosition)

	rows, err := r.pool.Query(ctx, query, listArgs...)
	if err != nil {
		return nil, fmt.Errorf("failed to list tasks: %w", err)
	}
	defer rows.Close()

	items := make([]*models.TaskItem, 0, pageSize)
	for rows.Next() {
		var task models.TaskItem
		if err := rows.Scan(
			&task.ID, &task.ProjectID, &task.ProjectName, &task.Title, &task.Description,
			&task.Status, &task.Priority, &task.EstimatedHours, &task.ActualHours,
			&task.BillableHours, &task.NonBillableHours, &task.AssignedToEmployeeID,
			&task.AssigneeName, &task.DueDate, &task.CreatedAt, &task.UpdatedAt,
		); err != nil {
			return nil, fmt.Errorf("failed to scan task: %w", err)
		}
		items = append(items, &task)
	}
	if err := rows.Err(); err != nil {
		return nil, fmt.Errorf("failed while listing tasks: %w", err)
	}

	totalPages := 1
	if total > 0 {
		totalPages = (total + pageSize - 1) / pageSize
	}
	return &models.TaskPage{
		Items: items, Total: total, Page: page, PageSize: pageSize, TotalPage: totalPages,
	}, nil
}

func (r *projectRepository) UpdateTaskStatus(ctx context.Context, taskID int, status models.TaskStatus) error {
	query := `UPDATE task_items SET status = $1, updated_at = $2 WHERE id = $3`
	result, err := r.pool.Exec(ctx, query, status, time.Now().UTC(), taskID)
	if err != nil {
		return fmt.Errorf("failed to update task status: %w", err)
	}
	if result.RowsAffected() == 0 {
		return errors.New("task not found")
	}
	return nil
}

func (r *projectRepository) AddProjectMember(ctx context.Context, member *models.ProjectMember) error {
	query := `
		INSERT INTO project_members (
			project_id, employee_id, project_role, allocated_hours,
			allocation_start, allocation_end, created_at, updated_at
		) VALUES ($1,$2,$3,$4,$5,$6,$7,$8)
		RETURNING id, created_at, updated_at
	`
	now := time.Now().UTC()
	if member.AllocationStart.IsZero() {
		member.AllocationStart = now
	}
	if err := r.pool.QueryRow(ctx, query,
		member.ProjectID, member.EmployeeID, member.ProjectRole, member.AllocatedHours,
		member.AllocationStart, member.AllocationEnd, now, now,
	).Scan(&member.ID, &member.CreatedAt, &member.UpdatedAt); err != nil {
		return fmt.Errorf("failed to add project member: %w", err)
	}
	return nil
}

func (r *projectRepository) ListProjectMembers(ctx context.Context, projectID int) ([]*models.ProjectMember, error) {
	query := `
		SELECT pm.id, pm.project_id, pm.employee_id, CONCAT(e.first_name, ' ', e.last_name), e.email,
		       pm.project_role, pm.allocated_hours, pm.allocation_start, pm.allocation_end,
		       pm.created_at, pm.updated_at
		FROM project_members pm
		JOIN employees e ON e.id = pm.employee_id
		WHERE pm.project_id = $1
		ORDER BY pm.created_at ASC
	`
	rows, err := r.pool.Query(ctx, query, projectID)
	if err != nil {
		return nil, fmt.Errorf("failed to list project members: %w", err)
	}
	defer rows.Close()

	var members []*models.ProjectMember
	for rows.Next() {
		var member models.ProjectMember
		if err := rows.Scan(
			&member.ID, &member.ProjectID, &member.EmployeeID, &member.EmployeeName, &member.EmployeeEmail,
			&member.ProjectRole, &member.AllocatedHours, &member.AllocationStart, &member.AllocationEnd,
			&member.CreatedAt, &member.UpdatedAt,
		); err != nil {
			return nil, err
		}
		members = append(members, &member)
	}
	return members, nil
}

func (r *projectRepository) UpdateProjectMember(ctx context.Context, member *models.ProjectMember) error {
	query := `
		UPDATE project_members
		SET project_role = $1,
		    allocated_hours = $2,
		    allocation_start = $3,
		    allocation_end = $4,
		    updated_at = $5
		WHERE id = $6 AND project_id = $7
	`
	_, err := r.pool.Exec(ctx, query,
		member.ProjectRole, member.AllocatedHours, member.AllocationStart, member.AllocationEnd,
		time.Now().UTC(), member.ID, member.ProjectID,
	)
	if err != nil {
		return fmt.Errorf("failed to update project member: %w", err)
	}
	return nil
}

func (r *projectRepository) RemoveProjectMember(ctx context.Context, projectID, memberID int) error {
	query := `DELETE FROM project_members WHERE id = $1 AND project_id = $2`
	result, err := r.pool.Exec(ctx, query, memberID, projectID)
	if err != nil {
		return fmt.Errorf("failed to remove project member: %w", err)
	}
	if result.RowsAffected() == 0 {
		return errors.New("project member not found")
	}
	return nil
}

func (r *projectRepository) CreateBudgetAdjustment(ctx context.Context, adj *models.ProjectBudgetAdjustment) error {
	if adj.RequestedAt.IsZero() {
		adj.RequestedAt = time.Now().UTC()
	}
	if adj.ApprovalStatus == "" {
		adj.ApprovalStatus = "Pending"
	}
	query := `
		INSERT INTO project_budget_adjustments (
			project_id, request_title, description, requester_employee_id,
			requested_at, client_requirement_change, additional_estimated_hours,
			impact_summary, budget_impact_hours, approval_status,
			approver_employee_id, approval_comments, created_at, updated_at
		) VALUES ($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14)
		RETURNING id, created_at, updated_at
	`
	now := time.Now().UTC()
	if err := r.pool.QueryRow(ctx, query,
		adj.ProjectID,
		adj.RequestTitle,
		adj.Description,
		adj.RequesterEmployeeID,
		adj.RequestedAt,
		adj.ClientRequirementChange,
		adj.AdditionalEstimatedHours,
		adj.ImpactSummary,
		adj.BudgetImpactHours,
		adj.ApprovalStatus,
		adj.ApproverEmployeeID,
		adj.ApprovalComments,
		now,
		now,
	).Scan(&adj.ID, &adj.CreatedAt, &adj.UpdatedAt); err != nil {
		return fmt.Errorf("failed to create project budget adjustment: %w", err)
	}
	return nil
}

func (r *projectRepository) ListBudgetAdjustments(ctx context.Context, projectID int) ([]*models.ProjectBudgetAdjustment, error) {
	query := `
		SELECT pba.id, pba.project_id, pba.request_title, COALESCE(pba.description, ''),
		       pba.requester_employee_id, CONCAT(req.first_name, ' ', req.last_name),
		       pba.requested_at, pba.client_requirement_change, pba.additional_estimated_hours,
		       COALESCE(pba.impact_summary, ''), pba.budget_impact_hours, pba.approval_status,
		       pba.approver_employee_id, COALESCE(CONCAT(app.first_name, ' ', app.last_name), ''),
		       COALESCE(pba.approval_comments, ''), pba.created_at, pba.updated_at
		FROM project_budget_adjustments pba
		LEFT JOIN employees req ON req.id = pba.requester_employee_id
		LEFT JOIN employees app ON app.id = pba.approver_employee_id
		WHERE pba.project_id = $1
		ORDER BY pba.requested_at DESC
	`
	rows, err := r.pool.Query(ctx, query, projectID)
	if err != nil {
		return nil, fmt.Errorf("failed to list project budget adjustments: %w", err)
	}
	defer rows.Close()

	var adjustments []*models.ProjectBudgetAdjustment
	for rows.Next() {
		var adj models.ProjectBudgetAdjustment
		if err := rows.Scan(
			&adj.ID,
			&adj.ProjectID,
			&adj.RequestTitle,
			&adj.Description,
			&adj.RequesterEmployeeID,
			&adj.RequesterName,
			&adj.RequestedAt,
			&adj.ClientRequirementChange,
			&adj.AdditionalEstimatedHours,
			&adj.ImpactSummary,
			&adj.BudgetImpactHours,
			&adj.ApprovalStatus,
			&adj.ApproverEmployeeID,
			&adj.ApproverName,
			&adj.ApprovalComments,
			&adj.CreatedAt,
			&adj.UpdatedAt,
		); err != nil {
			return nil, err
		}
		adjustments = append(adjustments, &adj)
	}
	return adjustments, nil
}

func (r *projectRepository) GetProjectDashboardSummary(ctx context.Context, projectID int) (*models.ProjectDashboardSummary, error) {
	project, err := r.GetProjectByID(ctx, projectID)
	if err != nil {
		return nil, err
	}
	members, err := r.ListProjectMembers(ctx, projectID)
	if err != nil {
		return nil, fmt.Errorf("failed to load members for project dashboard: %w", err)
	}
	adjustments, err := r.ListBudgetAdjustments(ctx, projectID)
	if err != nil {
		return nil, fmt.Errorf("failed to load budget adjustments for project dashboard: %w", err)
	}

	var totalAllocatedHours float64
	for _, member := range members {
		totalAllocatedHours += member.AllocatedHours
	}

	var approvedConsumedHours float64
	if err := r.pool.QueryRow(ctx, `
		SELECT COALESCE(SUM(actual_hours), 0)
		FROM task_items
		WHERE project_id = $1 AND status = $2
	`, projectID, models.TaskStatusDone).Scan(&approvedConsumedHours); err != nil {
		return nil, fmt.Errorf("failed to calculate project consumed hours: %w", err)
	}

	var pendingApprovals int
	if err := r.pool.QueryRow(ctx, `
		SELECT COUNT(*) FROM project_budget_adjustments
		WHERE project_id = $1 AND approval_status = 'Pending'
	`, projectID).Scan(&pendingApprovals); err != nil {
		return nil, fmt.Errorf("failed to count pending budget approvals: %w", err)
	}

	var openTasks int
	if err := r.pool.QueryRow(ctx, `
		SELECT COUNT(*) FROM task_items
		WHERE project_id = $1 AND status <> $2
	`, projectID, models.TaskStatusDone).Scan(&openTasks); err != nil {
		return nil, fmt.Errorf("failed to count open tasks: %w", err)
	}

	var outstandingChanges int
	if err := r.pool.QueryRow(ctx, `
		SELECT COUNT(*) FROM project_budget_adjustments
		WHERE project_id = $1 AND approval_status IN ('Pending', 'InReview')
	`, projectID).Scan(&outstandingChanges); err != nil {
		return nil, fmt.Errorf("failed to count outstanding change requests: %w", err)
	}

	remainingBudgetHours := project.TotalBudgetedHours - approvedConsumedHours
	budgetUtilization := 0.0
	if project.TotalBudgetedHours > 0 {
		budgetUtilization = (approvedConsumedHours / project.TotalBudgetedHours) * 100
	}

	return &models.ProjectDashboardSummary{
		Project:               project,
		TotalAllocatedHours:   totalAllocatedHours,
		ApprovedConsumedHours: approvedConsumedHours,
		RemainingBudgetHours:  remainingBudgetHours,
		BudgetUtilization:     budgetUtilization,
		PendingApprovals:      pendingApprovals,
		OpenTasks:             openTasks,
		OpenBugs:              0,
		OutstandingChanges:    outstandingChanges,
		Members:               members,
		Adjustments:           adjustments,
	}, nil
}
