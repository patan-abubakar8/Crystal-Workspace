package handlers

import (
	"encoding/json"
	"fmt"
	"net/http"
	"strconv"
	"time"

	"crystalspace/backend/core/dto"
	"crystalspace/backend/core/interfaces"
	"crystalspace/backend/core/models"
	"crystalspace/backend/pkg/response"

	"github.com/go-chi/chi/v5"
)

type ProjectHandler struct {
	projService interfaces.ProjectService
}

func NewProjectHandler(projService interfaces.ProjectService) *ProjectHandler {
	return &ProjectHandler{projService: projService}
}

func (h *ProjectHandler) ListProjects(w http.ResponseWriter, r *http.Request) {
	projects, err := h.projService.ListProjects(r.Context())
	if err != nil {
		response.Error(w, http.StatusInternalServerError, err.Error())
		return
	}
	response.JSON(w, http.StatusOK, projects, "Projects retrieved successfully")
}

func (h *ProjectHandler) GetProject(w http.ResponseWriter, r *http.Request) {
	idStr := chi.URLParam(r, "id")
	projectID, err := strconv.Atoi(idStr)
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid project ID")
		return
	}

	project, err := h.projService.GetProjectByID(r.Context(), projectID)
	if err != nil {
		response.Error(w, http.StatusNotFound, err.Error())
		return
	}
	response.JSON(w, http.StatusOK, project, "Project retrieved successfully")
}

func (h *ProjectHandler) CreateProject(w http.ResponseWriter, r *http.Request) {
	var req dto.CreateProjectRequest
	if err := json.NewDecoder(r.Body).Decode(&req); err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid payload")
		return
	}

	p, err := h.projService.CreateProject(r.Context(), req)
	if err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	response.JSON(w, http.StatusCreated, p, "Project created successfully")
}

func (h *ProjectHandler) ListTasks(w http.ResponseWriter, r *http.Request) {
	idStr := chi.URLParam(r, "id")
	projectID, err := strconv.Atoi(idStr)
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid project ID")
		return
	}

	tasks, err := h.projService.ListTasks(r.Context(), projectID)
	if err != nil {
		response.Error(w, http.StatusInternalServerError, err.Error())
		return
	}
	response.JSON(w, http.StatusOK, tasks, "Tasks retrieved")
}

func (h *ProjectHandler) ListAllTasks(w http.ResponseWriter, r *http.Request) {
	query := r.URL.Query()
	filter := models.TaskFilter{
		Search:   query.Get("search"),
		SortBy:   query.Get("sort_by"),
		SortDir:  query.Get("sort_dir"),
		Page:     1,
		PageSize: 25,
	}

	var err error
	if filter.ProjectID, err = parseOptionalPositiveInt(query.Get("project_id"), "project_id"); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	if filter.EmployeeID, err = parseOptionalPositiveInt(query.Get("employee_id"), "employee_id"); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	if filter.DepartmentID, err = parseOptionalPositiveInt(query.Get("department_id"), "department_id"); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	if teamID, parseErr := parseOptionalPositiveInt64(query.Get("team_id"), "team_id"); parseErr != nil {
		response.Error(w, http.StatusBadRequest, parseErr.Error())
		return
	} else {
		filter.TeamID = teamID
	}

	if status := query.Get("status"); status != "" {
		taskStatus := models.TaskStatus(status)
		filter.Status = &taskStatus
	}
	filter.Priority = query.Get("priority")

	if filter.DueFrom, err = parseOptionalDate(query.Get("due_from"), "due_from"); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	if filter.DueTo, err = parseOptionalDate(query.Get("due_to"), "due_to"); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	if filter.CreatedFrom, err = parseOptionalDate(query.Get("created_from"), "created_from"); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	if filter.CreatedTo, err = parseOptionalDate(query.Get("created_to"), "created_to"); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	if filter.DueFrom != nil && filter.DueTo != nil && filter.DueFrom.After(*filter.DueTo) {
		response.Error(w, http.StatusBadRequest, "due_from must be on or before due_to")
		return
	}
	if filter.CreatedFrom != nil && filter.CreatedTo != nil && filter.CreatedFrom.After(*filter.CreatedTo) {
		response.Error(w, http.StatusBadRequest, "created_from must be on or before created_to")
		return
	}
	if filter.Overdue, err = parseOptionalBool(query.Get("overdue"), "overdue"); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	if filter.Unassigned, err = parseOptionalBool(query.Get("unassigned"), "unassigned"); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	if filter.Page, err = parseOptionalPositiveIntValue(query.Get("page"), "page", 1); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	if filter.PageSize, err = parseOptionalPositiveIntValue(query.Get("page_size"), "page_size", 25); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}

	page, err := h.projService.ListAllTasks(r.Context(), filter)
	if err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	w.Header().Set("Content-Type", "application/json")
	w.WriteHeader(http.StatusOK)
	_ = json.NewEncoder(w).Encode(map[string]interface{}{
		"success": true,
		"data":    page.Items,
		"meta": map[string]int{
			"page":       page.Page,
			"page_size":  page.PageSize,
			"total":      page.Total,
			"total_page": page.TotalPage,
		},
		"message": "Tasks retrieved successfully",
	})
}

func (h *ProjectHandler) CreateTask(w http.ResponseWriter, r *http.Request) {
	var req dto.CreateTaskRequest
	if err := json.NewDecoder(r.Body).Decode(&req); err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid payload")
		return
	}
	task, err := h.projService.CreateTask(r.Context(), req)
	if err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	response.JSON(w, http.StatusCreated, task, "Task created successfully")
}

func parseOptionalPositiveInt(value, name string) (*int, error) {
	if value == "" {
		return nil, nil
	}
	parsed, err := strconv.Atoi(value)
	if err != nil || parsed <= 0 {
		return nil, fmt.Errorf("%s must be a positive integer", name)
	}
	return &parsed, nil
}

