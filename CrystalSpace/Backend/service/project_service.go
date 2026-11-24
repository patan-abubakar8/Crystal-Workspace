package service

import (
	"context"
	"errors"
	"strings"
	"time"

	"crystalspace/backend/core/dto"
	"crystalspace/backend/core/interfaces"
	"crystalspace/backend/core/models"
)

type projectService struct {
	projRepo interfaces.ProjectRepository
}

func NewProjectService(projRepo interfaces.ProjectRepository) interfaces.ProjectService {
	return &projectService{projRepo: projRepo}
}

func (s *projectService) CreateProject(ctx context.Context, req dto.CreateProjectRequest) (*models.Project, error) {
	name := strings.TrimSpace(req.Name)
	if name == "" {
		return nil, errors.New("project name is required")
	}

	projectCode := strings.TrimSpace(req.ProjectCode)
	if projectCode == "" {
		return nil, errors.New("project code is required")
	}
	if req.TotalBudgetedHours <= 0 {
		return nil, errors.New("total budgeted hours must be greater than zero")
	}
	if req.ProjectManagerEmployeeID == nil || *req.ProjectManagerEmployeeID <= 0 {
		return nil, errors.New("an eligible team lead must be assigned as the project manager")
	}
	if !req.StartDate.IsZero() && req.EndDate != nil && req.EndDate.Before(req.StartDate) {
		return nil, errors.New("project end date must be on or after the start date")
	}

	status := models.ProjectStatus(req.Status)
	if status == "" {
		status = models.ProjectStatusPlanning
	}
	if req.BudgetAlertThresholds == "" {
		req.BudgetAlertThresholds = "50,75,90,100"
	}

	p := &models.Project{
		Name:                     name,
		ProjectCode:              projectCode,
		ClientName:               strings.TrimSpace(req.ClientName),
		Description:              req.Description,
		Priority:                 strings.TrimSpace(req.Priority),
		ProjectType:              strings.TrimSpace(req.ProjectType),
		StartDate:                req.StartDate,
		EndDate:                  req.EndDate,
		Status:                   status,
		TotalBudgetedHours:       req.TotalBudgetedHours,
		BillableHoursBudget:      req.BillableHoursBudget,
		NonBillableAllowance:     req.NonBillableAllowance,
		BudgetAlertThresholds:    req.BudgetAlertThresholds,
		OrganizationalUnitID:     req.OrganizationalUnitID,
		ProjectManagerEmployeeID: req.ProjectManagerEmployeeID,
	}

	if err := s.projRepo.CreateProject(ctx, p); err != nil {
		return nil, err
	}
	return p, nil
}

func (s *projectService) GetProjectByID(ctx context.Context, id int) (*models.Project, error) {
	return s.projRepo.GetProjectByID(ctx, id)
}

func (s *projectService) ListProjects(ctx context.Context) ([]*models.Project, error) {
	return s.projRepo.ListProjects(ctx)
}

func (s *projectService) CreateTask(ctx context.Context, req dto.CreateTaskRequest) (*models.TaskItem, error) {
	title := strings.TrimSpace(req.Title)
	if title == "" {
		return nil, errors.New("task title is required")
	}

	priority := req.Priority
	if priority == "" {
		priority = "Medium"
	}

	t := &models.TaskItem{
		ProjectID:            req.ProjectID,
		Title:                title,
		Description:          req.Description,
		Status:               models.TaskStatusTodo,
		Priority:             priority,
		EstimatedHours:       req.EstimatedHours,
		ActualHours:          req.ActualHours,
		BillableHours:        req.BillableHours,
		NonBillableHours:     req.NonBillableHours,
		AssignedToEmployeeID: req.AssignedToEmployeeID,
		DueDate:              req.DueDate,
	}

	if err := s.projRepo.CreateTask(ctx, t); err != nil {
		return nil, err
	}
	return t, nil
}

func (s *projectService) ListTasks(ctx context.Context, projectID int) ([]*models.TaskItem, error) {
	return s.projRepo.ListTasksByProject(ctx, projectID)
}

func (s *projectService) ListAllTasks(ctx context.Context, filter models.TaskFilter) (*models.TaskPage, error) {
	if filter.Page < 1 {
		filter.Page = 1
	}
	if filter.PageSize < 1 {
		filter.PageSize = 25
	}
	if filter.PageSize > 100 {
		filter.PageSize = 100
	}
	if filter.Status != nil && !filter.Status.IsValid() {
		return nil, errors.New("invalid task status")
	}
	switch filter.Priority {
	case "", "Low", "Medium", "High", "Urgent":
	default:
		return nil, errors.New("invalid task priority")
	}
	return s.projRepo.ListTasks(ctx, filter)
}

