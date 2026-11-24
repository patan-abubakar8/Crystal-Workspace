package models

import "time"

type ProjectStatus string

const (
	ProjectStatusDraft     ProjectStatus = "Draft"
	ProjectStatusPlanning  ProjectStatus = "Planning"
	ProjectStatusActive    ProjectStatus = "Active"
	ProjectStatusOnHold    ProjectStatus = "OnHold"
	ProjectStatusCompleted ProjectStatus = "Completed"
	ProjectStatusCancelled ProjectStatus = "Cancelled"
	ProjectStatusArchived  ProjectStatus = "Archived"
)

type TaskStatus string

const (
	TaskStatusBacklog    TaskStatus = "Backlog"
	TaskStatusTodo       TaskStatus = "Todo"
	TaskStatusInProgress TaskStatus = "InProgress"
	TaskStatusReview     TaskStatus = "Review"
	TaskStatusDone       TaskStatus = "Done"
)

func (s TaskStatus) IsValid() bool {
	switch s {
	case TaskStatusBacklog, TaskStatusTodo, TaskStatusInProgress, TaskStatusReview, TaskStatusDone:
		return true
	default:
		return false
	}
}

type TaskFilter struct {
	Search       string
	ProjectID    *int
	EmployeeID   *int
	DepartmentID *int
	TeamID       *int64
	Status       *TaskStatus
	Priority     string
	DueFrom      *time.Time
	DueTo        *time.Time
	CreatedFrom  *time.Time
	CreatedTo    *time.Time
	Overdue      bool
	Unassigned   bool
	SortBy       string
	SortDir      string
	Page         int
	PageSize     int
}

type TaskPage struct {
	Items     []*TaskItem `json:"items"`
	Total     int         `json:"total"`
	Page      int         `json:"page"`
	PageSize  int         `json:"page_size"`
	TotalPage int         `json:"total_page"`
}

type Project struct {
	ID                       int           `json:"id"`
	Name                     string        `json:"name"`
	ProjectCode              string        `json:"project_code,omitempty"`
	ClientName               string        `json:"client_name,omitempty"`
	Description              string        `json:"description,omitempty"`
	Priority                 string        `json:"priority,omitempty"`
	ProjectType              string        `json:"project_type,omitempty"`
	StartDate                time.Time     `json:"start_date"`
	EndDate                  *time.Time    `json:"end_date,omitempty"`
	Status                   ProjectStatus `json:"status"`
	TotalBudgetedHours       float64       `json:"total_budgeted_hours"`
	BillableHoursBudget      float64       `json:"billable_hours_budget,omitempty"`
	NonBillableAllowance     float64       `json:"non_billable_allowance,omitempty"`
	BudgetAlertThresholds    string        `json:"budget_alert_thresholds,omitempty"`
	OrganizationalUnitID     *int64        `json:"organizational_unit_id,omitempty"`
	ProjectManagerEmployeeID *int          `json:"project_manager_employee_id,omitempty"`
	CreatedAt                time.Time     `json:"created_at"`
	UpdatedAt                time.Time     `json:"updated_at"`
}

type TaskItem struct {
	ID                   int        `json:"id"`
	ProjectID            int        `json:"project_id"`
	ProjectName          string     `json:"project_name,omitempty"`
	Title                string     `json:"title"`
	Description          string     `json:"description,omitempty"`
	Status               TaskStatus `json:"status"`
	Priority             string     `json:"priority"` // Low, Medium, High, Urgent
	EstimatedHours       float64    `json:"estimated_hours,omitempty"`
	ActualHours          float64    `json:"actual_hours,omitempty"`
	BillableHours        float64    `json:"billable_hours,omitempty"`
	NonBillableHours     float64    `json:"non_billable_hours,omitempty"`
	AssignedToEmployeeID *int       `json:"assigned_to_employee_id,omitempty"`
	AssigneeName         string     `json:"assignee_name,omitempty"`
	DueDate              *time.Time `json:"due_date,omitempty"`
	CreatedAt            time.Time  `json:"created_at"`
	UpdatedAt            time.Time  `json:"updated_at"`
}

type ProjectMember struct {
	ID              int        `json:"id"`
	ProjectID       int        `json:"project_id"`
	EmployeeID      int        `json:"employee_id"`
	EmployeeName    string     `json:"employee_name,omitempty"`
	EmployeeEmail   string     `json:"employee_email,omitempty"`
	ProjectRole     string     `json:"project_role"`
	AllocatedHours  float64    `json:"allocated_hours"`
	AllocationStart time.Time  `json:"allocation_start"`
	AllocationEnd   *time.Time `json:"allocation_end,omitempty"`
	CreatedAt       time.Time  `json:"created_at"`
	UpdatedAt       time.Time  `json:"updated_at"`
}

type ProjectBudgetAdjustment struct {
	ID                       int       `json:"id"`
	ProjectID                int       `json:"project_id"`
	RequestTitle             string    `json:"request_title"`
	Description              string    `json:"description,omitempty"`
	RequesterEmployeeID      int       `json:"requester_employee_id"`
	RequesterName            string    `json:"requester_name,omitempty"`
	RequestedAt              time.Time `json:"requested_at"`
	ClientRequirementChange  bool      `json:"client_requirement_change"`
	AdditionalEstimatedHours float64   `json:"additional_estimated_hours"`
	ImpactSummary            string    `json:"impact_summary,omitempty"`
	BudgetImpactHours        float64   `json:"budget_impact_hours"`
	ApprovalStatus           string    `json:"approval_status"`
	ApproverEmployeeID       *int      `json:"approver_employee_id,omitempty"`
	ApproverName             string    `json:"approver_name,omitempty"`
	ApprovalComments         string    `json:"approval_comments,omitempty"`
	CreatedAt                time.Time `json:"created_at"`
	UpdatedAt                time.Time `json:"updated_at"`
}

type ProjectDashboardSummary struct {
	Project               *Project                   `json:"project,omitempty"`
	TotalAllocatedHours   float64                    `json:"total_allocated_hours"`
	ApprovedConsumedHours float64                    `json:"approved_consumed_hours"`
	RemainingBudgetHours  float64                    `json:"remaining_budget_hours"`
	BudgetUtilization     float64                    `json:"budget_utilization"`
	PendingApprovals      int                        `json:"pending_approvals"`
	OpenTasks             int                        `json:"open_tasks"`
	OpenBugs              int                        `json:"open_bugs"`
	OutstandingChanges    int                        `json:"outstanding_changes"`
	Members               []*ProjectMember           `json:"members,omitempty"`
	Adjustments           []*ProjectBudgetAdjustment `json:"adjustments,omitempty"`
}
