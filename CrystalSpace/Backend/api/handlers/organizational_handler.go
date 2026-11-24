package handlers

import (
	"encoding/csv"
	"encoding/json"
	"errors"
	"fmt"
	"io"
	"log/slog"
	"net/http"
	"strconv"
	"strings"

	"crystalspace/backend/api/middlewares"
	"crystalspace/backend/core/dto"
	"crystalspace/backend/core/interfaces"
	"crystalspace/backend/core/models"
	"crystalspace/backend/pkg/response"

	"github.com/go-chi/chi/v5"
	"github.com/jackc/pgx/v5/pgconn"
)

type OrganizationalHandler struct {
	repo interfaces.OrganizationalRepository
}

func NewOrganizationalHandler(repo interfaces.OrganizationalRepository) *OrganizationalHandler {
	return &OrganizationalHandler{repo: repo}
}

func (h *OrganizationalHandler) ListUnits(w http.ResponseWriter, r *http.Request) {
	units, err := h.repo.ListUnits(r.Context(), r.URL.Query().Get("unit_type"))
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, units, "Organizational units retrieved")
}

func (h *OrganizationalHandler) GetUnit(w http.ResponseWriter, r *http.Request) {
	id, ok := organizationalID(w, r, "id")
	if !ok {
		return
	}
	unit, err := h.repo.GetUnit(r.Context(), id)
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, unit, "Organizational unit retrieved")
}

func (h *OrganizationalHandler) GetChildren(w http.ResponseWriter, r *http.Request) {
	id, ok := organizationalID(w, r, "id")
	if !ok {
		return
	}
	units, err := h.repo.GetChildren(r.Context(), id)
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, units, "Child organizational units retrieved")
}

func (h *OrganizationalHandler) GetHierarchy(w http.ResponseWriter, r *http.Request) {
	units, err := h.repo.GetHierarchy(r.Context())
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, units, "Organizational hierarchy retrieved")
}

func (h *OrganizationalHandler) SearchUnits(w http.ResponseWriter, r *http.Request) {
	units, err := h.repo.SearchUnits(r.Context(), r.URL.Query().Get("query"))
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, units, "Organizational units searched")
}

func (h *OrganizationalHandler) CreateUnit(w http.ResponseWriter, r *http.Request) {
	var req dto.CreateOrganizationalUnitRequest
	if !decodeOrganizationalRequest(w, r, &req) {
		return
	}
	unit, err := h.repo.CreateUnit(r.Context(), req, organizationalActorID(r))
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusCreated, unit, "Organizational unit created")
}

func (h *OrganizationalHandler) UpdateUnit(w http.ResponseWriter, r *http.Request) {
	id, ok := organizationalID(w, r, "id")
	if !ok {
		return
	}
	var req dto.UpdateOrganizationalUnitRequest
	if !decodeOrganizationalRequest(w, r, &req) {
		return
	}
	unit, err := h.repo.UpdateUnit(r.Context(), id, req, organizationalActorID(r))
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, unit, "Organizational unit updated")
}

func (h *OrganizationalHandler) ArchiveUnit(w http.ResponseWriter, r *http.Request) {
	id, ok := organizationalID(w, r, "id")
	if !ok {
		return
	}
	if err := h.repo.ArchiveUnit(r.Context(), id, organizationalActorID(r)); err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, map[string]int64{"id": id}, "Organizational unit archived")
}

func (h *OrganizationalHandler) ListLeadership(w http.ResponseWriter, r *http.Request) {
	id, ok := organizationalID(w, r, "id")
	if !ok {
		return
	}
	leaders, err := h.repo.ListLeadership(r.Context(), id)
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, leaders, "Organizational leadership retrieved")
}

func (h *OrganizationalHandler) AssignLeadership(w http.ResponseWriter, r *http.Request) {
	id, ok := organizationalID(w, r, "id")
	if !ok {
		return
	}
	var req dto.AssignOrganizationalLeaderRequest
	if !decodeOrganizationalRequest(w, r, &req) {
		return
	}
	switch chi.URLParam(r, "kind") {
	case "head":
		req.LeadershipType = "department_head"
	case "team-lead":
		if req.LeadershipType == "" {
			req.LeadershipType = "team_lead"
		}
	}
	if err := h.repo.AssignLeadership(r.Context(), id, req, organizationalActorID(r)); err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, map[string]bool{"assigned": true}, "Leadership assigned")
}