func (s *projectService) UpdateTaskStatus(ctx context.Context, taskID int, status models.TaskStatus) error {
	if !status.IsValid() {
		return errors.New("invalid task status")
	}
	return s.projRepo.UpdateTaskStatus(ctx, taskID, status)
}

func (s *projectService) AddProjectMember(ctx context.Context, projectID int, req dto.AddProjectMemberRequest) (*models.ProjectMember, error) {
	if req.EmployeeID == 0 {
		return nil, errors.New("employee id is required")
	}
	role := strings.TrimSpace(req.ProjectRole)
	if role == "" {
		role = "Contributor"
	}
	if req.AllocatedHours < 0 {
		return nil, errors.New("allocated hours cannot be negative")
	}
	if req.AllocationStart.IsZero() {
		req.AllocationStart = time.Now().UTC()
	}
	member := &models.ProjectMember{
		ProjectID:       projectID,
		EmployeeID:      req.EmployeeID,
		ProjectRole:     role,
		AllocatedHours:  req.AllocatedHours,
		AllocationStart: req.AllocationStart,
		AllocationEnd:   req.AllocationEnd,
	}
	if err := s.projRepo.AddProjectMember(ctx, member); err != nil {
		return nil, err
	}
	return member, nil
}

func (s *projectService) ListProjectMembers(ctx context.Context, projectID int) ([]*models.ProjectMember, error) {
	return s.projRepo.ListProjectMembers(ctx, projectID)
}

func (s *projectService) UpdateProjectMember(ctx context.Context, projectID, memberID int, req dto.UpdateProjectMemberRequest) (*models.ProjectMember, error) {
	members, err := s.projRepo.ListProjectMembers(ctx, projectID)
	if err != nil {
		return nil, err
	}
	var current *models.ProjectMember
	for _, member := range members {
		if member.ID == memberID {
			current = member
			break
		}
	}
	if current == nil {
		return nil, errors.New("project member not found")
	}
	if req.ProjectRole != "" {
		current.ProjectRole = req.ProjectRole
	}
	if req.AllocatedHours >= 0 {
		current.AllocatedHours = req.AllocatedHours
	}
	if req.AllocationStart != nil {
		current.AllocationStart = *req.AllocationStart
	}
	if req.AllocationEnd != nil {
		current.AllocationEnd = req.AllocationEnd
	}
	if err := s.projRepo.UpdateProjectMember(ctx, current); err != nil {
		return nil, err
	}
	return current, nil
}

func (s *projectService) RemoveProjectMember(ctx context.Context, projectID, memberID int) error {
	return s.projRepo.RemoveProjectMember(ctx, projectID, memberID)
}

func (s *projectService) CreateBudgetAdjustment(ctx context.Context, projectID int, req dto.CreateBudgetAdjustmentRequest) (*models.ProjectBudgetAdjustment, error) {
	if projectID <= 0 {
		return nil, errors.New("project id is required")
	}
	if strings.TrimSpace(req.RequestTitle) == "" {
		return nil, errors.New("budget adjustment title is required")
	}
	if req.RequesterEmployeeID == 0 {
		return nil, errors.New("requester employee id is required")
	}
	if req.BudgetImpactHours < 0 {
		return nil, errors.New("budget impact hours cannot be negative")
	}
	if req.AdditionalEstimatedHours < 0 {
		return nil, errors.New("additional estimated hours cannot be negative")
	}

	status := strings.TrimSpace(req.ApprovalStatus)
	if status == "" {
		status = "Pending"
	}

	adj := &models.ProjectBudgetAdjustment{
		ProjectID:                projectID,
		RequestTitle:             strings.TrimSpace(req.RequestTitle),
		Description:              strings.TrimSpace(req.Description),
		RequesterEmployeeID:      req.RequesterEmployeeID,
		RequestedAt:              time.Now().UTC(),
		ClientRequirementChange:  req.ClientRequirementChange,
		AdditionalEstimatedHours: req.AdditionalEstimatedHours,
		ImpactSummary:            strings.TrimSpace(req.ImpactSummary),
		BudgetImpactHours:        req.BudgetImpactHours,
		ApprovalStatus:           status,
		ApproverEmployeeID:       req.ApproverEmployeeID,
		ApprovalComments:         strings.TrimSpace(req.ApprovalComments),
	}
	if err := s.projRepo.CreateBudgetAdjustment(ctx, adj); err != nil {
		return nil, err
	}
	return adj, nil
}

func (s *projectService) ListBudgetAdjustments(ctx context.Context, projectID int) ([]*models.ProjectBudgetAdjustment, error) {
	return s.projRepo.ListBudgetAdjustments(ctx, projectID)
}

func (s *projectService) GetProjectDashboardSummary(ctx context.Context, projectID int) (*models.ProjectDashboardSummary, error) {
	return s.projRepo.GetProjectDashboardSummary(ctx, projectID)
}
