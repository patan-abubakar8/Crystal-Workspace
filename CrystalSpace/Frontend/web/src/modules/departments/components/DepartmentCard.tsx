import React from 'react';
import { ArrowUpRight, Layers3, Pencil, UsersRound } from 'lucide-react';
import type { DepartmentHierarchy } from '../../organizational/api/organizationalUnitsApi';
import { Button, Card } from '../../../core/ui';

interface DepartmentCardProps {
  department: DepartmentHierarchy;
  onOpen: () => void;
  onEdit?: () => void;
  onArchive?: () => void;
}

export const DepartmentCard: React.FC<DepartmentCardProps> = ({
  department,
  onOpen,
  onEdit,
  onArchive,
}) => (
  <Card className="department-card">
    <div style={{ display: 'flex', justifyContent: 'space-between', gap: 'var(--space-3)' }}>
      <button
        type="button"
        onClick={onOpen}
        aria-label={`View ${department.name} details`}
        style={{
          display: 'flex',
          alignItems: 'center',
          gap: 'var(--space-3)',
          minWidth: 0,
          padding: 0,
          border: 0,
          background: 'transparent',
          color: 'inherit',
          textAlign: 'left',
          cursor: 'pointer',
        }}
      >
        <span
          aria-hidden="true"
          style={{
            display: 'grid',
            placeItems: 'center',
            width: 44,
            height: 44,
            flexShrink: 0,
            borderRadius: 'var(--radius-md)',
            background: 'var(--bg-surface-hover)',
            color: 'var(--text-primary)',
          }}
        >
          <Layers3 size={21} />
        </span>
        <span style={{ minWidth: 0 }}>
          <span style={{ display: 'block', fontWeight: 650, overflow: 'hidden', textOverflow: 'ellipsis' }}>
            {department.name}
          </span>
          <span className="form-hint">{department.code}</span>
        </span>
      </button>
      <span className="badge badge-primary">Department</span>
    </div>

    <p
      style={{
        minHeight: '2.75rem',
        margin: 'var(--space-4) 0',
        color: 'var(--text-secondary)',
        lineHeight: 1.55,
      }}
    >
      {department.description || 'No department description has been added.'}
    </p>

    {department.department_id && (
      <div style={{ marginBottom: 'var(--space-3)', fontSize: '0.875rem' }}>
        <span className="form-hint">Department head · </span>
        <span style={{ color: department.department_head ? 'var(--text-primary)' : 'var(--text-secondary)' }}>
          {department.department_head?.name ?? 'Not assigned'}
        </span>
      </div>
    )}

    <div
      style={{
        display: 'flex',
        alignItems: 'center',
        gap: 'var(--space-5)',
        padding: 'var(--space-3) 0',
        borderTop: '1px solid var(--border-subtle)',
        borderBottom: '1px solid var(--border-subtle)',
        color: 'var(--text-secondary)',
        fontSize: '0.875rem',
      }}
    >
      <span style={{ display: 'inline-flex', alignItems: 'center', gap: 'var(--space-2)' }}>
        <UsersRound size={15} /> {department.employee_count ?? '—'} employees
      </span>
      <span style={{ display: 'inline-flex', alignItems: 'center', gap: 'var(--space-2)' }}>
        <Layers3 size={15} /> {department.team_count ?? '—'} teams
      </span>
    </div>

    <div
      style={{
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'center',
        gap: 'var(--space-2)',
        paddingTop: 'var(--space-3)',
      }}
    >
      <Button variant="outline" size="small" onClick={onOpen}>
        View department <ArrowUpRight size={14} />
      </Button>
      <div style={{ display: 'flex', gap: 'var(--space-2)' }}>
        {onEdit && (
          <Button variant="outline" size="small" onClick={onEdit} aria-label={`Edit ${department.name}`}>
            <Pencil size={14} />
          </Button>
        )}
        {onArchive && (
          <Button variant="outline" size="small" onClick={onArchive} aria-label={`Archive ${department.name}`}>
            Archive
          </Button>
        )}
      </div>
    </div>
  </Card>
);
