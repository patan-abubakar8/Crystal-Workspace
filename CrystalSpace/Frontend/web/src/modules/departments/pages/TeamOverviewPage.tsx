import React, { useMemo, useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { ArrowLeft, UsersRound } from 'lucide-react';
import { queryKeys } from '../../../core/api/queryClient';
import { Button, Card } from '../../../core/ui';
import { useNotification } from '../../../core/context/NotificationContext';
import { usePermissions } from '../../../core/context/PermissionContext';
import { employeeApi } from '../../employees/api/employeeApi';
import {
  employeeAssignmentsApi,
  leadershipAssignmentsApi,
  organizationalUnitsApi,
} from '../../organizational/api/organizationalUnitsApi';
import type {
  DepartmentHierarchy as OrganizationalUnit,
  EmployeeOrganizationalAssignment,
} from '../../organizational/api/organizationalUnitsApi';

interface TeamOverviewPageProps {
  departmentId: number;
  departmentName: string;
  team: OrganizationalUnit;
  onBack: () => void;
}

const EMPTY_ASSIGNMENTS: EmployeeOrganizationalAssignment[] = [];

const errorMessage = (cause: unknown) =>
  cause instanceof Error ? cause.message : 'Something went wrong. Please try again.';

export const TeamOverviewPage: React.FC<TeamOverviewPageProps> = ({
  departmentId,
  departmentName,
  team,
  onBack,
}) => {
  const [assignmentType, setAssignmentType] = useState<'primary' | 'secondary'>('secondary');
  const [employeeId, setEmployeeId] = useState('');
  const [notes, setNotes] = useState('');
  const [search, setSearch] = useState('');
  const { can } = usePermissions();
  const { success, error } = useNotification();
  const queryClient = useQueryClient();
  const canViewEmployees = can('employees', 'view');
  const canViewAssignments = can('organizational_assignments', 'view');
  const canAddEmployees = canViewEmployees && canViewAssignments && can('organizational_assignments', 'create');
  const canRemoveEmployees = canViewAssignments && can('organizational_assignments', 'delete');
  const canManageTeamLead = canViewEmployees && canViewAssignments && can('organizational_assignments', 'update');

  const membersQuery = useQuery({
    queryKey: queryKeys.organizationalUnits.members(team.id),
    queryFn: () => organizationalUnitsApi.getEmployees(team.id),
    enabled: canViewEmployees && canViewAssignments,
  });
  const employeesQuery = useQuery({
    queryKey: queryKeys.employees.list({
      department_id: departmentId,
      status: 'Active',
      scope: 'team-member-options',
    }),
    queryFn: () => employeeApi.listPaged({
      department_id: departmentId,
      status: 'Active',
      page_size: 200,
    }),
    enabled: canAddEmployees || canManageTeamLead,
  });
  const leadershipQuery = useQuery({
    queryKey: ['organizational-units', team.id, 'leadership'],
    queryFn: () => leadershipAssignmentsApi.getLeadership(team.id),
    enabled: canManageTeamLead || canViewAssignments,
  });

  const members = membersQuery.data ?? EMPTY_ASSIGNMENTS;
  const assignedEmployeeIds = useMemo(
    () => new Set(members.map((member) => member.employee_id)),
    [members]
  );
  const availableEmployees = (employeesQuery.data?.items ?? []).filter(
    (employee) => !assignedEmployeeIds.has(employee.id)
  );
  const visibleMembers = members.filter((member) =>
    `${member.employee_name} ${member.employee_email}`.toLowerCase().includes(search.trim().toLowerCase())
  );
  const teamLead = leadershipQuery.data?.find((leader) => leader.leadership_type === 'team_lead');

  const refreshTeamData = () => {
    queryClient.invalidateQueries({ queryKey: queryKeys.organizationalUnits.members(team.id) });
    queryClient.invalidateQueries({ queryKey: queryKeys.organizationalUnits.all });
    queryClient.invalidateQueries({ queryKey: queryKeys.organizationalUnits.hierarchy });
    queryClient.invalidateQueries({ queryKey: ['departments', 'detail', departmentId] });
  };

  const addEmployeeMutation = useMutation({
    mutationFn: () => employeeAssignmentsApi.assignEmployee({
      employee_id: Number(employeeId),
      organizational_unit_id: team.id,
      assignment_type: assignmentType,
      notes: notes.trim() || undefined,
    }),
    onSuccess: () => {
      refreshTeamData();
      setEmployeeId('');
      setNotes('');
      success('Employee added to team', 'The team membership has been saved.');
    },
    onError: (cause) => error('Could not add employee', errorMessage(cause)),
  });
  const removeEmployeeMutation = useMutation({
    mutationFn: (assignmentId: number) => employeeAssignmentsApi.removeAssignment(assignmentId),
    onSuccess: () => {
      refreshTeamData();
      success('Employee removed from team', 'The team assignment has ended.');
    },
    onError: (cause) => error('Could not remove employee', errorMessage(cause)),
  });
  const assignTeamLeadMutation = useMutation({
    mutationFn: (nextEmployeeId: number) => leadershipAssignmentsApi.assignTeamLead(team.id, {
      employee_id: nextEmployeeId,
      leadership_type: 'team_lead',
    }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['organizational-units', team.id, 'leadership'] });
      queryClient.invalidateQueries({ queryKey: queryKeys.organizationalUnits.all });
      success('Team lead updated', 'The team leadership assignment has been saved.');
    },
    onError: (cause) => error('Could not update team lead', errorMessage(cause)),
  });

  return (
    <div style={{ display: 'grid', gap: 'var(--space-5)' }}>
      <header style={{ display: 'grid', gap: 'var(--space-4)' }}>
        <Button variant="outline" size="small" onClick={onBack} style={{ justifySelf: 'start' }}>
          <ArrowLeft size={15} /> Back to {departmentName} teams
        </Button>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', gap: 'var(--space-4)', flexWrap: 'wrap' }}>
          <div>
            <p className="form-hint">{departmentName} / Team overview</p>
            <h1 className="page-title">{team.name}</h1>
            <p className="page-subtitle">{team.code}{team.description ? ` · ${team.description}` : ''}</p>
          </div>
          <span className="badge badge-primary">{team.status}</span>
        </div>
      </header>

      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(190px, 1fr))', gap: 'var(--space-4)' }}>
        <Card>
          <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--space-3)' }}>
            <UsersRound size={20} color="var(--color-primary-action)" />
            <div>
              <div className="form-hint">Team members</div>
              <strong style={{ fontSize: '1.35rem' }}>{membersQuery.isSuccess ? members.length : team.employee_count ?? '—'}</strong>
            </div>
          </div>
        </Card>
        <Card>
          <div>
            <div className="form-hint">Team lead</div>
            <strong>
              {leadershipQuery.isLoading
                ? 'Loading…'
                : leadershipQuery.isError
                  ? 'Unavailable'
                  : teamLead?.employee_name ?? 'Not assigned'}
            </strong>
            {leadershipQuery.isError && (
              <div role="alert" className="form-error">Could not load team leadership. {errorMessage(leadershipQuery.error)}</div>
            )}
          </div>
        </Card>
        <Card>
          <div>
            <div className="form-hint">Department</div>
            <strong>{departmentName}</strong>
          </div>
        </Card>
      </div>

      {canManageTeamLead && (
        <Card>
          <h2 className="section-title">Team leadership</h2>
          <div className="form-group">
            <label className="form-label" htmlFor="team-lead-select">Team lead</label>
            <select
              id="team-lead-select"
              className="form-control"
              value={teamLead?.employee_id ?? ''}
              onChange={(event) => {
                if (event.target.value) assignTeamLeadMutation.mutate(Number(event.target.value));
              }}
              disabled={employeesQuery.isLoading || assignTeamLeadMutation.isPending}
            >
              <option value="">Select an active employee</option>
              {(employeesQuery.data?.items ?? []).map((employee) => (
                <option key={employee.id} value={employee.id}>
                  {employee.first_name} {employee.last_name} · {employee.employee_code}
                </option>
              ))}
            </select>
            {assignTeamLeadMutation.isPending && <span className="form-hint">Saving team lead…</span>}
            {assignTeamLeadMutation.isError && (
              <span role="alert" className="form-error">{errorMessage(assignTeamLeadMutation.error)}</span>
            )}
          </div>
        </Card>
      )}

      <Card>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 'var(--space-3)', flexWrap: 'wrap' }}>
          <div>
            <h2 className="section-title">Team employees</h2>
            <p className="form-hint">Current employee assignments to this team.</p>
          </div>
          {canViewEmployees && canViewAssignments && (
            <input
              className="form-control"
              type="search"
              aria-label="Search team employees"
              placeholder="Search employees"
              value={search}
              onChange={(event) => setSearch(event.target.value)}
              style={{ maxWidth: 280 }}
            />
          )}
        </div>

        {canAddEmployees && (
          <form
            onSubmit={(event) => {
              event.preventDefault();
              if (employeeId) addEmployeeMutation.mutate();
            }}
            style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(190px, 1fr))', gap: 'var(--space-3)', alignItems: 'end', margin: 'var(--space-4) 0' }}
          >
            <div className="form-group">
              <label className="form-label" htmlFor="team-employee-select">Add an employee</label>
              <select
                id="team-employee-select"
                className="form-control"
                value={employeeId}
                onChange={(event) => setEmployeeId(event.target.value)}
                disabled={employeesQuery.isLoading || membersQuery.isLoading || membersQuery.isError || availableEmployees.length === 0}
                required
              >
                <option value="">Choose an active department employee</option>
                {availableEmployees.map((employee) => (
                  <option key={employee.id} value={employee.id}>
                    {employee.first_name} {employee.last_name} · {employee.employee_code}
                  </option>
                ))}
              </select>
            </div>
            <div className="form-group">
              <label className="form-label" htmlFor="team-assignment-type">Assignment</label>
              <select
                id="team-assignment-type"
                className="form-control"
                value={assignmentType}
                onChange={(event) => setAssignmentType(event.target.value as 'primary' | 'secondary')}
              >
                <option value="secondary">Additional team (secondary)</option>
                <option value="primary">Primary team</option>
              </select>
              <span className="form-hint">
                Secondary keeps the employee’s current primary team. Primary replaces their current primary team assignment.
              </span>
            </div>
            <div className="form-group">
              <label className="form-label" htmlFor="team-assignment-notes">Notes (optional)</label>
              <input
                id="team-assignment-notes"
                className="form-control"
                value={notes}
                onChange={(event) => setNotes(event.target.value)}
                maxLength={500}
              />
            </div>
            <Button
              type="submit"
              disabled={!employeeId || addEmployeeMutation.isPending || employeesQuery.isError || membersQuery.isLoading || membersQuery.isError}
            >
              {addEmployeeMutation.isPending ? 'Adding…' : 'Add to team'}
            </Button>
          </form>
        )}
        {employeesQuery.isError && canAddEmployees && (
          <div role="alert" className="form-error">Could not load eligible employees. {errorMessage(employeesQuery.error)}</div>
        )}
        {employeesQuery.isSuccess && membersQuery.isSuccess && canAddEmployees && availableEmployees.length === 0 && (
          <p className="form-hint">All active employees in this department are already assigned to this team.</p>
        )}

        {!canViewEmployees && (
          <div role="alert" className="form-error">You do not have permission to view employee information.</div>
        )}
        {canViewEmployees && !canViewAssignments && (
          <div role="alert" className="form-error">You do not have permission to view team assignments.</div>
        )}
        {membersQuery.isLoading && <div role="status" className="form-hint">Loading team employees…</div>}
        {membersQuery.isError && (
          <div role="alert" className="form-error">Could not load team employees. {errorMessage(membersQuery.error)}</div>
        )}
        {membersQuery.isSuccess && visibleMembers.length === 0 && (
          <p className="form-hint">{members.length ? 'No employees match your search.' : 'No employees have been assigned to this team yet.'}</p>
        )}
        {visibleMembers.length > 0 && (
          <div style={{ display: 'grid', gap: 'var(--space-2)', marginTop: 'var(--space-3)' }}>
            {visibleMembers.map((member: EmployeeOrganizationalAssignment) => (
              <div
                key={member.id}
                style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 'var(--space-3)', borderTop: '1px solid var(--border-subtle)', padding: 'var(--space-3) 0' }}
              >
                <div>
                  <strong>{member.employee_name}</strong>
                  <div className="form-hint">{member.employee_email} · {member.employee_status}</div>
                </div>
                <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--space-3)' }}>
                  <span className="badge">{member.assignment_type}</span>
                  {canRemoveEmployees && (
                    <Button
                      size="small"
                      variant="outline"
                      disabled={removeEmployeeMutation.isPending}
                      onClick={() => {
                        if (window.confirm(`Remove ${member.employee_name} from ${team.name}?`)) {
                          removeEmployeeMutation.mutate(member.id);
                        }
                      }}
                    >
                      Remove
                    </Button>
                  )}
                </div>
              </div>
            ))}
          </div>
        )}
      </Card>
    </div>
  );
};
