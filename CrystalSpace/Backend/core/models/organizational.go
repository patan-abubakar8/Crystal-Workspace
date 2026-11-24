package models

import "time"

type OrganizationalLeader struct {
	ID             int64      `json:"id"`
	LeadershipType string     `json:"leadership_type"`
	EmployeeID     int        `json:"employee_id"`
	EmployeeName   string     `json:"employee_name"`
	EmployeeEmail  string     `json:"employee_email"`
	IsPrimary      bool       `json:"is_primary"`
	EffectiveFrom  time.Time  `json:"effective_from"`
	EffectiveTo    *time.Time `json:"effective_to,omitempty"`
	Notes          string     `json:"notes,omitempty"`
}

type DepartmentHead struct {
	EmployeeID int    `json:"employee_id"`
	Name       string `json:"name"`
	Email      string `json:"email"`
}

type OrganizationalUnit struct {
	ID                 int64                  `json:"id"`
	DepartmentID       *int                   `json:"department_id,omitempty"`
	Name               string                 `json:"name"`
	Code               string                 `json:"code"`
	Description        string                 `json:"description,omitempty"`
	UnitType           string                 `json:"unit_type"`
	ParentID           *int64                 `json:"parent_id,omitempty"`
	ParentDepartmentID *int64                 `json:"parent_department_id,omitempty"`
	ParentName         string                 `json:"parent_name,omitempty"`
	Status             string                 `json:"status"`
	CreatedAt          time.Time              `json:"created_at"`
	UpdatedAt          time.Time              `json:"updated_at"`
	DepartmentHead     *DepartmentHead        `json:"department_head,omitempty"`
	Leadership         []OrganizationalLeader `json:"leadership,omitempty"`
	EmployeeCount      int                    `json:"employee_count"`
	TeamCount          int                    `json:"team_count,omitempty"`
	Children           []*OrganizationalUnit  `json:"children,omitempty"`
}

type EmployeeOrganizationalAssignment struct {
	ID                   int64      `json:"id"`
	EmployeeID           int        `json:"employee_id"`
	EmployeeName         string     `json:"employee_name,omitempty"`
	EmployeeEmail        string     `json:"employee_email,omitempty"`
	EmployeeStatus       string     `json:"employee_status,omitempty"`
	OrganizationalUnitID int64      `json:"organizational_unit_id"`
	UnitName             string     `json:"unit_name,omitempty"`
	UnitType             string     `json:"unit_type"`
	AssignmentType       string     `json:"assignment_type"`
	EffectiveFrom        time.Time  `json:"effective_from"`
	EffectiveTo          *time.Time `json:"effective_to,omitempty"`
	Notes                string     `json:"notes,omitempty"`
}

type ReportingRelationship struct {
	ID            int64      `json:"id"`
	EmployeeID    int        `json:"employee_id"`
	EmployeeName  string     `json:"employee_name,omitempty"`
	ManagerID     int        `json:"manager_id"`
	ManagerName   string     `json:"manager_name,omitempty"`
	EffectiveFrom time.Time  `json:"effective_from"`
	EffectiveTo   *time.Time `json:"effective_to,omitempty"`
	Reason        string     `json:"reason,omitempty"`
}

type OrganizationalHistoryEntry struct {
	ID            int64     `json:"id"`
	EntityType    string    `json:"entity_type"`
	EntityID      int64     `json:"entity_id"`
	Action        string    `json:"action"`
	PreviousValue any       `json:"previous_value,omitempty"`
	NewValue      any       `json:"new_value,omitempty"`
	ChangedBy     *string   `json:"changed_by,omitempty"`
	EffectiveAt   time.Time `json:"effective_at"`
	Reason        string    `json:"reason,omitempty"`
}
