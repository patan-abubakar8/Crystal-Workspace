package data

import (
	"context"
	"encoding/json"
	"errors"
	"fmt"
	"strings"
	"time"

	"crystalspace/backend/core/dto"
	"crystalspace/backend/core/interfaces"
	"crystalspace/backend/core/models"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

type organizationalRepository struct {
	pool *pgxpool.Pool
}

func NewOrganizationalRepository(pool *pgxpool.Pool) interfaces.OrganizationalRepository {
	return &organizationalRepository{pool: pool}
}

const unitSelect = `
	SELECT u.id, u.department_id, u.parent_id,
	       CASE WHEN u.unit_type = 'department' THEN NULL ELSE department_unit.id END,
	       COALESCE(p.name, ''), u.unit_type,
	       u.name, u.code, u.description, u.status, u.created_at, u.updated_at,
	       (SELECT count(*) FROM employee_organizational_assignments a
	        WHERE a.organizational_unit_id = u.id AND a.effective_to IS NULL),
	       (SELECT count(*) FROM organizational_units child
	        WHERE child.parent_id = u.id AND child.unit_type = 'team' AND child.status = 'active')
	FROM organizational_units u
	LEFT JOIN organizational_units p ON p.id = u.parent_id
	LEFT JOIN organizational_units department_unit
	       ON department_unit.department_id = u.department_id
	      AND department_unit.unit_type = 'department'
`

func scanUnit(row pgx.Row) (*models.OrganizationalUnit, error) {
	var unit models.OrganizationalUnit
	err := row.Scan(
		&unit.ID, &unit.DepartmentID, &unit.ParentID, &unit.ParentDepartmentID,
		&unit.ParentName, &unit.UnitType, &unit.Name, &unit.Code, &unit.Description,
		&unit.Status, &unit.CreatedAt, &unit.UpdatedAt, &unit.EmployeeCount, &unit.TeamCount,
	)
	if err != nil {
		return nil, err
	}
	if unit.ParentID != nil && unit.ParentDepartmentID == nil {
		// Keep the legacy parent_department_id alias useful for existing clients.
		unit.ParentDepartmentID = unit.ParentID
	}
	return &unit, nil
}

func (r *organizationalRepository) listUnits(ctx context.Context, where string, args ...any) ([]*models.OrganizationalUnit, error) {
	query := unitSelect + ` WHERE u.status = 'active' ` + where + ` ORDER BY u.unit_type, u.name`
	rows, err := r.pool.Query(ctx, query, args...)
	if err != nil {
		return nil, fmt.Errorf("list organizational units: %w", err)
	}
	defer rows.Close()

	units := make([]*models.OrganizationalUnit, 0)
	unitByID := make(map[int64]*models.OrganizationalUnit)
	for rows.Next() {
		unit, scanErr := scanUnit(rows)
		if scanErr != nil {
			return nil, fmt.Errorf("scan organizational unit: %w", scanErr)
		}
		units = append(units, unit)
		unitByID[unit.ID] = unit
	}
	if err := rows.Err(); err != nil {
		return nil, fmt.Errorf("iterate organizational units: %w", err)
	}

	if err := r.loadLeaders(ctx, unitByID, false); err != nil {
		return nil, err
	}
	return units, nil
}

func (r *organizationalRepository) ListUnits(ctx context.Context, unitType string) ([]*models.OrganizationalUnit, error) {
	if unitType != "" && unitType != "department" && unitType != "team" && unitType != "sub-team" {
		return nil, errors.New("unit_type must be department, team, or sub-team")
	}
	if unitType == "" {
		return r.listUnits(ctx, ``)
	}
	return r.listUnits(ctx, `AND u.unit_type = $1`, unitType)
}

func (r *organizationalRepository) GetUnit(ctx context.Context, id int64) (*models.OrganizationalUnit, error) {
	unit, err := scanUnit(r.pool.QueryRow(ctx, unitSelect+` WHERE u.id = $1`, id))
	if err != nil {
		if errors.Is(err, pgx.ErrNoRows) {
			return nil, errors.New("organizational unit not found")
		}
		return nil, fmt.Errorf("get organizational unit: %w", err)
	}
	units := map[int64]*models.OrganizationalUnit{unit.ID: unit}
	if err := r.loadLeaders(ctx, units, false); err != nil {
		return nil, err
	}
	return unit, nil
}

func (r *organizationalRepository) GetChildren(ctx context.Context, parentID int64) ([]*models.OrganizationalUnit, error) {
	return r.listUnits(ctx, `AND u.parent_id = $1`, parentID)
}

func (r *organizationalRepository) SearchUnits(ctx context.Context, query string) ([]*models.OrganizationalUnit, error) {
	q := strings.TrimSpace(query)
	if q == "" {
		return []*models.OrganizationalUnit{}, nil
	}
	return r.listUnits(ctx, `AND (u.name ILIKE '%' || $1 || '%' OR u.code ILIKE '%' || $1 || '%' OR COALESCE(u.description, '') ILIKE '%' || $1 || '%')`, q)
}

func (r *organizationalRepository) GetHierarchy(ctx context.Context) ([]*models.OrganizationalUnit, error) {
	units, err := r.listUnits(ctx, ``)
	if err != nil {
		return nil, err
	}
	byID := make(map[int64]*models.OrganizationalUnit, len(units))
	for _, unit := range units {
		unit.Children = make([]*models.OrganizationalUnit, 0)
		byID[unit.ID] = unit
	}
	roots := make([]*models.OrganizationalUnit, 0)
	for _, unit := range units {
		if unit.ParentID == nil {
			roots = append(roots, unit)
		} else if parent := byID[*unit.ParentID]; parent != nil {
			parent.Children = append(parent.Children, unit)
		}
	}
	return roots, nil
}

func (r *organizationalRepository) loadLeaders(ctx context.Context, units map[int64]*models.OrganizationalUnit, includeHistory bool) error {
	if len(units) == 0 {
		return nil
	}
	ids := make([]int64, 0, len(units))
	for id := range units {
		ids = append(ids, id)
	}
	query := `
		SELECT l.id, l.organizational_unit_id, l.employee_id, l.leadership_type,
		       l.is_primary, l.effective_from, l.effective_to, l.notes,
		       e.first_name || ' ' || e.last_name, e.email
		FROM organizational_leadership_assignments l
		JOIN employees e ON e.id = l.employee_id
		WHERE l.organizational_unit_id = ANY($1)
		  AND ($2 OR l.effective_to IS NULL)
		ORDER BY l.is_primary DESC, l.leadership_type, l.effective_from DESC
	`
	rows, err := r.pool.Query(ctx, query, ids, includeHistory)
	if err != nil {
		return fmt.Errorf("load organizational leadership: %w", err)
	}
	defer rows.Close()
	for rows.Next() {
		var leader models.OrganizationalLeader
		var unitID int64
		if err := rows.Scan(
			&leader.ID, &unitID, &leader.EmployeeID, &leader.LeadershipType, &leader.IsPrimary,
			&leader.EffectiveFrom, &leader.EffectiveTo, &leader.Notes,
			&leader.EmployeeName, &leader.EmployeeEmail,
		); err != nil {
			return fmt.Errorf("scan organizational leadership: %w", err)
		}
		unit := units[unitID]
		unit.Leadership = append(unit.Leadership, leader)
		if leader.LeadershipType == "department_head" && leader.EffectiveTo == nil {
			unit.DepartmentHead = &models.DepartmentHead{
				EmployeeID: leader.EmployeeID,
				Name:       leader.EmployeeName,
				Email:      leader.EmployeeEmail,
			}
		}
	}
	if err := rows.Err(); err != nil {
		return fmt.Errorf("iterate organizational leadership: %w", err)
	}
	return nil
}

func (r *organizationalRepository) CreateUnit(ctx context.Context, req dto.CreateOrganizationalUnitRequest, actorID string) (*models.OrganizationalUnit, error) {
	req.Name = strings.TrimSpace(req.Name)
	req.Code = strings.ToUpper(strings.TrimSpace(req.Code))
	req.Description = strings.TrimSpace(req.Description)
	if req.Name == "" || req.Code == "" {
		return nil, errors.New("organizational unit name and code are required")
	}
	if len(req.Code) > 30 {
		return nil, errors.New("organizational unit code cannot exceed 30 characters")
	}
	if req.UnitType != "department" && req.UnitType != "team" && req.UnitType != "sub-team" {
		return nil, errors.New("unit_type must be department, team, or sub-team")
	}

	tx, err := r.pool.Begin(ctx)
	if err != nil {
		return nil, fmt.Errorf("begin create organizational unit: %w", err)
	}
	defer tx.Rollback(ctx)
	if _, err := tx.Exec(ctx, `LOCK TABLE organizational_units IN SHARE ROW EXCLUSIVE MODE`); err != nil {
		return nil, fmt.Errorf("lock organizational hierarchy: %w", err)
	}

	var departmentID *int
	if req.UnitType == "department" {
		if req.ParentID != nil {
			return nil, errors.New("departments must be top-level organizational units")
		}
	} else {
		if req.ParentID == nil {
			return nil, errors.New("team and sub-team units require a parent")
		}
		var parentType string
		var parentDepartmentID *int
		err := tx.QueryRow(ctx, `SELECT unit_type, department_id FROM organizational_units WHERE id=$1 AND status='active' FOR UPDATE`, *req.ParentID).
			Scan(&parentType, &parentDepartmentID)
		if errors.Is(err, pgx.ErrNoRows) {
			return nil, errors.New("active parent organizational unit not found")
		}
		if err != nil {
			return nil, fmt.Errorf("validate parent organizational unit: %w", err)
		}
		switch req.UnitType {
		case "team":
			if parentType != "department" {
				return nil, errors.New("a team must be directly under a department")
			}
		case "sub-team":
			if parentType != "team" && parentType != "sub-team" {
				return nil, errors.New("a sub-team must be under a team or another sub-team")
			}
		}
		departmentID = parentDepartmentID
	}

	actor := nullableUUID(actorID)
	var legacyDepartmentID *int
	if req.UnitType == "department" {
		var id int
		err = tx.QueryRow(ctx, `
			INSERT INTO departments (name, description, code)
			VALUES ($1, $2, $3) RETURNING id
		`, req.Name, req.Description, req.Code).Scan(&id)
		if err != nil {
			return nil, fmt.Errorf("create department record: %w", err)
		}
		legacyDepartmentID = &id
	}

	var id int64
	if legacyDepartmentID != nil {
		err = tx.QueryRow(ctx, `SELECT id FROM organizational_units WHERE department_id=$1`, *legacyDepartmentID).Scan(&id)
	} else {
		err = tx.QueryRow(ctx, `
			INSERT INTO organizational_units (
				department_id, parent_id, unit_type, name, code, description, created_by, updated_by
			) VALUES ($1, $2, $3, $4, $5, $6, $7, $7)
			RETURNING id
		`, departmentID, req.ParentID, req.UnitType, req.Name, req.Code, req.Description, actor).Scan(&id)
	}
	if err != nil {
		return nil, fmt.Errorf("create organizational unit: %w", err)
	}
	if legacyDepartmentID != nil {
		if _, err := tx.Exec(ctx, `
			UPDATE organizational_units SET created_by=$1, updated_by=$1 WHERE id=$2
		`, actor, id); err != nil {
			return nil, fmt.Errorf("set organizational unit creator: %w", err)
		}
	}
	if err := writeOrganizationalHistory(ctx, tx, "organizational_unit", id, "created", nil, map[string]any{
		"name": req.Name, "code": req.Code, "unit_type": req.UnitType, "parent_id": req.ParentID,
	}, actor, ""); err != nil {
		return nil, err
	}
	if err := tx.Commit(ctx); err != nil {
		return nil, fmt.Errorf("commit organizational unit: %w", err)
	}
	return r.GetUnit(ctx, id)
}

func (r *organizationalRepository) UpdateUnit(ctx context.Context, id int64, req dto.UpdateOrganizationalUnitRequest, actorID string) (*models.OrganizationalUnit, error) {
	tx, err := r.pool.Begin(ctx)
	if err != nil {
		return nil, fmt.Errorf("begin update organizational unit: %w", err)
	}
	defer tx.Rollback(ctx)
	if _, err := tx.Exec(ctx, `LOCK TABLE organizational_units IN SHARE ROW EXCLUSIVE MODE`); err != nil {
		return nil, fmt.Errorf("lock organizational hierarchy: %w", err)
	}

	var old models.OrganizationalUnit
	err = tx.QueryRow(ctx, `
		SELECT id, department_id, parent_id, unit_type, name, code, description, status
		FROM organizational_units WHERE id=$1 FOR UPDATE
	`, id).Scan(&old.ID, &old.DepartmentID, &old.ParentID, &old.UnitType, &old.Name, &old.Code, &old.Description, &old.Status)
	if errors.Is(err, pgx.ErrNoRows) {
		return nil, errors.New("organizational unit not found")
	}
	if err != nil {
		return nil, fmt.Errorf("load organizational unit: %w", err)
	}
	if req.Status != nil && *req.Status != "active" {
		return nil, errors.New("use the archive endpoint to archive an organizational unit")
	}

	next := old
	if req.Name != nil {
		next.Name = strings.TrimSpace(*req.Name)
	}
	if req.Code != nil {
		next.Code = strings.ToUpper(strings.TrimSpace(*req.Code))
	}
	if req.Description != nil {
		next.Description = strings.TrimSpace(*req.Description)
	}
	if next.Name == "" || next.Code == "" {
		return nil, errors.New("organizational unit name and code are required")
	}
	if len(next.Code) > 30 {
		return nil, errors.New("organizational unit code cannot exceed 30 characters")
	}
	if req.ParentID != nil {
		if old.UnitType == "department" {
			return nil, errors.New("departments must remain top-level organizational units")
		}
		if *req.ParentID == id {
			return nil, errors.New("an organizational unit cannot be its own parent")
		}
		if err := validateUnitParent(ctx, tx, id, old.UnitType, *req.ParentID); err != nil {
			return nil, err
		}
		next.ParentID = req.ParentID
	}

	actor := nullableUUID(actorID)
	if _, err := tx.Exec(ctx, `
		UPDATE organizational_units
		SET name=$1, code=$2, description=$3, parent_id=$4, updated_by=$5, updated_at=CURRENT_TIMESTAMP
		WHERE id=$6
	`, next.Name, next.Code, next.Description, next.ParentID, actor, id); err != nil {
		return nil, fmt.Errorf("update organizational unit: %w", err)
	}
	if old.DepartmentID != nil {
		if _, err := tx.Exec(ctx, `
			UPDATE departments SET name=$1, code=$2, description=$3, updated_at=CURRENT_TIMESTAMP WHERE id=$4
		`, next.Name, next.Code, next.Description, *old.DepartmentID); err != nil {
			return nil, fmt.Errorf("update department compatibility record: %w", err)
		}
	}
	if err := writeOrganizationalHistory(ctx, tx, "organizational_unit", id, "updated", old, next, actor, ""); err != nil {
		return nil, err
	}
	if err := tx.Commit(ctx); err != nil {
		return nil, fmt.Errorf("commit organizational unit update: %w", err)
	}
	return r.GetUnit(ctx, id)
}

func validateUnitParent(ctx context.Context, tx pgx.Tx, unitID int64, unitType string, parentID int64) error {
	var parentType string
	var parentDepartmentID *int
	err := tx.QueryRow(ctx, `SELECT unit_type, department_id FROM organizational_units WHERE id=$1 AND status='active' FOR UPDATE`, parentID).
		Scan(&parentType, &parentDepartmentID)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("active parent organizational unit not found")
	}
	if err != nil {
		return fmt.Errorf("validate parent unit: %w", err)
	}
	if unitType == "team" && parentType != "department" {
		return errors.New("a team must be directly under a department")
	}
	if unitType == "sub-team" && parentType != "team" && parentType != "sub-team" {
		return errors.New("a sub-team must be under a team or another sub-team")
	}
	if unitType == "sub-team" {
		var cycle bool
		err := tx.QueryRow(ctx, `
			WITH RECURSIVE descendants(id) AS (
				SELECT id FROM organizational_units WHERE parent_id=$1
				UNION ALL
				SELECT child.id FROM organizational_units child JOIN descendants d ON child.parent_id=d.id
			)
			SELECT EXISTS (SELECT 1 FROM descendants WHERE id=$2)
		`, unitID, parentID).Scan(&cycle)
		if err != nil {
			return fmt.Errorf("check organizational hierarchy cycle: %w", err)
		}
		if cycle {
			return errors.New("moving this unit would create a hierarchy cycle")
		}
	}
	var childDepartmentID *int
	if err := tx.QueryRow(ctx, `SELECT department_id FROM organizational_units WHERE id=$1`, unitID).Scan(&childDepartmentID); err != nil {
		return fmt.Errorf("load unit department: %w", err)
	}
	if childDepartmentID == nil || parentDepartmentID == nil || *childDepartmentID != *parentDepartmentID {
		return errors.New("units cannot be moved between departments while retaining their assignments")
	}
	return nil
}

