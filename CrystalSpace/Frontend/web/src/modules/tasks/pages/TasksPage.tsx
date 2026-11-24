import React, { useMemo, useState } from 'react';
import { useMutation, useQueries, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  AlertCircle,
  BriefcaseBusiness,
  CalendarRange,
  CheckCircle2,
  CircleDashed,
  Filter,
  ListFilter,
  Search,
  UserRound,
  Users,
} from 'lucide-react';
import { employeeApi } from '../../employees/api/employeeApi';
import { queryKeys } from '../../../core/api/queryClient';
import { useAuth } from '../../auth/context/AuthContext';
import { useNotification } from '../../../core/context/NotificationContext';
import { usePermissions } from '../../../core/context/PermissionContext';
import { projectApi, type ProjectTask, type TaskStatus } from '../../projects/api/projectApi';

type TaskView = 'list' | 'cards' | 'kanban' | 'employee-summary' | 'project-summary' | 'standup';

type TaskWithProject = ProjectTask & {
  project_name: string;
  project_status: string;
  phase_name: string;
  progress: number;
  blocked: boolean;
  overdue: boolean;
  assignee_label: string;
  last_updated: string;
};

const VIEW_OPTIONS: Array<{ id: TaskView; label: string }> = [
  { id: 'list', label: 'List view' },
  { id: 'cards', label: 'Card view' },
  { id: 'kanban', label: 'Kanban' },
  { id: 'employee-summary', label: 'Employee summary' },
  { id: 'project-summary', label: 'Project summary' },
  { id: 'standup', label: 'Stand-up view' },
];

const TASK_STATUSES: TaskStatus[] = ['Backlog', 'Todo', 'InProgress', 'Review', 'Done'];

const statusClassMap: Record<string, { background: string; color: string }> = {
  Backlog: { background: 'var(--bg-muted)', color: 'var(--text-secondary)' },
  Todo: { background: 'var(--color-info-bg)', color: 'var(--color-info)' },
  InProgress: { background: 'var(--color-primary-soft)', color: 'var(--color-primary-action)' },
  Review: { background: 'var(--color-warning-bg)', color: 'var(--color-warning)' },
  Done: { background: 'var(--color-success-bg)', color: 'var(--color-success)' },
};

const priorityClassMap: Record<string, { background: string; color: string }> = {
  Low: { background: 'var(--bg-muted)', color: 'var(--text-secondary)' },
  Medium: { background: 'var(--color-info-bg)', color: 'var(--color-info)' },
  High: { background: 'var(--color-warning-bg)', color: 'var(--color-warning)' },
  Urgent: { background: 'var(--color-danger-bg)', color: 'var(--color-danger, #da3a3a)' },
};

const formatDate = (value?: string | null) => {
  if (!value) return '—';
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return '—';
  return date.toLocaleDateString(undefined, { month: 'short', day: 'numeric', year: 'numeric' });
};

const formatHours = (value?: number) => `${Number(value ?? 0).toLocaleString()} hrs`;

const normalizeStatus = (value?: string) => {
  if (!value) return 'Backlog';
  const mapped = value.replace(/\s+/g, '').toLowerCase();
  if (mapped === 'todo' || mapped === 'to-do') return 'Todo';
  if (mapped === 'inprogress' || mapped === 'in-progress') return 'InProgress';
  if (mapped === 'review' || mapped === 'inreview') return 'Review';
  if (mapped === 'done' || mapped === 'completed') return 'Done';
  return 'Backlog';
};

const badgeStyle = (status: string, palette: Record<string, { background: string; color: string }>) => {
  const colors = palette[status] ?? { background: 'var(--bg-muted)', color: 'var(--text-secondary)' };
  return {
    display: 'inline-flex',
    alignItems: 'center',
    borderRadius: '999px',
    padding: '0.25rem 0.6rem',
    fontSize: '0.72rem',
    fontWeight: 600,
    background: colors.background,
    color: colors.color,
    whiteSpace: 'nowrap',
  };
};