func (h *OrganizationalHandler) RemoveLeadership(w http.ResponseWriter, r *http.Request) {
	id, ok := organizationalID(w, r, "id")
	if !ok {
		return
	}
	leadershipType := strings.TrimSpace(chi.URLParam(r, "type"))
	if err := h.repo.RemoveLeadership(r.Context(), id, leadershipType, organizationalActorID(r)); err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, map[string]bool{"removed": true}, "Leadership removed")
}

func (h *OrganizationalHandler) ListEmployeeAssignments(w http.ResponseWriter, r *http.Request) {
	employeeID, err := strconv.Atoi(r.URL.Query().Get("employee_id"))
	if err != nil || employeeID <= 0 {
		response.Error(w, http.StatusBadRequest, "employee_id must be a positive integer")
		return
	}
	assignments, err := h.repo.ListEmployeeAssignments(r.Context(), employeeID)
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, assignments, "Employee assignments retrieved")
}

func (h *OrganizationalHandler) ListUnitAssignments(w http.ResponseWriter, r *http.Request) {
	unitID, ok := organizationalID(w, r, "id")
	if !ok {
		return
	}
	assignments, err := h.repo.ListUnitAssignments(r.Context(), unitID)
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, assignments, "Organizational unit assignments retrieved")
}

func (h *OrganizationalHandler) AssignEmployee(w http.ResponseWriter, r *http.Request) {
	var req dto.AssignEmployeeRequest
	if !decodeOrganizationalRequest(w, r, &req) {
		return
	}
	if err := h.repo.AssignEmployee(r.Context(), req, organizationalActorID(r)); err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusCreated, map[string]bool{"assigned": true}, "Employee assigned")
}

func (h *OrganizationalHandler) RemoveEmployeeAssignment(w http.ResponseWriter, r *http.Request) {
	id, ok := organizationalID(w, r, "id")
	if !ok {
		return
	}
	if err := h.repo.RemoveEmployeeAssignment(r.Context(), id, organizationalActorID(r)); err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, map[string]bool{"removed": true}, "Employee assignment removed")
}

func (h *OrganizationalHandler) TransferEmployee(w http.ResponseWriter, r *http.Request) {
	employeeID, ok := organizationalID(w, r, "employeeID")
	if !ok || employeeID > int64(^uint(0)>>1) {
		if ok {
			response.Error(w, http.StatusBadRequest, "employee ID is out of range")
		}
		return
	}
	var req dto.TransferEmployeeRequest
	if !decodeOrganizationalRequest(w, r, &req) {
		return
	}
	req.EmployeeID = int(employeeID)
	if err := h.repo.TransferEmployee(r.Context(), req, organizationalActorID(r)); err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, map[string]bool{"transferred": true}, "Employee transferred")
}

func (h *OrganizationalHandler) ListReporting(w http.ResponseWriter, r *http.Request) {
	employeeID, err := optionalPositiveInt(r, "employee_id")
	if err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	managerID, err := optionalPositiveInt(r, "manager_id")
	if err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	relationships, err := h.repo.ListReporting(r.Context(), employeeID, managerID)
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, relationships, "Reporting relationships retrieved")
}

func (h *OrganizationalHandler) SetReporting(w http.ResponseWriter, r *http.Request) {
	var req dto.SetReportingRelationshipRequest
	if !decodeOrganizationalRequest(w, r, &req) {
		return
	}
	if err := h.repo.SetReporting(r.Context(), req, organizationalActorID(r)); err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusCreated, map[string]bool{"assigned": true}, "Reporting relationship created")
}

func (h *OrganizationalHandler) RemoveReporting(w http.ResponseWriter, r *http.Request) {
	id, ok := organizationalID(w, r, "id")
	if !ok {
		return
	}
	if err := h.repo.RemoveReporting(r.Context(), id, organizationalActorID(r)); err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, map[string]bool{"removed": true}, "Reporting relationship removed")
}

func (h *OrganizationalHandler) ListHistory(w http.ResponseWriter, r *http.Request) {
	entityID, err := optionalPositiveInt64(r, "entity_id")
	if err != nil {
		response.Error(w, http.StatusBadRequest, err.Error())
		return
	}
	limit := 100
	if rawLimit := r.URL.Query().Get("limit"); rawLimit != "" {
		limit, err = strconv.Atoi(rawLimit)
		if err != nil || limit < 1 || limit > 500 {
			response.Error(w, http.StatusBadRequest, "limit must be between 1 and 500")
			return
		}
	}
	entries, err := h.repo.ListHistory(r.Context(), r.URL.Query().Get("entity_type"), entityID, limit)
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	response.JSON(w, http.StatusOK, entries, "Organizational history retrieved")
}