func (r *organizationalRepository) ArchiveUnit(ctx context.Context, id int64, actorID string) error {
	tx, err := r.pool.Begin(ctx)
	if err != nil {
		return fmt.Errorf("begin archive organizational unit: %w", err)
	}
	defer tx.Rollback(ctx)
	if _, err := tx.Exec(ctx, `LOCK TABLE organizational_units IN SHARE ROW EXCLUSIVE MODE`); err != nil {
		return fmt.Errorf("lock organizational hierarchy: %w", err)
	}
	var old models.OrganizationalUnit
	err = tx.QueryRow(ctx, `
		SELECT id, department_id, parent_id, unit_type, name, code, description, status
		FROM organizational_units WHERE id=$1 FOR UPDATE
	`, id).Scan(&old.ID, &old.DepartmentID, &old.ParentID, &old.UnitType, &old.Name, &old.Code, &old.Description, &old.Status)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("organizational unit not found")
	}
	if err != nil {
		return fmt.Errorf("load organizational unit: %w", err)
	}
	if old.Status == "archived" {
		return errors.New("organizational unit is already archived")
	}
	var dependencies int
	var employeeDepartmentID any
	if old.UnitType == "department" {
		employeeDepartmentID = old.DepartmentID
	}
	err = tx.QueryRow(ctx, `
		SELECT
			(SELECT count(*) FROM organizational_units WHERE parent_id=$1 AND status='active') +
			(SELECT count(*) FROM employee_organizational_assignments WHERE organizational_unit_id=$1 AND effective_to IS NULL) +
			(SELECT count(*) FROM employees WHERE department_id=$2)
	`, id, employeeDepartmentID).Scan(&dependencies)
	if err != nil {
		return fmt.Errorf("check organizational unit dependencies: %w", err)
	}
	if dependencies > 0 {
		return fmt.Errorf("cannot archive unit with %d active child or employee dependencies; reassign them first", dependencies)
	}

	actor := nullableUUID(actorID)
	if _, err := tx.Exec(ctx, `UPDATE organizational_units SET status='archived', updated_by=$1, updated_at=CURRENT_TIMESTAMP WHERE id=$2`, actor, id); err != nil {
		return fmt.Errorf("archive organizational unit: %w", err)
	}
	if _, err := tx.Exec(ctx, `
		UPDATE organizational_leadership_assignments
		SET effective_to=GREATEST(CURRENT_TIMESTAMP, effective_from + INTERVAL '1 microsecond')
		WHERE organizational_unit_id=$1 AND effective_to IS NULL
	`, id); err != nil {
		return fmt.Errorf("end unit leadership: %w", err)
	}
	if err := writeOrganizationalHistory(ctx, tx, "organizational_unit", id, "archived", old, map[string]any{"status": "archived"}, actor, ""); err != nil {
		return err
	}
	if err := tx.Commit(ctx); err != nil {
		return fmt.Errorf("commit archive organizational unit: %w", err)
	}
	return nil
}