export const TasksPage: React.FC = () => {
  const { user } = useAuth();
  const queryClient = useQueryClient();
  const { can } = usePermissions();
  const { success, error } = useNotification();
  const [view, setView] = useState<TaskView>('list');
  const [selectedTask, setSelectedTask] = useState<TaskWithProject | null>(null);
  const [draggedTaskId, setDraggedTaskId] = useState<number | null>(null);
  const [search, setSearch] = useState('');
  const [projectFilter, setProjectFilter] = useState('all');
  const [assigneeFilter, setAssigneeFilter] = useState('all');
  const [statusFilter, setStatusFilter] = useState('all');
  const [priorityFilter, setPriorityFilter] = useState('all');
  const [overdueOnly, setOverdueOnly] = useState(false);
  const [blockedOnly, setBlockedOnly] = useState(false);
  const [unassignedOnly, setUnassignedOnly] = useState(false);
  const [myTasksOnly, setMyTasksOnly] = useState(false);
  const [dueDate, setDueDate] = useState('');

  const projectsQuery = useQuery({
    queryKey: queryKeys.projects.all,
    queryFn: projectApi.list,
  });

  const employeesQuery = useQuery({
    queryKey: ['employees', 'task-filters'],
    queryFn: () => employeeApi.list({ page: 1, page_size: 300 }),
  });

  const projectList = projectsQuery.data ?? [];
  const canUpdateTaskStatus = can('projects', 'update') || can('tasks', 'update');

  const updateTaskStatusMutation = useMutation({
    mutationFn: ({ id, status }: { id: number; status: TaskStatus }) => projectApi.updateTaskStatus(id, status),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: queryKeys.projects.all });
      queryClient.invalidateQueries({ queryKey: ['projects'] });
      success('Task status updated', 'The task status has been recorded successfully.');
    },
    onError: (mutationError: { message?: string }) => {
      error('Unable to update task status', mutationError.message ?? 'Please try again.');
    },
  });

  const projectTaskQueries = useQueries({
    queries: projectList.map((project) => ({
      queryKey: queryKeys.projects.tasks(project.id),
      queryFn: () => projectApi.listTasks(project.id),
      enabled: !!project.id,
    })),
  });

  const allTasks = useMemo<TaskWithProject[]>(() => {
    return projectTaskQueries.flatMap((result, index) => {
      const project = projectList[index];
      const tasks = result.data ?? [];
      return tasks.map((task) => ({
        ...task,
        project_name: project?.name ?? 'Unknown project',
        project_status: project?.status ?? 'Unknown',
        phase_name: task.status ? 'Project workstream' : 'Unassigned phase',
        progress: Math.min(100, Math.max(0, Number(task.actual_hours ?? 0) / Math.max(1, Number(task.estimated_hours ?? 0)) * 100)),
        blocked: normalizeStatus(task.status) === 'Backlog' || task.priority === 'Urgent',
        overdue: !!task.due_date && new Date(task.due_date).getTime() < Date.now() && normalizeStatus(task.status) !== 'Done',
        assignee_label: task.assignee_name || 'Unassigned',
        last_updated: task.due_date ?? new Date().toISOString(),
      }));
    });
  }, [projectList, projectTaskQueries]);

  const projectOptions = useMemo(
    () => projectList.map((project) => ({ value: String(project.id), label: project.name })),
    [projectList]
  );

  const currentUserEmail = user?.email?.toLowerCase();
  const currentUserEmployeeId = useMemo(() => {
    if (!currentUserEmail) return null;
    return employeesQuery.data?.find((employee) => employee.email?.toLowerCase() === currentUserEmail)?.id ?? null;
  }, [currentUserEmail, employeesQuery.data]);

  const filteredTasks = useMemo(() => {
    return allTasks.filter((task) => {
      const matchesSearch =
        !search ||
        task.title.toLowerCase().includes(search.toLowerCase()) ||
        (task.description ?? '').toLowerCase().includes(search.toLowerCase());

      const matchesProject = projectFilter === 'all' || String(task.project_id) === projectFilter;
      const matchesAssignee =
        assigneeFilter === 'all' ||
        (assigneeFilter === 'unassigned' && !task.assignee_name) ||
        (assigneeFilter !== 'unassigned' && task.assignee_name === assigneeFilter);
      const matchesStatus = statusFilter === 'all' || normalizeStatus(task.status) === statusFilter;
      const matchesPriority = priorityFilter === 'all' || task.priority === priorityFilter;
      const matchesDueDate = !dueDate || !task.due_date || task.due_date === dueDate;
      const matchesOverdue = !overdueOnly || task.overdue;
      const matchesBlocked = !blockedOnly || task.blocked;
      const matchesUnassigned = !unassignedOnly || !task.assignee_name;
      const matchesMyTasks = !myTasksOnly || (currentUserEmployeeId != null && task.assigned_to_employee_id === currentUserEmployeeId);

      return (
        matchesSearch &&
        matchesProject &&
        matchesAssignee &&
        matchesStatus &&
        matchesPriority &&
        matchesDueDate &&
        matchesOverdue &&
        matchesBlocked &&
        matchesUnassigned &&
        matchesMyTasks
      );
    });
  }, [allTasks, assigneeFilter, blockedOnly, currentUserEmployeeId, dueDate, myTasksOnly, overdueOnly, priorityFilter, projectFilter, search, statusFilter, unassignedOnly]);

  const summary = useMemo(() => {
    const total = filteredTasks.length;
    const completed = filteredTasks.filter((task) => normalizeStatus(task.status) === 'Done').length;
    const overdue = filteredTasks.filter((task) => task.overdue).length;
    const unassigned = filteredTasks.filter((task) => !task.assignee_name).length;
    return { total, completed, overdue, unassigned };
  }, [filteredTasks]);

  const resetFilters = () => {
    setSearch('');
    setProjectFilter('all');
    setAssigneeFilter('all');
    setStatusFilter('all');
    setPriorityFilter('all');
    setDueDate('');
    setOverdueOnly(false);
    setBlockedOnly(false);
    setUnassignedOnly(false);
    setMyTasksOnly(false);
  };

  const assigneeOptions = useMemo(() => {
    const options = Array.from(new Set(allTasks.map((task) => task.assignee_name).filter(Boolean) as string[]));
    return options.sort();
  }, [allTasks]);

  const renderHeader = () => (
    <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: '1rem' }}>
        <div>
          <h1 className="section-title" style={{ margin: 0 }}>Tasks workspace</h1>
          <p style={{ margin: '0.35rem 0 0', color: 'var(--text-secondary)' }}>
            Centralized view across projects, teams, and priorities.
          </p>
        </div>
        <div style={{ display: 'flex', gap: '0.5rem', flexWrap: 'wrap' }}>
          {VIEW_OPTIONS.map((option) => (
            <button
              key={option.id}
              type="button"
              onClick={() => setView(option.id)}
              style={{
                border: '1px solid var(--border-default)',
                borderRadius: '10px',
                padding: '0.5rem 0.8rem',
                background: view === option.id ? 'var(--sidebar-active-bg)' : 'var(--bg-surface)',
                color: view === option.id ? 'var(--sidebar-active-color)' : 'var(--text-primary)',
                cursor: 'pointer',
                fontWeight: 600,
              }}
            >
              {option.label}
            </button>
          ))}
        </div>
      </div>

      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(170px, 1fr))', gap: '0.75rem' }}>
        {[
          { label: 'Tasks', value: summary.total, icon: ListFilter },
          { label: 'Completed', value: summary.completed, icon: CheckCircle2 },
          { label: 'Overdue', value: summary.overdue, icon: AlertCircle },
          { label: 'Unassigned', value: summary.unassigned, icon: Users },
        ].map(({ label, value, icon: Icon }) => (
          <div key={label} className="card" style={{ padding: '0.9rem 1rem' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', color: 'var(--text-secondary)' }}>
              <span className="form-hint">{label}</span>
              <Icon size={16} color="var(--text-tertiary)" />
            </div>
            <strong style={{ display: 'block', marginTop: '0.4rem', fontSize: '1.45rem' }}>{value}</strong>
          </div>
        ))}
      </div>
    </div>
  );

  const renderFilters = () => (
    <div className="card" style={{ padding: '1rem' }}>
      <div style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', marginBottom: '0.9rem' }}>
        <Filter size={16} color="var(--text-secondary)" />
        <strong>Filters</strong>
      </div>

      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(180px, 1fr))', gap: '0.85rem' }}>
        <label style={{ display: 'flex', flexDirection: 'column', gap: '0.35rem' }}>
          <span className="form-hint">Search</span>
          <div style={{ position: 'relative' }}>
            <Search size={15} style={{ position: 'absolute', left: '0.7rem', top: '50%', transform: 'translateY(-50%)', color: 'var(--text-tertiary)' }} />
            <input
              value={search}
              onChange={(event) => setSearch(event.target.value)}
              placeholder="Search title or description"
              className="form-control"
              style={{ paddingLeft: '2.2rem' }}
            />
          </div>
        </label>

        <label style={{ display: 'flex', flexDirection: 'column', gap: '0.35rem' }}>
          <span className="form-hint">Project</span>
          <select className="form-control" value={projectFilter} onChange={(event) => setProjectFilter(event.target.value)}>
            <option value="all">All projects</option>
            {projectOptions.map((project) => (
              <option key={project.value} value={project.value}>{project.label}</option>
            ))}
          </select>
        </label>

        <label style={{ display: 'flex', flexDirection: 'column', gap: '0.35rem' }}>
          <span className="form-hint">Assignee</span>
          <select className="form-control" value={assigneeFilter} onChange={(event) => setAssigneeFilter(event.target.value)}>
            <option value="all">All assignees</option>
            <option value="unassigned">Unassigned</option>
            {assigneeOptions.map((name) => (
              <option key={name} value={name}>{name}</option>
            ))}
          </select>
        </label>

        <label style={{ display: 'flex', flexDirection: 'column', gap: '0.35rem' }}>
          <span className="form-hint">Status</span>
          <select className="form-control" value={statusFilter} onChange={(event) => setStatusFilter(event.target.value)}>
            <option value="all">All statuses</option>
            {TASK_STATUSES.map((status) => (
              <option key={status} value={status}>{status}</option>
            ))}
          </select>
        </label>

        <label style={{ display: 'flex', flexDirection: 'column', gap: '0.35rem' }}>
          <span className="form-hint">Priority</span>
          <select className="form-control" value={priorityFilter} onChange={(event) => setPriorityFilter(event.target.value)}>
            <option value="all">All priorities</option>
            {['Low', 'Medium', 'High', 'Urgent'].map((priority) => (
              <option key={priority} value={priority}>{priority}</option>
            ))}
          </select>
        </label>

        <label style={{ display: 'flex', flexDirection: 'column', gap: '0.35rem' }}>
          <span className="form-hint">Due date</span>
          <input className="form-control" type="date" value={dueDate} onChange={(event) => setDueDate(event.target.value)} />
        </label>
      </div>

      <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.75rem', marginTop: '0.85rem' }}>
        {[
          { label: 'Overdue', checked: overdueOnly, setter: setOverdueOnly },
          { label: 'Blocked', checked: blockedOnly, setter: setBlockedOnly },
          { label: 'Unassigned', checked: unassignedOnly, setter: setUnassignedOnly },
          { label: 'My tasks', checked: myTasksOnly, setter: setMyTasksOnly },
        ].map(({ label, checked, setter }) => (
          <label
            key={label}
            style={{
              display: 'inline-flex',
              alignItems: 'center',
              gap: '0.45rem',
              padding: '0.45rem 0.65rem',
              border: '1px solid var(--border-default)',
              borderRadius: '999px',
              background: checked ? 'var(--sidebar-active-bg)' : 'var(--bg-surface)',
              color: checked ? 'var(--sidebar-active-color)' : 'var(--text-secondary)',
              fontSize: '0.78rem',
            }}
          >
            <input type="checkbox" checked={checked} onChange={() => setter((value) => !value)} />
            {label}
          </label>
        ))}

        <button type="button" className="btn btn-ghost btn-sm" onClick={resetFilters}>
          Reset filters
        </button>
      </div>
    </div>
  );

  const renderTaskDetailDrawer = () => {
    if (!selectedTask) return null;

    return (
      <div
        role="dialog"
        aria-modal="true"
        style={{
          position: 'fixed',
          inset: 0,
          background: 'rgba(15, 23, 42, 0.45)',
          display: 'flex',
          justifyContent: 'flex-end',
          zIndex: 30,
        }}
        onClick={() => setSelectedTask(null)}
      >
        <div
          className="card"
          style={{
            width: 'min(480px, 92vw)',
            height: '100%',
            borderRadius: '0',
            padding: '1.2rem',
            overflowY: 'auto',
            boxShadow: 'var(--shadow-lg)',
          }}
          onClick={(event) => event.stopPropagation()}
        >
          <div style={{ display: 'flex', justifyContent: 'space-between', gap: '0.8rem', alignItems: 'center' }}>
            <div>
              <div className="form-hint">Task #{selectedTask.id}</div>
              <h2 style={{ margin: '0.35rem 0 0', fontSize: '1.35rem' }}>{selectedTask.title}</h2>
            </div>
            <button type="button" className="btn btn-ghost btn-sm" onClick={() => setSelectedTask(null)}>Close</button>
          </div>

          <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.5rem', marginTop: '1rem' }}>
            <span style={badgeStyle(normalizeStatus(selectedTask.status), statusClassMap)}>{normalizeStatus(selectedTask.status)}</span>
            <span style={badgeStyle(selectedTask.priority, priorityClassMap)}>{selectedTask.priority}</span>
            {selectedTask.overdue && <span style={{ ...badgeStyle('Urgent', priorityClassMap), background: 'var(--color-danger-bg)', color: 'var(--color-danger)' }}>Overdue</span>}
            {selectedTask.blocked && <span style={{ ...badgeStyle('High', priorityClassMap), background: 'var(--color-warning-bg)', color: 'var(--color-warning)' }}>Blocked</span>}
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(2, minmax(0, 1fr))', gap: '0.9rem', marginTop: '1.2rem' }}>
            <div className="card" style={{ padding: '0.9rem' }}>
              <div className="form-hint">Project</div>
              <div style={{ marginTop: '0.35rem', fontWeight: 600 }}>{selectedTask.project_name}</div>
            </div>
            <div className="card" style={{ padding: '0.9rem' }}>
              <div className="form-hint">Assignee</div>
              <div style={{ marginTop: '0.35rem', fontWeight: 600 }}>{selectedTask.assignee_label}</div>
            </div>
            <div className="card" style={{ padding: '0.9rem' }}>
              <div className="form-hint">Estimated</div>
              <div style={{ marginTop: '0.35rem', fontWeight: 600 }}>{formatHours(selectedTask.estimated_hours)}</div>
            </div>
            <div className="card" style={{ padding: '0.9rem' }}>
              <div className="form-hint">Consumed</div>
              <div style={{ marginTop: '0.35rem', fontWeight: 600 }}>{formatHours(selectedTask.actual_hours)}</div>
            </div>
            <div className="card" style={{ padding: '0.9rem' }}>
              <div className="form-hint">Due date</div>
              <div style={{ marginTop: '0.35rem', fontWeight: 600 }}>{formatDate(selectedTask.due_date)}</div>
            </div>
            <div className="card" style={{ padding: '0.9rem' }}>
              <div className="form-hint">Phase</div>
              <div style={{ marginTop: '0.35rem', fontWeight: 600 }}>{selectedTask.phase_name}</div>
            </div>
          </div>

          <div className="card" style={{ padding: '0.9rem', marginTop: '1rem' }}>
            <div className="form-hint">Description</div>
            <p style={{ margin: '0.5rem 0 0', color: 'var(--text-secondary)' }}>
              {selectedTask.description || 'No task description provided yet.'}
            </p>
          </div>
        </div>
      </div>
    );
  };

  const renderListView = () => (
    <div className="card" style={{ overflowX: 'auto' }}>
      <table style={{ width: '100%', borderCollapse: 'collapse', minWidth: '980px' }}>
        <thead>
          <tr style={{ textAlign: 'left', color: 'var(--text-secondary)', fontSize: '0.8rem' }}>
            {['Task', 'Project', 'Assignee', 'Priority', 'Status', 'Estimate', 'Consumed', 'Due', 'Progress'].map((col) => (
              <th key={col} style={{ padding: '0.8rem 0.6rem', borderBottom: '1px solid var(--border-default)', fontWeight: 600 }}>
                {col}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {filteredTasks.map((task) => (
            <tr key={task.id} style={{ borderBottom: '1px solid var(--border-default)', cursor: 'pointer' }} onClick={() => setSelectedTask(task)}>
              <td style={{ padding: '0.9rem 0.6rem' }}>
                <div style={{ fontWeight: 600 }}>{task.title}</div>
                <div className="form-hint" style={{ marginTop: '0.2rem' }}>{task.id}</div>
              </td>
              <td style={{ padding: '0.9rem 0.6rem' }}>
                <div style={{ fontWeight: 500 }}>{task.project_name}</div>
                <div className="form-hint" style={{ marginTop: '0.2rem' }}>{task.project_status}</div>
              </td>
              <td style={{ padding: '0.9rem 0.6rem' }}>
                <div style={{ display: 'flex', alignItems: 'center', gap: '0.4rem' }}>
                  <UserRound size={14} color="var(--text-tertiary)" />
                  {task.assignee_label}
                </div>
              </td>
              <td style={{ padding: '0.9rem 0.6rem' }}>
                <span style={badgeStyle(task.priority, priorityClassMap)}>{task.priority}</span>
              </td>
              <td style={{ padding: '0.9rem 0.6rem' }}>
                <span style={badgeStyle(normalizeStatus(task.status), statusClassMap)}>{normalizeStatus(task.status)}</span>
              </td>
              <td style={{ padding: '0.9rem 0.6rem' }}>{formatHours(task.estimated_hours)}</td>
              <td style={{ padding: '0.9rem 0.6rem' }}>{formatHours(task.actual_hours)}</td>
              <td style={{ padding: '0.9rem 0.6rem' }}>{formatDate(task.due_date)}</td>
              <td style={{ padding: '0.9rem 0.6rem' }}>
                <div style={{ minWidth: '110px' }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '0.3rem', fontSize: '0.75rem', color: 'var(--text-secondary)' }}>
                    <span>{Math.round(task.progress)}%</span>
                    <span>{task.overdue ? 'Late' : 'On track'}</span>
                  </div>
                  <div style={{ height: '6px', background: 'var(--bg-muted)', borderRadius: '999px', overflow: 'hidden' }}>
                    <div style={{ height: '100%', width: `${task.progress}%`, background: task.overdue ? 'var(--color-danger)' : 'var(--color-primary-action)', borderRadius: '999px' }} />
                  </div>
                </div>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
      {filteredTasks.length === 0 && (
        <div style={{ padding: '2rem 1rem', textAlign: 'center', color: 'var(--text-secondary)' }}>
          <CircleDashed size={28} style={{ marginBottom: '0.5rem' }} />
          No tasks match the current filters.
        </div>
      )}
    </div>
  );

  const renderCardView = () => (
    <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(260px, 1fr))', gap: '1rem' }}>
      {filteredTasks.map((task) => (
        <div key={task.id} className="card" style={{ padding: '1rem', display: 'grid', gap: '0.75rem', cursor: 'pointer' }} onClick={() => setSelectedTask(task)}>
          <div style={{ display: 'flex', justifyContent: 'space-between', gap: '0.75rem', alignItems: 'flex-start' }}>
            <div>
              <div style={{ fontWeight: 700 }}>{task.title}</div>
              <div className="form-hint" style={{ marginTop: '0.2rem' }}>{task.project_name}</div>
            </div>
            <span style={badgeStyle(normalizeStatus(task.status), statusClassMap)}>{normalizeStatus(task.status)}</span>
          </div>

          <div style={{ display: 'flex', justifyContent: 'space-between', gap: '0.4rem', color: 'var(--text-secondary)', fontSize: '0.8rem' }}>
            <span>Priority</span>
            <span style={badgeStyle(task.priority, priorityClassMap)}>{task.priority}</span>
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(2, minmax(0, 1fr))', gap: '0.6rem', fontSize: '0.8rem', color: 'var(--text-secondary)' }}>
            <div>
              <div className="form-hint">Assignee</div>
              <div style={{ color: 'var(--text-primary)', marginTop: '0.2rem' }}>{task.assignee_label}</div>
            </div>
            <div>
              <div className="form-hint">Due</div>
              <div style={{ color: 'var(--text-primary)', marginTop: '0.2rem' }}>{formatDate(task.due_date)}</div>
            </div>
            <div>
              <div className="form-hint">Estimate</div>
              <div style={{ color: 'var(--text-primary)', marginTop: '0.2rem' }}>{formatHours(task.estimated_hours)}</div>
            </div>
            <div>
              <div className="form-hint">Consumed</div>
              <div style={{ color: 'var(--text-primary)', marginTop: '0.2rem' }}>{formatHours(task.actual_hours)}</div>
            </div>
          </div>

          <div>
            <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '0.75rem', color: 'var(--text-secondary)', marginBottom: '0.35rem' }}>
              <span>Progress</span>
              <span>{Math.round(task.progress)}%</span>
            </div>
            <div style={{ height: '6px', borderRadius: '999px', background: 'var(--bg-muted)', overflow: 'hidden' }}>
              <div style={{ width: `${task.progress}%`, height: '100%', background: task.overdue ? 'var(--color-danger)' : 'var(--color-primary-action)', borderRadius: '999px' }} />
            </div>
          </div>

          {(task.overdue || task.blocked) && (
            <div style={{ display: 'flex', alignItems: 'center', gap: '0.4rem', color: task.overdue ? 'var(--color-danger)' : 'var(--color-warning)', fontSize: '0.75rem' }}>
              {task.overdue ? <CalendarRange size={14} /> : <AlertCircle size={14} />}
              {task.overdue ? 'Overdue' : 'Blocked'}
            </div>
          )}
        </div>
      ))}
      {filteredTasks.length === 0 && (
        <div className="card" style={{ padding: '2rem', textAlign: 'center', color: 'var(--text-secondary)', gridColumn: '1 / -1' }}>
          <BriefcaseBusiness size={28} style={{ marginBottom: '0.5rem' }} />
          No tasks match the current filters.
        </div>
      )}
    </div>
  );

  const renderKanbanView = () => (
    <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: '1rem' }}>
      {TASK_STATUSES.map((status) => {
        const statusTasks = filteredTasks.filter((task) => normalizeStatus(task.status) === status);
        return (
          <div
            key={status}
            className="card"
            style={{ padding: '0.8rem', minHeight: '260px' }}
            onDragOver={(event) => {
              if (canUpdateTaskStatus) {
                event.preventDefault();
              }
            }}
            onDrop={() => {
              if (draggedTaskId && canUpdateTaskStatus) {
                updateTaskStatusMutation.mutate({ id: draggedTaskId, status });
                setDraggedTaskId(null);
              }
            }}
          >
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '0.9rem' }}>
              <strong>{status}</strong>
              <span className="form-hint">{statusTasks.length}</span>
            </div>
            <div style={{ display: 'grid', gap: '0.75rem' }}>
              {statusTasks.length === 0 ? (
                <div style={{ border: '1px dashed var(--border-default)', borderRadius: '12px', padding: '1rem', textAlign: 'center', color: 'var(--text-secondary)' }}>
                  No tasks
                </div>
              ) : (
                statusTasks.map((task) => (
                  <div
                    key={task.id}
                    draggable={canUpdateTaskStatus}
                    style={{ border: '1px solid var(--border-default)', borderRadius: '12px', padding: '0.8rem', background: 'var(--bg-surface-soft)', cursor: 'pointer' }}
                    onClick={() => setSelectedTask(task)}
                    onDragStart={() => setDraggedTaskId(task.id)}
                    onDragEnd={() => setDraggedTaskId(null)}
                  >
                    <div style={{ display: 'flex', justifyContent: 'space-between', gap: '0.35rem', alignItems: 'flex-start' }}>
                      <strong style={{ fontSize: '0.9rem' }}>{task.title}</strong>
                      <span style={badgeStyle(task.priority, priorityClassMap)}>{task.priority}</span>
                    </div>
                    <div className="form-hint" style={{ marginTop: '0.45rem' }}>{task.project_name}</div>
                    <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginTop: '0.8rem', color: 'var(--text-secondary)', fontSize: '0.76rem' }}>
                      <span>{task.assignee_label}</span>
                      <span>{formatDate(task.due_date)}</span>
                    </div>
                  </div>
                ))
              )}
            </div>
          </div>
        );
      })}
    </div>
  );

  const renderEmployeeSummaryView = () => {
    const grouped = Array.from(
      filteredTasks.reduce((acc, task) => {
        const key = task.assignee_label || 'Unassigned';
        const existing = acc.get(key) ?? [];
        existing.push(task);
        acc.set(key, existing);
        return acc;
      }, new Map<string, TaskWithProject[]>())
    ).sort(([first], [second]) => first.localeCompare(second));

    return (
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(240px, 1fr))', gap: '1rem' }}>
        {grouped.map(([employee, tasks]) => {
          const done = tasks.filter((task) => normalizeStatus(task.status) === 'Done').length;
          const overdue = tasks.filter((task) => task.overdue).length;
          const blocked = tasks.filter((task) => task.blocked).length;
          return (
            <div key={employee} className="card" style={{ padding: '1rem' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '0.8rem' }}>
                <div>
                  <div style={{ fontWeight: 700 }}>{employee}</div>
                  <div className="form-hint">{tasks.length} tasks</div>
                </div>
                <Users size={18} color="var(--text-tertiary)" />
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, minmax(0, 1fr))', gap: '0.7rem', marginTop: '1rem' }}>
                <div className="card" style={{ padding: '0.6rem', textAlign: 'center' }}><div className="form-hint">Done</div><strong>{done}</strong></div>
                <div className="card" style={{ padding: '0.6rem', textAlign: 'center' }}><div className="form-hint">Overdue</div><strong>{overdue}</strong></div>
                <div className="card" style={{ padding: '0.6rem', textAlign: 'center' }}><div className="form-hint">Blocked</div><strong>{blocked}</strong></div>
              </div>
              <div style={{ marginTop: '1rem', display: 'grid', gap: '0.5rem' }}>
                {tasks.slice(0, 4).map((task) => (
                  <button key={task.id} type="button" onClick={() => setSelectedTask(task)} style={{ textAlign: 'left', border: '1px solid var(--border-default)', borderRadius: '10px', padding: '0.6rem 0.7rem', background: 'transparent', color: 'var(--text-primary)', cursor: 'pointer' }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', gap: '0.5rem' }}>
                      <strong style={{ fontSize: '0.82rem' }}>{task.title}</strong>
                      <span style={badgeStyle(normalizeStatus(task.status), statusClassMap)}>{normalizeStatus(task.status)}</span>
                    </div>
                    <div className="form-hint" style={{ marginTop: '0.25rem' }}>{task.project_name}</div>
                  </button>
                ))}
              </div>
            </div>
          );
        })}
      </div>
    );
  };

  const renderProjectSummaryView = () => {
    const grouped = Array.from(
      filteredTasks.reduce((acc, task) => {
        const existing = acc.get(task.project_name) ?? [];
        existing.push(task);
        acc.set(task.project_name, existing);
        return acc;
      }, new Map<string, TaskWithProject[]>())
    ).sort(([first], [second]) => first.localeCompare(second));

    return (
      <div style={{ display: 'grid', gap: '1rem' }}>
        {grouped.map(([project, tasks]) => {
          const done = tasks.filter((task) => normalizeStatus(task.status) === 'Done').length;
          const overdue = tasks.filter((task) => task.overdue).length;
          const progress = tasks.length ? Math.round((done / tasks.length) * 100) : 0;
          return (
            <div key={project} className="card" style={{ padding: '1rem' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '0.8rem', flexWrap: 'wrap' }}>
                <div>
                  <div style={{ fontWeight: 700 }}>{project}</div>
                  <div className="form-hint">{tasks.length} tasks</div>
                </div>
                <div style={{ display: 'flex', gap: '0.5rem', flexWrap: 'wrap' }}>
                  <span style={badgeStyle('Done', statusClassMap)}>{done} done</span>
                  <span style={badgeStyle('Review', statusClassMap)}>{overdue} overdue</span>
                </div>
              </div>
              <div style={{ marginTop: '0.9rem' }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '0.75rem', color: 'var(--text-secondary)', marginBottom: '0.35rem' }}>
                  <span>Completion</span>
                  <span>{progress}%</span>
                </div>
                <div style={{ height: '8px', borderRadius: '999px', background: 'var(--bg-muted)', overflow: 'hidden' }}>
                  <div style={{ width: `${progress}%`, height: '100%', background: 'var(--color-success)' }} />
                </div>
              </div>
            </div>
          );
        })}
      </div>
    );
  };

  const renderStandUpView = () => {
    const grouped = Array.from(
      filteredTasks.reduce((acc, task) => {
        const key = task.assignee_label || 'Unassigned';
        const existing = acc.get(key) ?? [];
        existing.push(task);
        acc.set(key, existing);
        return acc;
      }, new Map<string, TaskWithProject[]>())
    ).sort(([first], [second]) => first.localeCompare(second));

    return (
      <div style={{ display: 'grid', gap: '1rem' }}>
        {grouped.map(([employee, tasks]) => (
          <div key={employee} className="card" style={{ padding: '1rem' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '0.8rem', flexWrap: 'wrap' }}>
              <div>
                <strong>{employee}</strong>
                <div className="form-hint">Stand-up summary</div>
              </div>
              <span style={badgeStyle('Todo', statusClassMap)}>{tasks.length} updates</span>
            </div>
            <div style={{ marginTop: '0.8rem', display: 'grid', gap: '0.55rem' }}>
              {tasks.slice(0, 5).map((task) => (
                <div key={task.id} style={{ border: '1px solid var(--border-default)', borderRadius: '10px', padding: '0.7rem', display: 'flex', justifyContent: 'space-between', gap: '0.8rem', flexWrap: 'wrap' }}>
                  <div>
                    <strong style={{ fontSize: '0.85rem' }}>{task.title}</strong>
                    <div className="form-hint" style={{ marginTop: '0.2rem' }}>{task.project_name}</div>
                  </div>
                  <div style={{ display: 'flex', gap: '0.4rem', alignItems: 'center', flexWrap: 'wrap' }}>
                    <span style={badgeStyle(normalizeStatus(task.status), statusClassMap)}>{normalizeStatus(task.status)}</span>
                    {task.overdue && <span style={{ ...badgeStyle('Urgent', priorityClassMap), background: 'var(--color-danger-bg)', color: 'var(--color-danger)' }}>Late</span>}
                    {task.blocked && <span style={{ ...badgeStyle('High', priorityClassMap), background: 'var(--color-warning-bg)', color: 'var(--color-warning)' }}>Blocked</span>}
                  </div>
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>
    );
  };

  if (projectsQuery.isLoading || employeesQuery.isLoading) {
    return <div className="card" style={{ padding: '2rem', textAlign: 'center', color: 'var(--text-secondary)' }}>Loading tasks…</div>;
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: '1.25rem' }}>
      {renderHeader()}
      {renderFilters()}

      {view === 'list' && renderListView()}
      {view === 'cards' && renderCardView()}
      {view === 'kanban' && renderKanbanView()}
      {view === 'employee-summary' && renderEmployeeSummaryView()}
      {view === 'project-summary' && renderProjectSummaryView()}
      {view === 'standup' && renderStandUpView()}
      {renderTaskDetailDrawer()}
    </div>
  );
};

export default TasksPage;
