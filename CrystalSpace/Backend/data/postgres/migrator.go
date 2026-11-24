package postgres

import (
	"context"
	_ "embed"
	"fmt"
	"log/slog"

	"github.com/jackc/pgx/v5/pgxpool"
)

//go:embed schema.sql
var schemaSQL string

//go:embed migrations/000006_organizational_structure.up.sql
var organizationalStructureMigration string

//go:embed migrations/000007_project_management_enhancements.up.sql
var projectManagementEnhancementsMigration string

//go:embed migrations/000008_project_members.up.sql
var projectMembersMigration string

//go:embed migrations/000009_project_budget_adjustments.up.sql
var projectBudgetAdjustmentsMigration string

// AutoMigrate applies the database schema if tables do not exist.
func AutoMigrate(ctx context.Context, pool *pgxpool.Pool) error {
	slog.Info("Running PostgreSQL schema auto-migration...")
	if _, err := pool.Exec(ctx, schemaSQL); err != nil {
		return fmt.Errorf("auto-migration failed: %w", err)
	}
	if err := applyMigration(ctx, pool, "000006_organizational_structure", organizationalStructureMigration); err != nil {
		return fmt.Errorf("organizational structure migration failed: %w", err)
	}
	if err := applyMigration(ctx, pool, "000007_project_management_enhancements", projectManagementEnhancementsMigration); err != nil {
		return fmt.Errorf("project management enhancements migration failed: %w", err)
	}
	if err := applyMigration(ctx, pool, "000008_project_members", projectMembersMigration); err != nil {
		return fmt.Errorf("project members migration failed: %w", err)
	}
	if err := applyMigration(ctx, pool, "000009_project_budget_adjustments", projectBudgetAdjustmentsMigration); err != nil {
		return fmt.Errorf("project budget adjustments migration failed: %w", err)
	}
	slog.Info("PostgreSQL schema auto-migration completed successfully")
	return nil
}

func applyMigration(ctx context.Context, pool *pgxpool.Pool, version, migration string) error {
	if _, err := pool.Exec(ctx, `
		CREATE TABLE IF NOT EXISTS schema_migrations (
			version TEXT PRIMARY KEY,
			applied_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
		)
	`); err != nil {
		return fmt.Errorf("create migration ledger: %w", err)
	}

	tx, err := pool.Begin(ctx)
	if err != nil {
		return fmt.Errorf("begin migration transaction: %w", err)
	}
	defer tx.Rollback(ctx)

	var applied bool
	if err := tx.QueryRow(ctx, `SELECT EXISTS (SELECT 1 FROM schema_migrations WHERE version = $1)`, version).Scan(&applied); err != nil {
		return fmt.Errorf("check migration version: %w", err)
	}
	if applied {
		return tx.Commit(ctx)
	}

	if _, err := tx.Exec(ctx, migration); err != nil {
		return fmt.Errorf("execute %s: %w", version, err)
	}
	if _, err := tx.Exec(ctx, `INSERT INTO schema_migrations (version) VALUES ($1)`, version); err != nil {
		return fmt.Errorf("record %s: %w", version, err)
	}
	if err := tx.Commit(ctx); err != nil {
		return fmt.Errorf("commit %s: %w", version, err)
	}
	slog.Info("Applied database migration", "version", version)
	return nil
}