func (h *OrganizationalHandler) ExportHistory(w http.ResponseWriter, r *http.Request) {
	format := strings.ToLower(r.URL.Query().Get("format"))
	if format == "" {
		format = "json"
	}
	if format != "json" && format != "csv" {
		response.Error(w, http.StatusBadRequest, "format must be json or csv")
		return
	}
	entries, err := h.repo.ListHistory(r.Context(), "", 0, 500)
	if err != nil {
		writeOrganizationalError(w, err)
		return
	}
	if format == "json" {
		response.JSON(w, http.StatusOK, entries, "Organizational history exported")
		return
	}

	records := [][]string{{"id", "entity_type", "entity_id", "action", "previous_value", "new_value", "changed_by", "effective_at", "reason"}}
	for _, entry := range entries {
		previous, err := json.Marshal(entry.PreviousValue)
		if err != nil {
			writeOrganizationalError(w, fmt.Errorf("encode history CSV value: %w", err))
			return
		}
		next, err := json.Marshal(entry.NewValue)
		if err != nil {
			writeOrganizationalError(w, fmt.Errorf("encode history CSV value: %w", err))
			return
		}
		changedBy := ""
		if entry.ChangedBy != nil {
			changedBy = *entry.ChangedBy
		}
		records = append(records, []string{
			strconv.FormatInt(entry.ID, 10), entry.EntityType, strconv.FormatInt(entry.EntityID, 10),
			entry.Action, string(previous), string(next), changedBy, entry.EffectiveAt.UTC().Format("2006-01-02T15:04:05Z07:00"), entry.Reason,
		})
	}
	w.Header().Set("Content-Type", "text/csv; charset=utf-8")
	w.Header().Set("Content-Disposition", `attachment; filename="organizational-history.csv"`)
	writer := csv.NewWriter(w)
	writer.WriteAll(records)
	if err := writer.Error(); err != nil {
		slog.Error("write organizational history CSV", "error", err)
	}
}

func decodeOrganizationalRequest(w http.ResponseWriter, r *http.Request, target any) bool {
	r.Body = http.MaxBytesReader(w, r.Body, 1<<20)
	decoder := json.NewDecoder(r.Body)
	decoder.DisallowUnknownFields()
	if err := decoder.Decode(target); err != nil {
		response.Error(w, http.StatusBadRequest, "invalid request body: "+err.Error())
		return false
	}
	if err := decoder.Decode(&struct{}{}); err != io.EOF {
		response.Error(w, http.StatusBadRequest, "request body must contain a single JSON value")
		return false
	}
	return true
}

func organizationalID(w http.ResponseWriter, r *http.Request, key string) (int64, bool) {
	id, err := strconv.ParseInt(chi.URLParam(r, key), 10, 64)
	if err != nil || id <= 0 {
		response.Error(w, http.StatusBadRequest, key+" must be a positive integer")
		return 0, false
	}
	return id, true
}

func optionalPositiveInt(r *http.Request, key string) (int, error) {
	value := r.URL.Query().Get(key)
	if value == "" {
		return 0, nil
	}
	id, err := strconv.Atoi(value)
	if err != nil || id <= 0 {
		return 0, fmt.Errorf("%s must be a positive integer", key)
	}
	return id, nil
}

func optionalPositiveInt64(r *http.Request, key string) (int64, error) {
	value := r.URL.Query().Get(key)
	if value == "" {
		return 0, nil
	}
	id, err := strconv.ParseInt(value, 10, 64)
	if err != nil || id <= 0 {
		return 0, fmt.Errorf("%s must be a positive integer", key)
	}
	return id, nil
}

func organizationalActorID(r *http.Request) string {
	claims, _ := r.Context().Value(middlewares.UserContextKey).(*models.UserClaims)
	if claims == nil {
		return ""
	}
	return claims.UserID
}

func writeOrganizationalError(w http.ResponseWriter, err error) {
	var databaseError *pgconn.PgError
	switch {
	case strings.Contains(strings.ToLower(err.Error()), "not found"):
		response.Error(w, http.StatusNotFound, err.Error())
	case errors.As(err, &databaseError):
		switch databaseError.Code {
		case "23505", "23503", "23514":
			response.Error(w, http.StatusConflict, "organizational change conflicts with existing data")
		default:
			slog.Error("organizational database operation failed", "error", err)
			response.Error(w, http.StatusInternalServerError, "organizational operation failed")
		}
	case strings.Contains(err.Error(), ": "):
		slog.Error("organizational operation failed", "error", err)
		response.Error(w, http.StatusInternalServerError, "organizational operation failed")
	default:
		response.Error(w, http.StatusBadRequest, err.Error())
	}
}