func parseOptionalPositiveInt64(value, name string) (*int64, error) {
	if value == "" {
		return nil, nil
	}
	parsed, err := strconv.ParseInt(value, 10, 64)
	if err != nil || parsed <= 0 {
		return nil, fmt.Errorf("%s must be a positive integer", name)
	}
	return &parsed, nil
}

func parseOptionalPositiveIntValue(value, name string, fallback int) (int, error) {
	if value == "" {
		return fallback, nil
	}
	parsed, err := strconv.Atoi(value)
	if err != nil || parsed <= 0 {
		return 0, fmt.Errorf("%s must be a positive integer", name)
	}
	return parsed, nil
}

func parseOptionalDate(value, name string) (*time.Time, error) {
	if value == "" {
		return nil, nil
	}
	parsed, err := time.Parse("2006-01-02", value)
	if err != nil {
		return nil, fmt.Errorf("%s must use YYYY-MM-DD format", name)
	}
	return &parsed, nil
}

func parseOptionalBool(value, name string) (bool, error) {
	if value == "" {
		return false, nil
	}
	parsed, err := strconv.ParseBool(value)
	if err != nil {
		return false, fmt.Errorf("%s must be true or false", name)
	}
	return parsed, nil
}

func (h *ProjectHandler) UpdateTaskStatus(w http.ResponseWriter, r *http.Request) {
	idStr := chi.URLParam(r, "task_id")
	taskID, err := strconv.Atoi(idStr)
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid task ID")
		return
	}

	var body struct {
		Status string `json:"status"`
	}
	if err := json.NewDecoder(r.Body).Decode(&body); err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid payload")
		return
	}

	if err := h.projService.UpdateTaskStatus(r.Context(), taskID, models.TaskStatus(body.Status)); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	response.JSON(w, http.StatusOK, nil, "Task status updated")
}

func (h *ProjectHandler) ListProjectMembers(w http.ResponseWriter, r *http.Request) {
	projectID, err := strconv.Atoi(chi.URLParam(r, "id"))
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid project ID")
		return
	}
	members, err := h.projService.ListProjectMembers(r.Context(), projectID)
	if err != nil {
		response.Error(w, http.StatusInternalServerError, err.Error())
		return
	}
	response.JSON(w, http.StatusOK, members, "Project members retrieved")
}

func (h *ProjectHandler) AddProjectMember(w http.ResponseWriter, r *http.Request) {
	projectID, err := strconv.Atoi(chi.URLParam(r, "id"))
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid project ID")
		return
	}
	var req dto.AddProjectMemberRequest
	if err := json.NewDecoder(r.Body).Decode(&req); err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid payload")
		return
	}
	member, err := h.projService.AddProjectMember(r.Context(), projectID, req)
	if err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	response.JSON(w, http.StatusCreated, member, "Project member added successfully")
}

func (h *ProjectHandler) UpdateProjectMember(w http.ResponseWriter, r *http.Request) {
	projectID, err := strconv.Atoi(chi.URLParam(r, "id"))
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid project ID")
		return
	}
	memberID, err := strconv.Atoi(chi.URLParam(r, "member_id"))
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid member ID")
		return
	}
	var req dto.UpdateProjectMemberRequest
	if err := json.NewDecoder(r.Body).Decode(&req); err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid payload")
		return
	}
	member, err := h.projService.UpdateProjectMember(r.Context(), projectID, memberID, req)
	if err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	response.JSON(w, http.StatusOK, member, "Project member updated successfully")
}

func (h *ProjectHandler) RemoveProjectMember(w http.ResponseWriter, r *http.Request) {
	projectID, err := strconv.Atoi(chi.URLParam(r, "id"))
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid project ID")
		return
	}
	memberID, err := strconv.Atoi(chi.URLParam(r, "member_id"))
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid member ID")
		return
	}
	if err := h.projService.RemoveProjectMember(r.Context(), projectID, memberID); err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	response.JSON(w, http.StatusOK, nil, "Project member removed successfully")
}

func (h *ProjectHandler) ListBudgetAdjustments(w http.ResponseWriter, r *http.Request) {
	projectID, err := strconv.Atoi(chi.URLParam(r, "id"))
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid project ID")
		return
	}
	adjustments, err := h.projService.ListBudgetAdjustments(r.Context(), projectID)
	if err != nil {
		response.Error(w, http.StatusInternalServerError, err.Error())
		return
	}
	response.JSON(w, http.StatusOK, adjustments, "Project budget adjustments retrieved")
}

func (h *ProjectHandler) CreateBudgetAdjustment(w http.ResponseWriter, r *http.Request) {
	projectID, err := strconv.Atoi(chi.URLParam(r, "id"))
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid project ID")
		return
	}
	var req dto.CreateBudgetAdjustmentRequest
	if err := json.NewDecoder(r.Body).Decode(&req); err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid payload")
		return
	}
	adj, err := h.projService.CreateBudgetAdjustment(r.Context(), projectID, req)
	if err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	response.JSON(w, http.StatusCreated, adj, "Project budget adjustment created successfully")
}

func (h *ProjectHandler) GetProjectDashboardSummary(w http.ResponseWriter, r *http.Request) {
	projectID, err := strconv.Atoi(chi.URLParam(r, "id"))
	if err != nil {
		response.Error(w, http.StatusBadRequest, "Invalid project ID")
		return
	}
	summary, err := h.projService.GetProjectDashboardSummary(r.Context(), projectID)
	if err != nil {
		response.Error(w, http.StatusNotFound, err.Error())
		return
	}
	response.JSON(w, http.StatusOK, summary, "Project dashboard summary retrieved")
}