func (r *organizationalRepository) AssignLeadership(ctx context.Context, unitID int64, req dto.AssignOrganizationalLeaderRequest, actorID string) error {
	if req.EmployeeID <= 0 {
		return errors.New("employee_id must be a positive integer")
	}
	req.LeadershipType = strings.TrimSpace(req.LeadershipType)
	if req.LeadershipType == "" {
		req.LeadershipType = "team_lead"
	}
	effectiveFrom, err := parseEffectiveDate(req.EffectiveFrom)
	if err != nil {
		return err
	}
	tx, err := r.pool.Begin(ctx)
	if err != nil {
		return fmt.Errorf("begin leadership assignment: %w", err)
	}
	defer tx.Rollback(ctx)
	var unitType string
	var departmentID *int
	err = tx.QueryRow(ctx, `SELECT unit_type, department_id FROM organizational_units WHERE id=$1 AND status='active' FOR UPDATE`, unitID).
		Scan(&unitType, &departmentID)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("active organizational unit not found")
	}
	if err != nil {
		return fmt.Errorf("load leadership unit: %w", err)
	}
	if !leadershipAllowed(unitType, req.LeadershipType) {
		return fmt.Errorf("%s is not a valid leadership responsibility for a %s", req.LeadershipType, unitType)
	}
	var employeeStatus string
	var employeeDepartmentID *int
	err = tx.QueryRow(ctx, `SELECT status, department_id FROM employees WHERE id=$1 FOR UPDATE`, req.EmployeeID).
		Scan(&employeeStatus, &employeeDepartmentID)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("employee not found")
	}
	if err != nil {
		return fmt.Errorf("load leadership employee: %w", err)
	}
	if employeeStatus != "Active" {
		return errors.New("only active employees may be assigned organizational leadership")
	}
	if departmentID != nil && (employeeDepartmentID == nil || *employeeDepartmentID != *departmentID) {
		return errors.New("leadership employee must belong to the same department")
	}

	actor := nullableUUID(actorID)
	var previous map[string]any
	var previousStartsAt *time.Time
	err = tx.QueryRow(ctx, `
		SELECT jsonb_build_object('employee_id', employee_id, 'leadership_type', leadership_type),
		       effective_from
		FROM organizational_leadership_assignments
		WHERE organizational_unit_id=$1 AND leadership_type=$2 AND is_primary AND effective_to IS NULL
		FOR UPDATE
	`, unitID, req.LeadershipType).Scan(&previous, &previousStartsAt)
	if err != nil && !errors.Is(err, pgx.ErrNoRows) {
		return fmt.Errorf("load previous leadership assignment: %w", err)
	}
	if previousStartsAt != nil && !effectiveFrom.After(*previousStartsAt) {
		return errors.New("new leadership effective date must follow the current assignment start")
	}
	if _, err := tx.Exec(ctx, `
		UPDATE organizational_leadership_assignments SET effective_to=$1
		WHERE organizational_unit_id=$2 AND leadership_type=$3 AND is_primary AND effective_to IS NULL
	`, effectiveFrom, unitID, req.LeadershipType); err != nil {
		return fmt.Errorf("end previous leadership assignment: %w", err)
	}
	if _, err := tx.Exec(ctx, `
		INSERT INTO organizational_leadership_assignments
			(organizational_unit_id, employee_id, leadership_type, is_primary, effective_from, assigned_by, notes)
		VALUES ($1, $2, $3, TRUE, $4, $5, $6)
	`, unitID, req.EmployeeID, req.LeadershipType, effectiveFrom, actor, strings.TrimSpace(req.Notes)); err != nil {
		return fmt.Errorf("assign organizational leader: %w", err)
	}
	if req.LeadershipType == "department_head" && departmentID != nil {
		if _, err := tx.Exec(ctx, `UPDATE departments SET manager_id=$1, updated_at=CURRENT_TIMESTAMP WHERE id=$2`, req.EmployeeID, *departmentID); err != nil {
			return fmt.Errorf("update legacy department head: %w", err)
		}
	}
	if err := writeOrganizationalHistory(ctx, tx, "organizational_unit", unitID, "leadership_assigned", previous,
		map[string]any{"employee_id": req.EmployeeID, "leadership_type": req.LeadershipType}, actor, req.Notes); err != nil {
		return err
	}
	if err := tx.Commit(ctx); err != nil {
		return fmt.Errorf("commit leadership assignment: %w", err)
	}
	return nil
}

