import React, { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { AlertCircle, Plus, Users } from 'lucide-react';
import { queryKeys } from '../../../core/api/queryClient';
import { usePermissions } from '../../../core/context/PermissionContext';
import { useNotification } from '../../../core/context/NotificationContext';
import { Button, Card } from '../../../core/ui';
import {
  organizationalUnitsApi,
  type CreateOrgUnitPayload,
  type DepartmentHierarchy,
} from '../api/organizationalUnitsApi';

type DirectoryType = 'team' | 'sub-team';

interface OrgUnitDirectoryPageProps {
  unitType: DirectoryType;
}

const errorMessage = (error: unknown) =>
  error instanceof Error ? error.message : 'Something went wrong. Please try again.';

export const OrgUnitDirectoryPage: React.FC<OrgUnitDirectoryPageProps> = ({ unitType }) => {
  const queryClient = useQueryClient();
  const { can } = usePermissions();
  const { success } = useNotification();
  const [isFormOpen, setIsFormOpen] = useState(false);
  const [name, setName] = useState('');
  const [code, setCode] = useState('');
  const [description, setDescription] = useState('');
  const [parentId, setParentId] = useState('');

  const isSubTeam = unitType === 'sub-team';
  const label = isSubTeam ? 'Sub-team' : 'Team';
  const requiredParentType = isSubTeam ? 'team' : 'department';

  const unitsQuery = useQuery({
    queryKey: queryKeys.organizationalUnits.all,
    queryFn: organizationalUnitsApi.list,
  });
  const units = unitsQuery.data ?? [];
  const directory = units.filter((unit) => unit.unit_type === unitType);
  const parents = units.filter((unit) => unit.unit_type === requiredParentType);

  const createMutation = useMutation({
    mutationFn: (payload: CreateOrgUnitPayload) => organizationalUnitsApi.create(payload),
    onSuccess: (created) => {
      queryClient.invalidateQueries({ queryKey: queryKeys.organizationalUnits.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.organizationalUnits.hierarchy });
      success(`${label} created`, `${created.name} has been added to the organization.`);
      setName('');
      setCode('');
      setDescription('');
      setParentId('');
      setIsFormOpen(false);
    },
  });

  const canCreate = can('organizational_units', 'create');
  const endpointUnavailable =
    unitsQuery.error &&
    (unitsQuery.error as { statusCode?: number }).statusCode === 404;

  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault();
    if (!name.trim() || !code.trim() || !parentId) return;
    createMutation.mutate({
      name: name.trim(),
      code: code.trim().toUpperCase(),
      description: description.trim() || undefined,
      unit_type: unitType,
      parent_id: Number(parentId),
    });
  };

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-5)' }}>
      <header style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', flexWrap: 'wrap', gap: 'var(--space-3)' }}>
        <div>
          <h1 className="page-title">{label}s</h1>
          <p style={{ color: 'var(--text-secondary)', marginTop: 'var(--space-1)' }}>
            Browse {isSubTeam ? 'sub-teams within teams' : 'teams within departments'}.
          </p>
        </div>
        {canCreate && (
          <Button onClick={() => setIsFormOpen((open) => !open)}>
            <Plus size={16} /> {isFormOpen ? 'Close form' : `Add ${label.toLowerCase()}`}
          </Button>
        )}
      </header>

      {isFormOpen && canCreate && (
        <Card>
          <h2 className="section-title">Create {label.toLowerCase()}</h2>
          <form onSubmit={handleSubmit} style={{ display: 'grid', gap: 'var(--space-4)' }}>
            <div className="form-group">
              <label className="form-label" htmlFor={`${unitType}-name`}>{label} name</label>
              <input
                id={`${unitType}-name`}
                className="form-control"
                value={name}
                onChange={(event) => setName(event.target.value)}
                required
                maxLength={120}
              />
            </div>
            <div className="form-group">
              <label className="form-label" htmlFor={`${unitType}-code`}>Code</label>
              <input
                id={`${unitType}-code`}
                className="form-control"
                value={code}
                onChange={(event) => setCode(event.target.value.toUpperCase())}
                required
                maxLength={20}
              />
            </div>
            <div className="form-group">
              <label className="form-label" htmlFor={`${unitType}-parent`}>
                Parent {isSubTeam ? 'team' : 'department'}
              </label>
              <select
                id={`${unitType}-parent`}
                className="form-control"
                value={parentId}
                onChange={(event) => setParentId(event.target.value)}
                required
                disabled={unitsQuery.isLoading || parents.length === 0}
              >
                <option value="">Select a {isSubTeam ? 'team' : 'department'}</option>
                {parents.map((parent) => (
                  <option key={parent.id} value={parent.id}>
                    {parent.name} ({parent.code})
                  </option>
                ))}
              </select>
              {!unitsQuery.isLoading && parents.length === 0 && !unitsQuery.isError && (
                <small className="form-hint">
                  {isSubTeam ? 'Create a team first.' : 'Create a department first.'}
                </small>
              )}
            </div>
            <div className="form-group">
              <label className="form-label" htmlFor={`${unitType}-description`}>Description</label>
              <textarea
                id={`${unitType}-description`}
                className="form-control"
                rows={3}
                value={description}
                onChange={(event) => setDescription(event.target.value)}
              />
            </div>
            {createMutation.isError && (
              <div role="alert" className="form-error">
                <AlertCircle size={16} /> {errorMessage(createMutation.error)}
              </div>
            )}
            <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 'var(--space-2)' }}>
              <Button variant="secondary" onClick={() => setIsFormOpen(false)}>Cancel</Button>
              <Button type="submit" disabled={createMutation.isPending || !parentId}>
                {createMutation.isPending ? 'Saving…' : `Create ${label.toLowerCase()}`}
              </Button>
            </div>
          </form>
        </Card>
      )}

      <Card>
        <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: 'var(--space-4)' }}>
          <h2 className="section-title">{label} directory</h2>
          {!unitsQuery.isLoading && !unitsQuery.isError && (
            <span className="badge">{directory.length} {directory.length === 1 ? 'unit' : 'units'}</span>
          )}
        </div>

        {unitsQuery.isLoading && (
          <div role="status" aria-live="polite" style={{ padding: '2rem 1rem', textAlign: 'center', color: 'var(--text-secondary)' }}>
            Loading {label.toLowerCase()} directory…
          </div>
        )}
        {unitsQuery.isError && (
          <div role="alert" className="form-error" style={{ alignItems: 'flex-start' }}>
            <AlertCircle size={16} />
            <div>
              <strong>{endpointUnavailable ? 'Organizational unit API is not available yet.' : 'Could not load the directory.'}</strong>
              <div>{errorMessage(unitsQuery.error)}</div>
              <Button size="small" variant="outline" onClick={() => unitsQuery.refetch()} style={{ marginTop: 'var(--space-3)' }}>
                Try again
              </Button>
            </div>
          </div>
        )}
        {unitsQuery.isSuccess && directory.length === 0 && (
          <div style={{ padding: '2.5rem 1rem', textAlign: 'center', color: 'var(--text-secondary)' }}>
            <Users size={24} style={{ marginBottom: 'var(--space-2)' }} />
            <div>No {label.toLowerCase()}s found.</div>
            {canCreate && <div>Create a {label.toLowerCase()} to get started.</div>}
          </div>
        )}
        {unitsQuery.isSuccess && directory.length > 0 && (
          <div style={{ overflowX: 'auto' }}>
            <table className="data-table">
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Code</th>
                  <th>{isSubTeam ? 'Team' : 'Department'}</th>
                  <th>Description</th>
                </tr>
              </thead>
              <tbody>
                {directory.map((unit: DepartmentHierarchy) => {
                  const parent = units.find(
                    (candidate) =>
                      candidate.id === unit.parent_id ||
                      candidate.id === unit.parent_department_id
                  );
                  return (
                    <tr key={unit.id}>
                      <td>{unit.name}</td>
                      <td><span className="badge">{unit.code}</span></td>
                      <td>{parent?.name ?? '—'}</td>
                      <td>{unit.description || '—'}</td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        )}
      </Card>
    </div>
  );
};
