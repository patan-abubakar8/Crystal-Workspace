package dto

import "time"

type CreateOrganizationalUnitRequest struct {
	Name        string `json:"name"`
	Code        string `json:"code"`
	Description string `json:"description"`
	UnitType    string `json:"unit_type"`
	ParentID    *int64 `json:"parent_id"`
}

type UpdateOrganizationalUnitRequest struct {
	Name        *string `json:"name"`
	Code        *string `json:"code"`
	Description *string `json:"description"`
	ParentID    *int64  `json:"parent_id"`
	Status      *string `json:"status"`
}

type AssignOrganizationalLeaderRequest struct {
	EmployeeID     int    `json:"employee_id"`
	LeadershipType string `json:"leadership_type"`
	Notes          string `json:"notes"`
	EffectiveFrom  string `json:"effective_from"`
}

type AssignEmployeeRequest struct {
	EmployeeID           int       `json:"employee_id"`
	OrganizationalUnitID int64     `json:"organizational_unit_id"`
	AssignmentType       string    `json:"assignment_type"`
	EffectiveFrom        time.Time `json:"effective_from"`
	Notes                string    `json:"notes"`
}

type TransferEmployeeRequest struct {
	EmployeeID    int       `json:"employee_id"`
	FromUnitID    int64     `json:"from_organizational_unit_id"`
	ToUnitID      int64     `json:"to_organizational_unit_id"`
	EffectiveFrom time.Time `json:"effective_from"`
	Notes         string    `json:"notes"`
}

type SetReportingRelationshipRequest struct {
	EmployeeID    int       `json:"employee_id"`
	ManagerID     int       `json:"manager_id"`
	EffectiveFrom time.Time `json:"effective_from"`
	Reason        string    `json:"reason"`
}