func leadershipAllowed(unitType, leadershipType string) bool {
	switch leadershipType {
	case "department_head":
		return unitType == "department"
	case "team_lead":
		return unitType == "team" || unitType == "sub-team"
	case "project_manager":
		return unitType == "team"
	case "functional_lead":
		return unitType == "sub-team"
	default:
		return false
	}
}

func (r *organizationalRepository) ListLeadership(ctx context.Context, unitID int64) ([]models.OrganizationalLeader, error) {
	rows, err := r.pool.Query(ctx, `
		SELECT l.id, l.employee_id, e.first_name || ' ' || e.last_name, e.email,
		       l.leadership_type, l.is_primary, l.effective_from, l.effective_to, l.notes
		FROM organizational_leadership_assignments l
		JOIN employees e ON e.id=l.employee_id
		WHERE l.organizational_unit_id=$1
		ORDER BY l.effective_from DESC, l.id DESC
	`, unitID)
	if err != nil {
		return nil, fmt.Errorf("list leadership history: %w", err)
	}
	defer rows.Close()
	result := make([]models.OrganizationalLeader, 0)
	for rows.Next() {
		var leader models.OrganizationalLeader
		if err := rows.Scan(&leader.ID, &leader.EmployeeID, &leader.EmployeeName, &leader.EmployeeEmail,
			&leader.LeadershipType, &leader.IsPrimary, &leader.EffectiveFrom, &leader.EffectiveTo, &leader.Notes); err != nil {
			return nil, fmt.Errorf("scan leadership history: %w", err)
		}
		result = append(result, leader)
	}
	return result, rows.Err()
}

