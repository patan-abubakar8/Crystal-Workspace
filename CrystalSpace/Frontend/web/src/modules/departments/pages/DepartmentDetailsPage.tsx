import React, { useMemo, useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { AlertCircle, ArrowLeft, Building2, CalendarDays, Layers3, Plus, UsersRound } from 'lucide-react';
import { Tabs } from '../../../design-system';
import { queryKeys } from '../../../core/api/queryClient';
import { Button, Card } from '../../../core/ui';
import { usePermissions } from '../../../core/context/PermissionContext';
import { useNotification } from '../../../core/context/NotificationContext';
import {
  leadershipAssignmentsApi,
  organizationalUnitsApi,
} from '../../organizational/api/organizationalUnitsApi';
import type { DepartmentHierarchy as OrganizationalUnit } from '../../organizational/api/organizationalUnitsApi';
import { employeeApi } from '../../employees/api/employeeApi';
import { departmentApi } from '../api/departmentApi';
import { DepartmentEmployeesPage } from '../components/DepartmentEmployeesPage';
import { TeamOverviewPage } from './TeamOverviewPage';

interface DepartmentDetailsPageProps {
  departmentId: number;
  onBack: () => void;
}

const errorMessage = (error: unknown) =>
  error instanceof Error ? error.message : 'Something went wrong. Please try again.';

export const DepartmentDetailsPage: React.FC<DepartmentDetailsPageProps> = ({ departmentId, onBack }) => {
  const [section, setSection] = useState<'overview' | 'employees' | 'teams'>('overview');
  const [isTeamFormOpen, setIsTeamFormOpen] = useState(false);
  const [teamName, setTeamName] = useState('');
  const [teamCode, setTeamCode] = useState('');
  const [teamDescription, setTeamDescription] = useState('');
  const [selectedTeam, setSelectedTeam] = useState<OrganizationalUnit | null>(null);
  const { can } = usePermissions();
  const { success, error } = useNotification();
  const queryClient = useQueryClient();
  const canViewEmployees = can('employees', 'view');
  const canViewUnits = can('organizational_units', 'view');
  const canCreateUnits = can('organizational_units', 'create');
  const canManageLeadership = can('organizational_assignments', 'update');
  const departmentQuery = useQuery({
    queryKey: ['departments', 'detail', departmentId],
    queryFn: () => departmentApi.getByID(departmentId),
  });
  const unitsQuery = useQuery({
    queryKey: queryKeys.organizationalUnits.all,
    queryFn: organizationalUnitsApi.list,
    enabled: canViewUnits,
  });
  const department = departmentQuery.data;
  const orgUnit = unitsQuery.data?.find(
    (unit) => unit.unit_type === 'department' && unit.department_id === departmentId
  );
  const employeesQuery = useQuery({
    queryKey: queryKeys.employees.list({ scope: 'department-head-options' }),
    queryFn: () => employeeApi.list({ page_size: 200 }),
    enabled: canManageLeadership,
  });
  const managerId = orgUnit?.department_head?.employee_id ?? department?.manager_id ?? null;
  const managerQuery = useQuery({
    queryKey: queryKeys.employees.detail(managerId ?? 0),
    queryFn: () => employeeApi.getByID(managerId!),
    enabled: !!managerId && !orgUnit?.department_head,
  });
  const teams = useMemo(
    () => unitsQuery.data?.filter((unit) => unit.unit_type === 'team' && unit.parent_id === orgUnit?.id) ?? [],
    [orgUnit?.id, unitsQuery.data]
  );
  const activeEmployees = (employeesQuery.data ?? []).filter((employee) => employee.status === 'Active');

  const assignHeadMutation = useMutation({
    mutationFn: (employeeId: number) => leadershipAssignmentsApi.assignHead(orgUnit!.id, { employee_id: employeeId }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: queryKeys.organizationalUnits.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.organizationalUnits.hierarchy });
      queryClient.invalidateQueries({ queryKey: ['departments', 'detail', departmentId] });
      success('Department head updated', 'The department leadership assignment has been saved.');
    },
    onError: (cause) => error('Could not update department head', errorMessage(cause)),
  });
  const createTeamMutation = useMutation({
    mutationFn: () => organizationalUnitsApi.create({
      name: teamName.trim(),
      code: teamCode.trim().toUpperCase(),
      description: teamDescription.trim() || undefined,
      unit_type: 'team',
      parent_id: orgUnit!.id,
    }),
    onSuccess: (created) => {
      queryClient.invalidateQueries({ queryKey: queryKeys.organizationalUnits.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.organizationalUnits.hierarchy });
      setTeamName('');
      setTeamCode('');
      setTeamDescription('');
      setIsTeamFormOpen(false);
      success('Team created', `${created.name} has been added to ${department?.name}.`);
    },
    onError: (cause) => error('Could not create team', errorMessage(cause)),
  });

  if (departmentQuery.isLoading) {
    return <div role="status" aria-live="polite" className="form-hint">Loading department details…</div>;
  }
  if (departmentQuery.isError || !department) {
    return (
      <div role="alert" className="form-error">
        Could not load this department. {errorMessage(departmentQuery.error)}
        <Button size="small" variant="outline" onClick={onBack}>Back to departments</Button>
      </div>
    );
  }

  if (selectedTeam) {
    return (
      <TeamOverviewPage
        departmentId={department.id}
        departmentName={department.name}
        team={selectedTeam}
        onBack={() => setSelectedTeam(null)}
      />
    );
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--ds-space-4)', height: '100%', minHeight: 0 }}>
      <header style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', flexWrap: 'wrap', gap: 'var(--space-4)' }}>
        <h1 className="page-title" style={{ margin: 0 }}>Department Details</h1>
        <Button variant="outline" size="small" onClick={onBack}>
          <ArrowLeft size={15} /> Back to departments
        </Button>
      </header>

      <div
        className="canvas-elevated-card"
        style={{
          display: 'flex',
          flex: 1,
          flexDirection: 'column',
          gap: 'var(--ds-space-5)',
          minHeight: 0,
          overflowY: 'auto',
          padding: 'var(--ds-space-6)',
        }}
      >
        <header style={{ display: 'grid', gridTemplateColumns: '48px minmax(0, 1fr)', alignItems: 'center', gap: 'var(--ds-space-4)' }}>
          <span
            aria-hidden="true"
            style={{
              display: 'grid',
              placeItems: 'center',
              width: 48,
              height: 48,
              borderRadius: 'var(--ds-radius-3)',
              background: '#000',
              color: '#fff',
            }}
          >
            <Building2 size={22} />
          </span>
          <div style={{ minWidth: 0 }}>
            <div className="form-hint">{department.code}</div>
            <h2 className="section-title" style={{ margin: 0 }}>{department.name}</h2>
            <p style={{ margin: 'var(--space-1) 0 0', color: 'var(--text-secondary)', lineHeight: 1.5 }}>
              {department.description || 'Department overview and team information.'}
            </p>
          </div>
        </header>

        <Tabs
          tabs={[
            { id: 'overview', label: 'Overview' },
            ...(canViewEmployees ? [{ id: 'employees', label: 'Employees' }] : []),
            { id: 'teams', label: 'Teams' },
          ]}
          activeId={section}
          onChange={(id) => {
            if (id === 'overview' || id === 'employees' || id === 'teams') setSection(id);
          }}
          ariaLabel="Department sections"
          variant="monochrome"
          className="ds-tabs--divider-gap ds-tabs--compact"
        />

        <div style={{ display: 'grid', gap: 'var(--space-4)', minWidth: 0 }}>
          {section === 'overview' ? (
        <div style={{ display: 'grid', gap: 'var(--space-4)' }}>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(190px, 1fr))', gap: 'var(--space-4)' }}>
            <Card>
              <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--space-3)' }}>
                <UsersRound size={20} color="var(--color-primary-action)" />
                <div>
                  <div className="form-hint">Employees</div>
                  <strong style={{ fontSize: '1.35rem' }}>{orgUnit?.employee_count ?? '—'}</strong>
                </div>
              </div>
            </Card>
            <Card>
              <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--space-3)' }}>
                <Layers3 size={20} color="var(--color-primary-action)" />
                <div>
                  <div className="form-hint">Teams</div>
                  <strong style={{ fontSize: '1.35rem' }}>{orgUnit?.team_count ?? '—'}</strong>
                </div>
              </div>
            </Card>
            <Card>
              <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--space-3)' }}>
                <CalendarDays size={20} color="var(--color-primary-action)" />
                <div>
                  <div className="form-hint">Created</div>
                  <strong>{new Date(department.created_at).toLocaleDateString()}</strong>
                </div>
              </div>
            </Card>
          </div>

          <Card>
            <h2 className="section-title">About this department</h2>
            <p style={{ color: 'var(--text-secondary)', lineHeight: 1.65 }}>
              {department.description || 'No description has been added for this department.'}
            </p>
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: 'var(--space-4)', marginTop: 'var(--space-5)' }}>
              <div>
                <div className="form-hint">Department code</div>
                <strong>{department.code}</strong>
              </div>
              <div>
                <div className="form-hint">Department head</div>
                {orgUnit?.department_head ? (
                  <div>
                    <strong>{orgUnit.department_head.name}</strong>
                    <div className="form-hint">{orgUnit.department_head.email}</div>
                  </div>
                ) : managerId ? (
                  managerQuery.isLoading ? (
                    <span className="form-hint">Loading department head…</span>
                  ) : managerQuery.data ? (
                    <div>
                      <strong>{managerQuery.data.first_name} {managerQuery.data.last_name}</strong>
                      <div className="form-hint">{managerQuery.data.email}</div>
                    </div>
                  ) : (
                    <strong>Employee #{managerId}</strong>
                  )
                ) : (
                  <strong>
                    {unitsQuery.isLoading
                      ? 'Loading…'
                      : unitsQuery.isError
                        ? 'Temporarily unavailable'
                        : 'Not assigned'}
                  </strong>
                )}
                {canManageLeadership && orgUnit && (
                  <div style={{ marginTop: 'var(--space-2)' }}>
                    <label className="form-hint" htmlFor="department-head-select">Assign or change head</label>
                    <select
                      id="department-head-select"
                      className="form-control"
                      value={orgUnit.department_head?.employee_id ?? managerId ?? ''}
                      onChange={(event) => {
                        if (event.target.value) assignHeadMutation.mutate(Number(event.target.value));
                      }}
                      disabled={employeesQuery.isLoading || assignHeadMutation.isPending}
                    >
                      <option value="">Select an active employee</option>
                      {activeEmployees.map((employee) => (
                        <option key={employee.id} value={employee.id}>
                          {employee.first_name} {employee.last_name} · {employee.employee_code}
                        </option>
                      ))}
                    </select>
                    {assignHeadMutation.isPending && <span className="form-hint">Saving department head…</span>}
                    {assignHeadMutation.isError && (
                      <span role="alert" className="form-error">{errorMessage(assignHeadMutation.error)}</span>
                    )}
                  </div>
                )}
              </div>
              <div>
                <div className="form-hint">Last updated</div>
                <strong>{new Date(department.updated_at).toLocaleDateString()}</strong>
              </div>
            </div>
          </Card>
          {unitsQuery.isError && canViewUnits && (
            <div role="alert" className="form-error">
              <AlertCircle size={16} />
              <span>
                {((unitsQuery.error as { statusCode?: number }).statusCode === 404)
                  ? 'The API currently running is missing organizational routes. Restart the backend so team and leadership data can load.'
                  : `Department staffing totals are unavailable. ${errorMessage(unitsQuery.error)}`}
              </span>
            </div>
          )}
        </div>
      ) : section === 'teams' && canViewUnits ? (
        <div style={{ display: 'grid', gap: 'var(--space-4)' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 'var(--space-3)', flexWrap: 'wrap' }}>
            <div>
              <h2 className="section-title">Department teams</h2>
              <p className="form-hint">Teams are organized under {department.name}.</p>
            </div>
            {canCreateUnits && orgUnit && (
              <Button onClick={() => setIsTeamFormOpen((open) => !open)}>
                <Plus size={16} /> {isTeamFormOpen ? 'Cancel' : 'Create team'}
              </Button>
            )}
          </div>
          {isTeamFormOpen && orgUnit && (
            <Card>
              <h3 className="section-title">Create a team in {department.name}</h3>
              <form
                onSubmit={(event) => {
                  event.preventDefault();
                  if (teamName.trim() && teamCode.trim()) createTeamMutation.mutate();
                }}
                style={{ display: 'grid', gap: 'var(--space-4)' }}
              >
                <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: 'var(--space-4)' }}>
                  <div className="form-group">
                    <label className="form-label" htmlFor="team-name">Team name</label>
                    <input id="team-name" className="form-control" value={teamName} onChange={(event) => setTeamName(event.target.value)} required maxLength={120} />
                  </div>
                  <div className="form-group">
                    <label className="form-label" htmlFor="team-code">Team code</label>
                    <input id="team-code" className="form-control" value={teamCode} onChange={(event) => setTeamCode(event.target.value.toUpperCase())} required maxLength={20} />
                  </div>
                </div>
                <div className="form-group">
                  <label className="form-label" htmlFor="team-description">Description</label>
                  <textarea id="team-description" className="form-control" rows={3} value={teamDescription} onChange={(event) => setTeamDescription(event.target.value)} />
                </div>
                {createTeamMutation.isError && (
                  <div role="alert" className="form-error"><AlertCircle size={16} /> {errorMessage(createTeamMutation.error)}</div>
                )}
                <div style={{ display: 'flex', justifyContent: 'flex-end' }}>
                  <Button type="submit" disabled={createTeamMutation.isPending || !teamName.trim() || !teamCode.trim()}>
                    {createTeamMutation.isPending ? 'Creating…' : 'Create team'}
                  </Button>
                </div>
              </form>
            </Card>
          )}
          {unitsQuery.isLoading && <div role="status" className="form-hint">Loading department teams…</div>}
          {unitsQuery.isError && (
            <div role="alert" className="form-error">
              Could not load teams. {errorMessage(unitsQuery.error)}
            </div>
          )}
          {unitsQuery.isSuccess && !orgUnit && (
            <div role="alert" className="form-error">
              This department has no organizational-unit record. Restart the backend to apply its organizational migration.
            </div>
          )}
          {unitsQuery.isSuccess && orgUnit && teams.length === 0 && (
            <Card>
              <div style={{ textAlign: 'center', padding: 'var(--space-5)', color: 'var(--text-secondary)' }}>
                <Layers3 size={24} style={{ marginBottom: 'var(--space-2)' }} />
                <div>No teams in this department yet.</div>
                {canCreateUnits && <p className="form-hint">Create the first team to organize employees into groups.</p>}
              </div>
            </Card>
          )}
          {teams.map((team: OrganizationalUnit) => (
            <Card key={team.id}>
              <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', gap: 'var(--space-3)' }}>
                <div>
                  <strong>{team.name}</strong>
                  <div className="form-hint">{team.code}{team.description ? ` · ${team.description}` : ''}</div>
                </div>
                <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--space-3)' }}>
                  <span className="badge">{team.employee_count ?? 0} employees</span>
                  <Button size="small" variant="outline" onClick={() => setSelectedTeam(team)}>
                    Open team
                  </Button>
                </div>
              </div>
            </Card>
          ))}
        </div>
      ) : section === 'teams' ? (
        <div role="alert" className="form-error">
          You do not have permission to view organizational units. Ask an administrator to enable team access.
        </div>
      ) : section === 'employees' && canViewEmployees ? (
        <DepartmentEmployeesPage departmentId={department.id} />
      ) : null}
        </div>
      </div>
    </div>
  );
};