func (r *organizationalRepository) RemoveLeadership(ctx context.Context, unitID int64, leadershipType, actorID string) error {
	tx, err := r.pool.Begin(ctx)
	if err != nil {
		return fmt.Errorf("begin remove leadership: %w", err)
	}
	defer tx.Rollback(ctx)
	var previous map[string]any
	err = tx.QueryRow(ctx, `
		SELECT jsonb_build_object('employee_id', employee_id, 'leadership_type', leadership_type)
		FROM organizational_leadership_assignments
		WHERE organizational_unit_id=$1 AND leadership_type=$2 AND is_primary AND effective_to IS NULL FOR UPDATE
	`, unitID, leadershipType).Scan(&previous)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("active leadership assignment not found")
	}
	if err != nil {
		return fmt.Errorf("load leadership assignment: %w", err)
	}
	if _, err := tx.Exec(ctx, `
		UPDATE organizational_leadership_assignments
		SET effective_to=GREATEST(CURRENT_TIMESTAMP, effective_from + INTERVAL '1 microsecond')
		WHERE organizational_unit_id=$1 AND leadership_type=$2 AND is_primary AND effective_to IS NULL
	`, unitID, leadershipType); err != nil {
		return fmt.Errorf("end leadership assignment: %w", err)
	}
	var departmentID *int
	if leadershipType == "department_head" {
		if err := tx.QueryRow(ctx, `SELECT department_id FROM organizational_units WHERE id=$1`, unitID).Scan(&departmentID); err != nil {
			return fmt.Errorf("load department for removed leader: %w", err)
		}
		if departmentID != nil {
			if _, err := tx.Exec(ctx, `UPDATE departments SET manager_id=NULL, updated_at=CURRENT_TIMESTAMP WHERE id=$1`, *departmentID); err != nil {
				return fmt.Errorf("clear legacy department head: %w", err)
			}
		}
	}
	if err := writeOrganizationalHistory(ctx, tx, "organizational_unit", unitID, "leadership_removed", previous, nil, nullableUUID(actorID), ""); err != nil {
		return err
	}
	return tx.Commit(ctx)
}

func (r *organizationalRepository) AssignEmployee(ctx context.Context, req dto.AssignEmployeeRequest, actorID string) error {
	if req.EmployeeID <= 0 {
		return errors.New("employee_id must be a positive integer")
	}
	if req.AssignmentType != "primary" && req.AssignmentType != "secondary" {
		return errors.New("assignment_type must be primary or secondary")
	}
	return r.assignEmployee(ctx, req, actorID)
}

func (r *organizationalRepository) assignEmployee(ctx context.Context, req dto.AssignEmployeeRequest, actorID string) error {
	tx, err := r.pool.Begin(ctx)
	if err != nil {
		return fmt.Errorf("begin employee assignment: %w", err)
	}
	defer tx.Rollback(ctx)
	var unitType string
	var departmentID *int
	err = tx.QueryRow(ctx, `SELECT unit_type, department_id FROM organizational_units WHERE id=$1 AND status='active' FOR UPDATE`, req.OrganizationalUnitID).
		Scan(&unitType, &departmentID)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("active organizational unit not found")
	}
	if err != nil {
		return fmt.Errorf("load assignment unit: %w", err)
	}
	if req.AssignmentType == "secondary" && unitType == "department" {
		return errors.New("secondary assignments are only supported for teams and sub-teams")
	}
	var employeeStatus string
	var employeeDepartmentID *int
	err = tx.QueryRow(ctx, `SELECT status, department_id FROM employees WHERE id=$1 FOR UPDATE`, req.EmployeeID).
		Scan(&employeeStatus, &employeeDepartmentID)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("employee not found")
	}
	if err != nil {
		return fmt.Errorf("load employee assignment target: %w", err)
	}
	if employeeStatus != "Active" {
		return errors.New("only active employees may receive organizational assignments")
	}
	if departmentID != nil && (employeeDepartmentID == nil || *employeeDepartmentID != *departmentID) {
		return errors.New("employee and organizational unit must belong to the same department")
	}
	if unitType != "department" && employeeDepartmentID == nil {
		return errors.New("employee must have a primary department before team assignment")
	}

	effectiveFrom := req.EffectiveFrom
	if effectiveFrom.IsZero() {
		effectiveFrom = time.Now().UTC()
	}
	actor := nullableUUID(actorID)
	var previous map[string]any
	if req.AssignmentType == "primary" {
		err = tx.QueryRow(ctx, `
			SELECT jsonb_build_object('organizational_unit_id', organizational_unit_id, 'unit_type', unit_type)
			FROM employee_organizational_assignments
			WHERE employee_id=$1 AND unit_type=$2 AND assignment_type='primary' AND effective_to IS NULL
			FOR UPDATE
		`, req.EmployeeID, unitType).Scan(&previous)
		if err != nil && !errors.Is(err, pgx.ErrNoRows) {
			return fmt.Errorf("load current primary assignment: %w", err)
		}
		var startsAt time.Time
		err = tx.QueryRow(ctx, `
			SELECT effective_from FROM employee_organizational_assignments
			WHERE employee_id=$1 AND unit_type=$2 AND assignment_type='primary' AND effective_to IS NULL
		`, req.EmployeeID, unitType).Scan(&startsAt)
		if err == nil && !effectiveFrom.After(startsAt) {
			return errors.New("new assignment effective date must be after the current assignment start")
		}
		if err != nil && !errors.Is(err, pgx.ErrNoRows) {
			return fmt.Errorf("validate primary assignment date: %w", err)
		}
		if unitType == "department" && previous != nil {
			var activeTeamCount int
			if err := tx.QueryRow(ctx, `
				SELECT count(*) FROM employee_organizational_assignments a
				JOIN organizational_units u ON u.id=a.organizational_unit_id
				WHERE a.employee_id=$1 AND a.unit_type IN ('team','sub-team') AND a.effective_to IS NULL
				  AND u.department_id IS DISTINCT FROM $2
			`, req.EmployeeID, departmentID).Scan(&activeTeamCount); err != nil {
				return fmt.Errorf("check employee team assignments before transfer: %w", err)
			}
			if activeTeamCount > 0 {
				return errors.New("transfer or remove the employee's team assignments before changing department")
			}
		}
		if _, err := tx.Exec(ctx, `
			UPDATE employee_organizational_assignments SET effective_to=$1
			WHERE employee_id=$2 AND unit_type=$3 AND assignment_type='primary' AND effective_to IS NULL
		`, effectiveFrom, req.EmployeeID, unitType); err != nil {
			return fmt.Errorf("end previous primary assignment: %w", err)
		}
	}
	if _, err := tx.Exec(ctx, `
		INSERT INTO employee_organizational_assignments
			(employee_id, organizational_unit_id, unit_type, assignment_type, effective_from, assigned_by, notes)
		VALUES ($1,$2,$3,$4,$5,$6,$7)
	`, req.EmployeeID, req.OrganizationalUnitID, unitType, req.AssignmentType, effectiveFrom, actor, strings.TrimSpace(req.Notes)); err != nil {
		return fmt.Errorf("create employee organizational assignment: %w", err)
	}
	if unitType == "department" && req.AssignmentType == "primary" {
		if _, err := tx.Exec(ctx, `UPDATE employees SET department_id=$1, updated_at=CURRENT_TIMESTAMP WHERE id=$2`, departmentID, req.EmployeeID); err != nil {
			return fmt.Errorf("update legacy employee department: %w", err)
		}
	}
	if err := writeOrganizationalHistory(ctx, tx, "employee", int64(req.EmployeeID), "assignment_created", previous,
		map[string]any{"organizational_unit_id": req.OrganizationalUnitID, "unit_type": unitType, "assignment_type": req.AssignmentType},
		actor, req.Notes); err != nil {
		return err
	}
	return tx.Commit(ctx)
}

func (r *organizationalRepository) ListEmployeeAssignments(ctx context.Context, employeeID int) ([]models.EmployeeOrganizationalAssignment, error) {
	rows, err := r.pool.Query(ctx, `
		SELECT a.id, a.employee_id, e.first_name || ' ' || e.last_name,
		       a.organizational_unit_id, u.name, a.unit_type, a.assignment_type,
		       a.effective_from, a.effective_to, a.notes
		FROM employee_organizational_assignments a
		JOIN employees e ON e.id=a.employee_id
		JOIN organizational_units u ON u.id=a.organizational_unit_id
		WHERE a.employee_id=$1
		ORDER BY a.effective_to NULLS FIRST, a.effective_from DESC
	`, employeeID)
	if err != nil {
		return nil, fmt.Errorf("list employee organizational assignments: %w", err)
	}
	defer rows.Close()
	result := make([]models.EmployeeOrganizationalAssignment, 0)
	for rows.Next() {
		var assignment models.EmployeeOrganizationalAssignment
		if err := rows.Scan(&assignment.ID, &assignment.EmployeeID, &assignment.EmployeeName,
			&assignment.OrganizationalUnitID, &assignment.UnitName, &assignment.UnitType,
			&assignment.AssignmentType, &assignment.EffectiveFrom, &assignment.EffectiveTo, &assignment.Notes); err != nil {
			return nil, fmt.Errorf("scan employee assignment: %w", err)
		}
		result = append(result, assignment)
	}
	return result, rows.Err()
}

func (r *organizationalRepository) ListUnitAssignments(ctx context.Context, unitID int64) ([]models.EmployeeOrganizationalAssignment, error) {
	rows, err := r.pool.Query(ctx, `
		SELECT a.id, a.employee_id, e.first_name || ' ' || e.last_name, e.email, e.status,
		       a.organizational_unit_id, u.name, a.unit_type, a.assignment_type,
		       a.effective_from, a.effective_to, a.notes
		FROM employee_organizational_assignments a
		JOIN employees e ON e.id=a.employee_id
		JOIN organizational_units u ON u.id=a.organizational_unit_id
		WHERE a.organizational_unit_id=$1 AND a.effective_to IS NULL
		ORDER BY e.last_name, e.first_name, a.assignment_type
	`, unitID)
	if err != nil {
		return nil, fmt.Errorf("list organizational unit assignments: %w", err)
	}
	defer rows.Close()
	result := make([]models.EmployeeOrganizationalAssignment, 0)
	for rows.Next() {
		var assignment models.EmployeeOrganizationalAssignment
		if err := rows.Scan(&assignment.ID, &assignment.EmployeeID, &assignment.EmployeeName,
			&assignment.EmployeeEmail, &assignment.EmployeeStatus, &assignment.OrganizationalUnitID,
			&assignment.UnitName, &assignment.UnitType, &assignment.AssignmentType,
			&assignment.EffectiveFrom, &assignment.EffectiveTo, &assignment.Notes); err != nil {
			return nil, fmt.Errorf("scan organizational unit assignment: %w", err)
		}
		result = append(result, assignment)
	}
	return result, rows.Err()
}

func (r *organizationalRepository) RemoveEmployeeAssignment(ctx context.Context, assignmentID int64, actorID string) error {
	tx, err := r.pool.Begin(ctx)
	if err != nil {
		return fmt.Errorf("begin remove employee assignment: %w", err)
	}
	defer tx.Rollback(ctx)
	var employeeID int
	var unitType, assignmentType string
	var unitID int64
	var departmentID *int
	err = tx.QueryRow(ctx, `
		SELECT a.employee_id, a.organizational_unit_id, a.unit_type, a.assignment_type, u.department_id
		FROM employee_organizational_assignments a
		JOIN organizational_units u ON u.id=a.organizational_unit_id
		WHERE a.id=$1 AND a.effective_to IS NULL FOR UPDATE OF a
	`, assignmentID).Scan(&employeeID, &unitID, &unitType, &assignmentType, &departmentID)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("active employee assignment not found")
	}
	if err != nil {
		return fmt.Errorf("load employee assignment: %w", err)
	}
	if unitType == "department" && assignmentType == "primary" {
		return errors.New("primary department assignment cannot be removed; transfer the employee instead")
	}
	if _, err := tx.Exec(ctx, `
		UPDATE employee_organizational_assignments
		SET effective_to=GREATEST(CURRENT_TIMESTAMP, effective_from + INTERVAL '1 microsecond')
		WHERE id=$1
	`, assignmentID); err != nil {
		return fmt.Errorf("end employee assignment: %w", err)
	}
	if err := writeOrganizationalHistory(ctx, tx, "employee", int64(employeeID), "assignment_removed",
		map[string]any{"organizational_unit_id": unitID, "unit_type": unitType, "assignment_type": assignmentType},
		nil, nullableUUID(actorID), ""); err != nil {
		return err
	}
	return tx.Commit(ctx)
}

func (r *organizationalRepository) TransferEmployee(ctx context.Context, req dto.TransferEmployeeRequest, actorID string) error {
	if req.EmployeeID <= 0 || req.FromUnitID <= 0 || req.ToUnitID <= 0 || req.FromUnitID == req.ToUnitID {
		return errors.New("employee and distinct source and destination unit IDs are required")
	}
	tx, err := r.pool.Begin(ctx)
	if err != nil {
		return fmt.Errorf("begin employee transfer: %w", err)
	}
	defer tx.Rollback(ctx)
	var employeeStatus string
	err = tx.QueryRow(ctx, `SELECT status FROM employees WHERE id=$1 FOR UPDATE`, req.EmployeeID).Scan(&employeeStatus)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("employee not found")
	}
	if err != nil {
		return fmt.Errorf("load employee for transfer: %w", err)
	}
	if employeeStatus != "Active" {
		return errors.New("only active employees may be transferred")
	}
	var sourceType, targetType string
	var sourceDept, targetDept *int
	err = tx.QueryRow(ctx, `SELECT unit_type, department_id FROM organizational_units WHERE id=$1 AND status='active' FOR UPDATE`, req.FromUnitID).Scan(&sourceType, &sourceDept)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("active source unit not found")
	}
	if err != nil {
		return fmt.Errorf("load transfer source: %w", err)
	}
	err = tx.QueryRow(ctx, `SELECT unit_type, department_id FROM organizational_units WHERE id=$1 AND status='active' FOR UPDATE`, req.ToUnitID).Scan(&targetType, &targetDept)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("active destination unit not found")
	}
	if err != nil {
		return fmt.Errorf("load transfer destination: %w", err)
	}
	if sourceType != targetType {
		return errors.New("employee transfers must remain within the same unit type")
	}
	if sourceDept == nil || targetDept == nil || *sourceDept != *targetDept {
		return errors.New("employee transfers must remain within the same department; transfer the department assignment separately")
	}
	var assignmentType string
	var assignmentStartsAt time.Time
	err = tx.QueryRow(ctx, `
		SELECT assignment_type, effective_from FROM employee_organizational_assignments
		WHERE employee_id=$1 AND organizational_unit_id=$2 AND effective_to IS NULL
		FOR UPDATE
	`, req.EmployeeID, req.FromUnitID).Scan(&assignmentType, &assignmentStartsAt)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("employee has no active assignment to the source unit")
	}
	if err != nil {
		return fmt.Errorf("load employee source assignment: %w", err)
	}
	effectiveFrom := req.EffectiveFrom
	if effectiveFrom.IsZero() {
		effectiveFrom = time.Now().UTC()
	}
	if !effectiveFrom.After(assignmentStartsAt) {
		return errors.New("transfer effective date must follow the current assignment start")
	}
	actor := nullableUUID(actorID)
	if _, err := tx.Exec(ctx, `
		UPDATE employee_organizational_assignments SET effective_to=$1
		WHERE employee_id=$2 AND organizational_unit_id=$3 AND effective_to IS NULL
	`, effectiveFrom, req.EmployeeID, req.FromUnitID); err != nil {
		return fmt.Errorf("end employee source assignment: %w", err)
	}
	if _, err := tx.Exec(ctx, `
		INSERT INTO employee_organizational_assignments
			(employee_id, organizational_unit_id, unit_type, assignment_type, effective_from, assigned_by, notes)
		VALUES ($1,$2,$3,$4,$5,$6,$7)
	`, req.EmployeeID, req.ToUnitID, targetType, assignmentType, effectiveFrom, actor, strings.TrimSpace(req.Notes)); err != nil {
		return fmt.Errorf("create employee destination assignment: %w", err)
	}
	if err := writeOrganizationalHistory(ctx, tx, "employee", int64(req.EmployeeID), "transferred",
		map[string]any{"organizational_unit_id": req.FromUnitID},
		map[string]any{"organizational_unit_id": req.ToUnitID, "assignment_type": assignmentType},
		actor, req.Notes); err != nil {
		return err
	}
	return tx.Commit(ctx)
}

func (r *organizationalRepository) SetReporting(ctx context.Context, req dto.SetReportingRelationshipRequest, actorID string) error {
	if req.EmployeeID <= 0 || req.ManagerID <= 0 {
		return errors.New("employee_id and manager_id must be positive integers")
	}
	if req.EmployeeID == req.ManagerID {
		return errors.New("an employee cannot report to themselves")
	}
	effectiveFrom := req.EffectiveFrom
	if effectiveFrom.IsZero() {
		effectiveFrom = time.Now().UTC()
	}
	tx, err := r.pool.Begin(ctx)
	if err != nil {
		return fmt.Errorf("begin reporting change: %w", err)
	}
	defer tx.Rollback(ctx)
	var employeeStatus, managerStatus string
	if err := tx.QueryRow(ctx, `SELECT status FROM employees WHERE id=$1 FOR UPDATE`, req.EmployeeID).Scan(&employeeStatus); errors.Is(err, pgx.ErrNoRows) {
		return errors.New("employee not found")
	} else if err != nil {
		return fmt.Errorf("load employee reporting status: %w", err)
	}
	if err := tx.QueryRow(ctx, `SELECT status FROM employees WHERE id=$1 FOR UPDATE`, req.ManagerID).Scan(&managerStatus); errors.Is(err, pgx.ErrNoRows) {
		return errors.New("manager not found")
	} else if err != nil {
		return fmt.Errorf("load manager reporting status: %w", err)
	}
	if employeeStatus != "Active" || managerStatus != "Active" {
		return errors.New("employee and manager must both be active")
	}
	var cycle bool
	err = tx.QueryRow(ctx, `
		WITH RECURSIVE manager_chain(employee_id, manager_id, path) AS (
			SELECT employee_id, manager_id, ARRAY[employee_id, manager_id]
			FROM reporting_relationships WHERE employee_id=$1 AND effective_to IS NULL
			UNION ALL
			SELECT r.employee_id, r.manager_id, c.path || r.manager_id
			FROM manager_chain c
			JOIN reporting_relationships r ON r.employee_id=c.manager_id AND r.effective_to IS NULL
			WHERE NOT r.manager_id = ANY(c.path) AND cardinality(c.path) < 100
		)
		SELECT EXISTS (SELECT 1 FROM manager_chain WHERE manager_id=$2)
	`, req.ManagerID, req.EmployeeID).Scan(&cycle)
	if err != nil {
		return fmt.Errorf("validate reporting cycle: %w", err)
	}
	if cycle {
		return errors.New("reporting relationship would create a cycle")
	}
	var oldManagerID *int
	var oldStartsAt *time.Time
	err = tx.QueryRow(ctx, `
		SELECT manager_id, effective_from FROM reporting_relationships
		WHERE employee_id=$1 AND effective_to IS NULL FOR UPDATE
	`, req.EmployeeID).Scan(&oldManagerID, &oldStartsAt)
	if err != nil && !errors.Is(err, pgx.ErrNoRows) {
		return fmt.Errorf("load current reporting relationship: %w", err)
	}
	if oldStartsAt != nil && !effectiveFrom.After(*oldStartsAt) {
		return errors.New("new reporting relationship effective date must follow the current relationship start")
	}
	actor := nullableUUID(actorID)
	if _, err := tx.Exec(ctx, `UPDATE reporting_relationships SET effective_to=$1 WHERE employee_id=$2 AND effective_to IS NULL`, effectiveFrom, req.EmployeeID); err != nil {
		return fmt.Errorf("end previous reporting relationship: %w", err)
	}
	if _, err := tx.Exec(ctx, `
		INSERT INTO reporting_relationships (employee_id, manager_id, effective_from, assigned_by, reason)
		VALUES ($1,$2,$3,$4,$5)
	`, req.EmployeeID, req.ManagerID, effectiveFrom, actor, strings.TrimSpace(req.Reason)); err != nil {
		return fmt.Errorf("create reporting relationship: %w", err)
	}
	if _, err := tx.Exec(ctx, `UPDATE employees SET manager_id=$1, updated_at=CURRENT_TIMESTAMP WHERE id=$2`, req.ManagerID, req.EmployeeID); err != nil {
		return fmt.Errorf("update employee manager compatibility field: %w", err)
	}
	if err := writeOrganizationalHistory(ctx, tx, "employee", int64(req.EmployeeID), "reporting_manager_changed",
		map[string]any{"manager_id": oldManagerID},
		map[string]any{"manager_id": req.ManagerID}, actor, req.Reason); err != nil {
		return err
	}
	return tx.Commit(ctx)
}

func (r *organizationalRepository) ListReporting(ctx context.Context, employeeID, managerID int) ([]models.ReportingRelationship, error) {
	rows, err := r.pool.Query(ctx, `
		SELECT r.id, r.employee_id, e.first_name || ' ' || e.last_name,
		       r.manager_id, m.first_name || ' ' || m.last_name,
		       r.effective_from, r.effective_to, r.reason
		FROM reporting_relationships r
		JOIN employees e ON e.id=r.employee_id
		JOIN employees m ON m.id=r.manager_id
		WHERE ($1=0 OR r.employee_id=$1) AND ($2=0 OR r.manager_id=$2)
		ORDER BY r.effective_to NULLS FIRST, r.effective_from DESC
	`, employeeID, managerID)
	if err != nil {
		return nil, fmt.Errorf("list reporting relationships: %w", err)
	}
	defer rows.Close()
	result := make([]models.ReportingRelationship, 0)
	for rows.Next() {
		var relation models.ReportingRelationship
		if err := rows.Scan(&relation.ID, &relation.EmployeeID, &relation.EmployeeName,
			&relation.ManagerID, &relation.ManagerName, &relation.EffectiveFrom, &relation.EffectiveTo, &relation.Reason); err != nil {
			return nil, fmt.Errorf("scan reporting relationship: %w", err)
		}
		result = append(result, relation)
	}
	return result, rows.Err()
}

func (r *organizationalRepository) RemoveReporting(ctx context.Context, relationshipID int64, actorID string) error {
	tx, err := r.pool.Begin(ctx)
	if err != nil {
		return fmt.Errorf("begin remove reporting relationship: %w", err)
	}
	defer tx.Rollback(ctx)
	var employeeID, managerID int
	err = tx.QueryRow(ctx, `
		SELECT employee_id, manager_id FROM reporting_relationships
		WHERE id=$1 AND effective_to IS NULL FOR UPDATE
	`, relationshipID).Scan(&employeeID, &managerID)
	if errors.Is(err, pgx.ErrNoRows) {
		return errors.New("active reporting relationship not found")
	}
	if err != nil {
		return fmt.Errorf("load reporting relationship: %w", err)
	}
	if _, err := tx.Exec(ctx, `
		UPDATE reporting_relationships
		SET effective_to=GREATEST(CURRENT_TIMESTAMP, effective_from + INTERVAL '1 microsecond')
		WHERE id=$1
	`, relationshipID); err != nil {
		return fmt.Errorf("end reporting relationship: %w", err)
	}
	if _, err := tx.Exec(ctx, `UPDATE employees SET manager_id=NULL, updated_at=CURRENT_TIMESTAMP WHERE id=$1 AND manager_id=$2`, employeeID, managerID); err != nil {
		return fmt.Errorf("clear employee manager compatibility field: %w", err)
	}
	if err := writeOrganizationalHistory(ctx, tx, "employee", int64(employeeID), "reporting_manager_removed",
		map[string]any{"manager_id": managerID}, nil, nullableUUID(actorID), ""); err != nil {
		return err
	}
	return tx.Commit(ctx)
}

func (r *organizationalRepository) ListHistory(ctx context.Context, entityType string, entityID int64, limit int) ([]models.OrganizationalHistoryEntry, error) {
	if limit < 1 || limit > 500 {
		limit = 100
	}
	rows, err := r.pool.Query(ctx, `
		SELECT id, entity_type, entity_id, action, previous_value, new_value, changed_by, effective_at, reason
		FROM organizational_change_history
		WHERE ($1='' OR entity_type=$1) AND ($2=0 OR entity_id=$2)
		ORDER BY effective_at DESC, id DESC
		LIMIT $3
	`, entityType, entityID, limit)
	if err != nil {
		return nil, fmt.Errorf("list organizational history: %w", err)
	}
	defer rows.Close()
	result := make([]models.OrganizationalHistoryEntry, 0)
	for rows.Next() {
		var entry models.OrganizationalHistoryEntry
		var previous, next []byte
		if err := rows.Scan(&entry.ID, &entry.EntityType, &entry.EntityID, &entry.Action,
			&previous, &next, &entry.ChangedBy, &entry.EffectiveAt, &entry.Reason); err != nil {
			return nil, fmt.Errorf("scan organizational history: %w", err)
		}
		if len(previous) > 0 && string(previous) != "null" {
			var value any
			if err := json.Unmarshal(previous, &value); err != nil {
				return nil, fmt.Errorf("decode previous history value: %w", err)
			}
			entry.PreviousValue = value
		}
		if len(next) > 0 && string(next) != "null" {
			var value any
			if err := json.Unmarshal(next, &value); err != nil {
				return nil, fmt.Errorf("decode new history value: %w", err)
			}
			entry.NewValue = value
		}
		result = append(result, entry)
	}
	return result, rows.Err()
}

func parseEffectiveDate(value string) (time.Time, error) {
	if strings.TrimSpace(value) == "" {
		return time.Now().UTC(), nil
	}
	date, err := time.Parse(time.RFC3339, value)
	if err == nil {
		return date.UTC(), nil
	}
	date, err = time.Parse("2006-01-02", value)
	if err != nil {
		return time.Time{}, errors.New("effective_from must be an RFC3339 timestamp or YYYY-MM-DD date")
	}
	return date.UTC(), nil
}

func nullableUUID(value string) any {
	if strings.TrimSpace(value) == "" {
		return nil
	}
	return value
}

func writeOrganizationalHistory(ctx context.Context, tx pgx.Tx, entityType string, entityID int64, action string, previous, next any, actor any, reason string) error {
	var prevJSON, nextJSON any
	if previous != nil {
		data, err := json.Marshal(previous)
		if err != nil {
			return fmt.Errorf("encode previous organizational value: %w", err)
		}
		prevJSON = data
	}
	if next != nil {
		data, err := json.Marshal(next)
		if err != nil {
			return fmt.Errorf("encode new organizational value: %w", err)
		}
		nextJSON = data
	}
	if _, err := tx.Exec(ctx, `
		INSERT INTO organizational_change_history
			(entity_type, entity_id, action, previous_value, new_value, changed_by, reason)
		VALUES ($1,$2,$3,$4,$5,$6,$7)
	`, entityType, entityID, action, prevJSON, nextJSON, actor, strings.TrimSpace(reason)); err != nil {
		return fmt.Errorf("record organizational history: %w", err)
	}
	return nil
}
