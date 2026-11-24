import React, { useMemo, useState } from 'react';
import { useMutation, useQuery, useQueryClient, type UseQueryResult } from '@tanstack/react-query';
import {
  ArrowLeft,
  BriefcaseBusiness,
  ChevronDown,
  ChevronRight,
  CircleAlert,
  Clock3,
  FileText,
  FolderKanban,
  LayoutGrid,
  List,
  ListTodo,
  Plus,
  Users,
} from 'lucide-react';
import { Badge, BodyText, Button as DsButton, Caption, Card as DsCard, DropdownMenu, Heading, SearchField, Select, Tabs, type BadgeVariant } from '../../../design-system';
import { queryKeys } from '../../../core/api/queryClient';
import { useNotification } from '../../../core/context/NotificationContext';
import { usePermissions } from '../../../core/context/PermissionContext';
import { Button, Card } from '../../../core/ui';
import { employeeApi } from '../../employees/api/employeeApi';
import { organizationalUnitsApi, type DepartmentHierarchy } from '../../organizational/api/organizationalUnitsApi';
import {
  projectApi,
  type CreateBudgetAdjustmentPayload,
  type CreateProjectMemberPayload,
  type CreateProjectPayload,
  type CreateProjectTaskPayload,
  type Project,
  type ProjectBudgetAdjustment,
  type ProjectDashboardSummary,
  type ProjectMember,
  type ProjectTask,
  type TaskStatus,
} from '../api/projectApi';
import type { Employee } from '../../../types';
import './ProjectsPage.css';

type ProjectTab =
  | 'overview'
  | 'phases'
  | 'tasks'
  | 'team'
  | 'daily-logs'
  | 'approvals'
  | 'budget'
  | 'documents'
  | 'bugs'
  | 'meetings'
  | 'expenses'
  | 'reports';

const PROJECT_TABS: { id: ProjectTab; label: string; available: boolean }[] = [
  { id: 'overview', label: 'Overview', available: true },
  { id: 'phases', label: 'Phases', available: false },
  { id: 'tasks', label: 'Tasks', available: true },
  { id: 'team', label: 'Team', available: true },
  { id: 'daily-logs', label: 'Daily logs', available: false },
  { id: 'approvals', label: 'Approvals', available: false },
  { id: 'budget', label: 'Budget & changes', available: true },
  { id: 'documents', label: 'Documents', available: false },
  { id: 'bugs', label: 'Bugs', available: false },
  { id: 'meetings', label: 'Meetings', available: false },
  { id: 'expenses', label: 'Expenses', available: false },
  { id: 'reports', label: 'Reports', available: false },
];

const EMPTY_PROJECTS: Project[] = [];
type ProjectLayout = 'cards' | 'list';
const PROJECT_TYPES = [
  'Software Development',
  'Web Application',
  'Mobile Application',
  'Consulting',
  'Implementation',
  'Internal',
  'Maintenance',
  'Other',
];

const errorMessage = (cause: unknown) =>
  cause instanceof Error ? cause.message : 'Something went wrong. Please try again.';

const dateLabel = (value?: string | null) => {
  if (!value) return '—';
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? '—' : date.toLocaleDateString();
};

const hoursLabel = (value?: number) => `${Number(value ?? 0).toLocaleString()} hrs`;

const statusVariant: Record<string, BadgeVariant> = {
  Active: 'success',
  Planning: 'info',
  Draft: 'neutral',
  OnHold: 'warning',
  Completed: 'success',
  Cancelled: 'neutral',
  Archived: 'neutral',
};

const StatusBadge: React.FC<{ status: string }> = ({ status }) => {
  return <Badge variant={statusVariant[status] ?? 'neutral'}>{status}</Badge>;
};

const Field: React.FC<{
  label: string;
  name: string;
  type?: string;
  required?: boolean;
  min?: number;
  step?: number;
  value: string | number;
  onChange: (value: string) => void;
}> = ({ label, name, type = 'text', required, min, step, value, onChange }) => (
  <label style={{ display: 'grid', gap: '0.35rem', color: 'var(--text-secondary)', fontSize: '0.8rem' }}>
    {label}
    <input
      className="form-control"
      name={name}
      type={type}
      required={required}
      min={min}
      step={step}
      value={value}
      onChange={(event) => onChange(event.target.value)}
    />
  </label>
);

const SelectField: React.FC<{
  label: string;
  name: string;
  value: string;
  required?: boolean;
  disabled?: boolean;
  onChange: (value: string) => void;
  children: React.ReactNode;
}> = ({ label, name, value, required, disabled, onChange, children }) => (
  <label style={{ display: 'grid', gap: '0.35rem', color: 'var(--text-secondary)', fontSize: '0.8rem' }}>
    {label}
    <select
      className="form-control"
      name={name}
      value={value}
      required={required}
      disabled={disabled}
      onChange={(event) => onChange(event.target.value)}
    >
      {children}
    </select>
  </label>
);

const FormError: React.FC<{ message?: string }> = ({ message }) =>
  message ? (
    <div role="alert" style={{ color: 'var(--color-danger, #c33)', fontSize: '0.85rem' }}>
      {message}
    </div>
  ) : null;

const LoadingState: React.FC<{ label: string }> = ({ label }) => (
  <Card style={{ color: 'var(--text-secondary)', textAlign: 'center', padding: '2rem' }}>{label}</Card>
);

const EmptyState: React.FC<{ title: string; description: string }> = ({ title, description }) => (
  <div style={{ textAlign: 'center', padding: '2rem 1rem', color: 'var(--text-secondary)' }}>
    <FolderKanban size={28} color="var(--text-tertiary)" />
    <div style={{ marginTop: '0.6rem', fontWeight: 600, color: 'var(--text-primary)' }}>{title}</div>
    <p style={{ margin: '0.35rem 0 0', fontSize: '0.875rem' }}>{description}</p>
  </div>
);

interface ProjectsPageProps {
  isProjectCreateOpen?: boolean;
  onCloseProjectCreate?: () => void;
}

export const ProjectsPage: React.FC<ProjectsPageProps> = ({
  isProjectCreateOpen = false,
  onCloseProjectCreate,
}) => {
  const queryClient = useQueryClient();
  const { success, error } = useNotification();
  const { can } = usePermissions();
  const [selectedProject, setSelectedProject] = useState<Project | null>(null);
  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('All statuses');
  const [projectLayout, setProjectLayout] = useState<ProjectLayout>('cards');
  const [filtersOpen, setFiltersOpen] = useState(false);
  const [showCreateForm, setShowCreateForm] = useState(false);
  const isCreateOpen = showCreateForm || isProjectCreateOpen;

  const projectsQuery = useQuery({
    queryKey: queryKeys.projects.all,
    queryFn: projectApi.list,
  });
  const organizationalUnitsQuery = useQuery({
    queryKey: queryKeys.organizationalUnits.all,
    queryFn: organizationalUnitsApi.list,
    enabled: isCreateOpen,
  });
  const projectManagersQuery = useQuery({
    queryKey: queryKeys.projects.projectManagers,
    queryFn: async () => {
      const firstPage = await employeeApi.listPaged({ status: 'Active', page: 1, page_size: 100 });
      if (firstPage.total_page <= 1) return firstPage.items;
      const remainingPages = await Promise.all(
        Array.from({ length: firstPage.total_page - 1 }, (_, index) =>
          employeeApi.listPaged({ status: 'Active', page: index + 2, page_size: 100 })
        )
      );
      return [...firstPage.items, ...remainingPages.flatMap((page) => page.items)];
    },
    enabled: isCreateOpen,
  });

  const invalidateProjects = () => {
    queryClient.invalidateQueries({ queryKey: queryKeys.projects.all });
    queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.stats });
  };

  const createProjectMutation = useMutation({
    mutationFn: (payload: CreateProjectPayload) => projectApi.create(payload),
    onSuccess: (project) => {
      invalidateProjects();
      success('Project created', `${project.name} is ready to manage.`);
      setShowCreateForm(false);
      onCloseProjectCreate?.();
    },
    onError: (cause) => error('Could not create project', errorMessage(cause)),
  });

  const projects = projectsQuery.data ?? EMPTY_PROJECTS;
  const filteredProjects = useMemo(() => {
    const term = search.trim().toLowerCase();
    return projects.filter((project) => {
      const matchesSearch = !term || [
        project.name,
        project.project_code ?? '',
        project.client_name ?? '',
      ].some((value) => value.toLowerCase().includes(term));
      const matchesStatus = statusFilter === 'All statuses' || project.status === statusFilter;
      return matchesSearch && matchesStatus;
    });
  }, [projects, search, statusFilter]);

  if (selectedProject) {
    return (
      <ProjectDetailsPage
        project={selectedProject}
        onBack={() => setSelectedProject(null)}
      />
    );
  }

  const canCreate = can('projects', 'create');

  if (isCreateOpen && canCreate) {
    return (
      <CreateProjectForm
        isSaving={createProjectMutation.isPending}
        errorMessage={createProjectMutation.error ? errorMessage(createProjectMutation.error) : undefined}
        activeEmployees={projectManagersQuery.data ?? []}
        isLoadingManagers={projectManagersQuery.isLoading}
        managersError={projectManagersQuery.error ? errorMessage(projectManagersQuery.error) : undefined}
        units={organizationalUnitsQuery.data ?? []}
        isLoadingUnits={organizationalUnitsQuery.isLoading}
        unitsError={organizationalUnitsQuery.error ? errorMessage(organizationalUnitsQuery.error) : undefined}
        onCancel={() => {
          setShowCreateForm(false);
          onCloseProjectCreate?.();
        }}
        onSubmit={(payload) => createProjectMutation.mutate(payload)}
      />
    );
  }

  return (
    <div className="projects-page">
      <header className="projects-page__header">
        <h1 className="page-title projects-page__title">Projects</h1>
        <div className="projects-page__actions">
          <div className="projects-page__search">
            <SearchField
              label="Search projects"
              placeholder="Search projects, clients, or codes"
              value={search}
              onChange={setSearch}
            />
          </div>
          <DropdownMenu
            label="Choose project view"
            trigger={<>{projectLayout === 'cards' ? <LayoutGrid size={15} /> : <List size={15} />} {projectLayout === 'cards' ? 'Cards' : 'List'} <ChevronDown size={14} /></>}
            items={[
              { id: 'cards', label: 'Card view', icon: <LayoutGrid />, onSelect: () => setProjectLayout('cards') },
              { id: 'list', label: 'List view', icon: <List />, onSelect: () => setProjectLayout('list') },
            ]}
          />
          <button
            type="button"
            className="projects-page__filter-button"
            aria-expanded={filtersOpen}
            aria-controls="project-filters-panel"
            onClick={() => setFiltersOpen((open) => !open)}
          >
            Filters
          </button>
          {canCreate && (
            <DsButton
              variant="primary"
              leftIcon={<Plus size={16} />}
              onClick={() => setShowCreateForm((open) => !open)}
              style={{ background: '#000', borderColor: '#000', color: '#fff' }}
            >
              New project
            </DsButton>
          )}
        </div>
      </header>

      <div className="canvas-elevated-card projects-page__container">
          {filtersOpen && (
            <section id="project-filters-panel" className="projects-page__filter-panel" aria-label="Project filters">
              <div className="projects-page__status-filter">
                <Select
                  label="Status"
                  value={statusFilter}
                  onChange={setStatusFilter}
                  options={['All statuses', 'Draft', 'Planning', 'Active', 'OnHold', 'Completed', 'Cancelled', 'Archived'].map((status) => ({
                    value: status,
                    label: status,
                  }))}
                />
              </div>
            </section>
          )}

          {projectsQuery.isLoading ? (
            <LoadingState label="Loading projects…" />
          ) : projectsQuery.isError ? (
            <Card role="alert" style={{ display: 'flex', alignItems: 'center', gap: '0.75rem', color: 'var(--color-danger, #c33)' }}>
              <CircleAlert size={18} />
              <span>{errorMessage(projectsQuery.error)}</span>
              <Button variant="outline" size="small" onClick={() => projectsQuery.refetch()}>Retry</Button>
            </Card>
          ) : filteredProjects.length === 0 ? (
            <EmptyState
              title={projects.length === 0 ? 'No projects yet' : 'No matching projects'}
              description={projects.length === 0
                ? 'Create a project to start tracking delivery and budget.'
                : 'Try changing your search or status filter.'}
            />
          ) : projectLayout === 'cards' ? (
            <div className="projects-page__grid">
              {filteredProjects.map((project) => (
                <Card key={project.id} className="project-list-card">
                  <div className="project-list-card__header">
                    <button
                      type="button"
                      className="project-list-card__open"
                      aria-label={`View ${project.name} details`}
                      onClick={() => setSelectedProject(project)}
                    >
                      <span className="project-list-card__icon"><FolderKanban size={20} aria-hidden="true" /></span>
                      <span className="project-list-card__title">
                        <span className="project-list-card__name">{project.name}</span>
                        <Caption>{project.project_code || 'Project'}</Caption>
                      </span>
                    </button>
                    <StatusBadge status={project.status} />
                  </div>
                  <p className="project-list-card__description">
                    {project.description || 'No project description has been added.'}
                  </p>
                  <div className="project-list-card__metadata">
                    <div><Caption>Client</Caption><span>{project.client_name || 'No client set'}</span></div>
                    <div><Caption>Start date</Caption><span>{dateLabel(project.start_date)}</span></div>
                    <div><Caption>Budgeted hours</Caption><span>{hoursLabel(project.total_budgeted_hours)}</span></div>
                  </div>
                  <div className="project-list-card__footer">
                    <Button variant="outline" size="small" onClick={() => setSelectedProject(project)}>
                      View project <ChevronRight size={14} aria-hidden="true" />
                    </Button>
                  </div>
                </Card>
              ))}
            </div>
          ) : (
            <div className="projects-page__table-wrap">
              <table className="data-table">
                <thead>
                  <tr><th>Project</th><th>Client</th><th>Status</th><th>Start date</th><th>Budgeted hours</th></tr>
                </thead>
                <tbody>
                  {filteredProjects.map((project) => (
                    <tr key={project.id}>
                      <td>
                        <button
                          type="button"
                          className="projects-page__table-project"
                          onClick={() => setSelectedProject(project)}
                        >
                          <span>{project.name}</span>
                          <Caption>{project.project_code || 'Project'}</Caption>
                        </button>
                      </td>
                      <td>{project.client_name || 'No client set'}</td>
                      <td><StatusBadge status={project.status} /></td>
                      <td>{dateLabel(project.start_date)}</td>
                      <td>{hoursLabel(project.total_budgeted_hours)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
      </div>
    </div>
  );
};

const CreateProjectForm: React.FC<{
  isSaving: boolean;
  errorMessage?: string;
  activeEmployees: Employee[];
  isLoadingManagers: boolean;
  managersError?: string;
  units: DepartmentHierarchy[];
  isLoadingUnits: boolean;
  unitsError?: string;
  onCancel: () => void;
  onSubmit: (payload: CreateProjectPayload) => void;
}> = ({
  isSaving,
  errorMessage: formError,
  isLoadingManagers,
  managersError,
  units,
  isLoadingUnits,
  unitsError,
  activeEmployees,
  onCancel,
  onSubmit,
}) => {
  const [now] = useState(() => Date.now());
  const [form, setForm] = useState({
    name: '',
    project_code: '',
    client_name: '',
    description: '',
    project_type: '',
    priority: 'Medium',
    organizational_unit_id: '',
    project_manager_employee_id: '',
    start_date: '',
    end_date: '',
    total_budgeted_hours: '',
  });
  const set = (key: keyof typeof form) => (value: string) => setForm((current) => ({ ...current, [key]: value }));
  const selectedUnit = units.find((unit) => String(unit.id) === form.organizational_unit_id);
  const selectedDepartmentID = selectedUnit?.department_id;
  const eligibleManagerIDs = new Set(
    units
      .filter((unit) =>
        unit.status === 'active' &&
        (selectedDepartmentID === undefined || unit.department_id === selectedDepartmentID)
      )
      .flatMap((unit) =>
        (unit.leadership ?? [])
          .filter((leader) =>
            leader.leadership_type === 'team_lead' &&
            leader.effective_to == null &&
            new Date(leader.effective_from).getTime() <= now
          )
          .map((leader) => leader.employee_id)
      )
  );
  const managers = activeEmployees.filter((employee) => eligibleManagerIDs.has(employee.id));

  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault();
    const totalBudgetedHours = Number(form.total_budgeted_hours);
    if (!managers.some((manager) => manager.id === Number(form.project_manager_employee_id)) ||
      !form.project_type || !Number.isInteger(totalBudgetedHours) || totalBudgetedHours <= 0) return;
    onSubmit({
      name: form.name.trim(),
      project_code: form.project_code.trim().toUpperCase(),
      client_name: form.client_name.trim() || undefined,
      description: form.description.trim() || undefined,
      project_type: form.project_type,
      priority: form.priority,
      organizational_unit_id: form.organizational_unit_id ? Number(form.organizational_unit_id) : undefined,
      project_manager_employee_id: Number(form.project_manager_employee_id),
      start_date: new Date(`${form.start_date}T00:00:00Z`).toISOString(),
      end_date: form.end_date ? new Date(`${form.end_date}T00:00:00Z`).toISOString() : undefined,
      total_budgeted_hours: totalBudgetedHours,
    });
  };

  return (
    <div style={{ display: 'grid', gap: 'var(--space-5)', maxWidth: 1050, margin: '0 auto', width: '100%' }}>
      <header>
        <Button type="button" variant="outline" size="small" onClick={onCancel} style={{ marginBottom: 'var(--space-4)' }}>
          <ArrowLeft size={15} /> Back to projects
        </Button>
        <div className="form-hint" style={{ marginBottom: 'var(--space-2)' }}>Delivery / Portfolio</div>
        <h1 className="page-title">Create project</h1>
        <p className="page-subtitle">Set the project details, ownership, schedule, and initial budget.</p>
      </header>

      <form onSubmit={handleSubmit} style={{ display: 'grid', gap: 'var(--space-4)' }}>
        <Card style={{ display: 'grid', gap: 'var(--space-4)' }}>
          <div>
            <h2 className="section-title">Project details</h2>
            <p className="form-hint">Give the project an identity and select its delivery type.</p>
          </div>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(210px, 1fr))', gap: 'var(--space-4)' }}>
            <Field label="Project name" name="name" required value={form.name} onChange={set('name')} />
            <Field label="Project code" name="project_code" required value={form.project_code} onChange={set('project_code')} />
            <Field label="Client" name="client_name" value={form.client_name} onChange={set('client_name')} />
            <SelectField label="Project type" name="project_type" required value={form.project_type} onChange={set('project_type')}>
              <option value="">Select a project type</option>
              {PROJECT_TYPES.map((type) => <option key={type} value={type}>{type}</option>)}
            </SelectField>
            <SelectField label="Priority" name="priority" value={form.priority} onChange={set('priority')}>
              {['Low', 'Medium', 'High', 'Urgent'].map((priority) => <option key={priority}>{priority}</option>)}
            </SelectField>
          </div>
          <label style={{ display: 'grid', gap: '0.35rem', color: 'var(--text-secondary)', fontSize: '0.8rem' }}>
            Description
            <textarea className="form-control" name="description" rows={3} value={form.description} onChange={(event) => set('description')(event.target.value)} />
          </label>
        </Card>

        <Card style={{ display: 'grid', gap: 'var(--space-4)' }}>
          <div>
            <h2 className="section-title">Ownership</h2>
            <p className="form-hint">Assign an active employee to manage the project.</p>
          </div>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(260px, 1fr))', gap: 'var(--space-4)' }}>
            <SelectField
              label="Organizational unit"
              name="organizational_unit_id"
              value={form.organizational_unit_id}
              onChange={(value) => {
                set('organizational_unit_id')(value);
                set('project_manager_employee_id')('');
              }}
              disabled={isLoadingUnits || !!unitsError}
            >
              <option value="">No organizational unit</option>
              {units.map((unit) => (
                <option key={unit.id} value={unit.id}>
                  {unit.name}{unit.unit_type === 'department' ? '' : ` · ${unit.unit_type}`}
                </option>
              ))}
            </SelectField>
            <SelectField
              label="Project manager (Team Lead)"
              name="project_manager_employee_id"
              required
              value={form.project_manager_employee_id}
              onChange={set('project_manager_employee_id')}
              disabled={isLoadingManagers || isLoadingUnits || !!managersError || !!unitsError || managers.length === 0}
            >
              <option value="">
                {isLoadingManagers || isLoadingUnits
                  ? 'Loading team leads…'
                  : managers.length === 0
                    ? 'No eligible team leads found'
                    : 'Select a team lead'}
              </option>
              {managers.map((manager) => (
                <option key={manager.id} value={manager.id}>
                  {manager.first_name} {manager.last_name} · {manager.designation}
                  {manager.department_name ? ` · ${manager.department_name}` : ''}
                </option>
              ))}
            </SelectField>
          </div>
          <FormError message={unitsError ? `Could not load organizational units: ${unitsError}` : undefined} />
          <FormError message={managersError ? `Could not load project managers: ${managersError}` : undefined} />
          <p className="form-hint">Only active employees with a current Team Lead assignment in the selected department can manage the project.</p>
        </Card>

        <Card style={{ display: 'grid', gap: 'var(--space-4)' }}>
          <div>
            <h2 className="section-title">Schedule &amp; budget</h2>
            <p className="form-hint">Set the delivery window and initial total hours.</p>
          </div>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(190px, 1fr))', gap: 'var(--space-4)' }}>
            <Field label="Start date" name="start_date" type="date" required value={form.start_date} onChange={set('start_date')} />
            <Field label="End date" name="end_date" type="date" value={form.end_date} onChange={set('end_date')} />
            <Field label="Total budgeted hours" name="total_budgeted_hours" type="number" min={1} step={1} required value={form.total_budgeted_hours} onChange={set('total_budgeted_hours')} />
          </div>
          <p className="form-hint">Enter total budgeted hours as a whole number.</p>
        </Card>

        <FormError message={formError} />
        <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 'var(--space-2)' }}>
          <Button type="button" variant="outline" onClick={onCancel}>Cancel</Button>
          <Button type="submit" disabled={isSaving || isLoadingManagers || isLoadingUnits || managers.length === 0 || !!managersError || !!unitsError}>
            {isSaving ? 'Creating…' : 'Create project'}
          </Button>
        </div>
      </form>
    </div>
  );
};

const ProjectDetailsPage: React.FC<{ project: Project; onBack: () => void }> = ({ project, onBack }) => {
  const queryClient = useQueryClient();
  const { success, error } = useNotification();
  const { can } = usePermissions();
  const [activeTab, setActiveTab] = useState<ProjectTab>('overview');
  const [taskTitle, setTaskTitle] = useState('');
  const [taskHours, setTaskHours] = useState('');
  const [taskPriority, setTaskPriority] = useState('Medium');
  const [memberEmployeeID, setMemberEmployeeID] = useState('');
  const [memberRole, setMemberRole] = useState('Contributor');
  const [memberHours, setMemberHours] = useState('');
  const [requestTitle, setRequestTitle] = useState('');
  const [requesterEmployeeID, setRequesterEmployeeID] = useState('');
  const [budgetImpact, setBudgetImpact] = useState('');
  const [additionalHours, setAdditionalHours] = useState('');

  const dashboardQuery = useQuery({
    queryKey: queryKeys.projects.dashboard(project.id),
    queryFn: () => projectApi.getDashboard(project.id),
    enabled: activeTab === 'overview',
  });
  const tasksQuery = useQuery({
    queryKey: queryKeys.projects.tasks(project.id),
    queryFn: () => projectApi.listTasks(project.id),
    enabled: activeTab === 'tasks',
  });
  const membersQuery = useQuery({
    queryKey: queryKeys.projects.members(project.id),
    queryFn: () => projectApi.listMembers(project.id),
    enabled: activeTab === 'team',
  });
  const adjustmentsQuery = useQuery({
    queryKey: queryKeys.projects.budgetAdjustments(project.id),
    queryFn: () => projectApi.listBudgetAdjustments(project.id),
    enabled: activeTab === 'budget',
  });

  const refreshTab = (tab: 'dashboard' | 'tasks' | 'members' | 'budget') => {
    const key = {
      dashboard: queryKeys.projects.dashboard(project.id),
      tasks: queryKeys.projects.tasks(project.id),
      members: queryKeys.projects.members(project.id),
      budget: queryKeys.projects.budgetAdjustments(project.id),
    }[tab];
    queryClient.invalidateQueries({ queryKey: key });
  };

  const createTaskMutation = useMutation({
    mutationFn: (payload: CreateProjectTaskPayload) => projectApi.createTask(project.id, payload),
    onSuccess: () => {
      refreshTab('tasks');
      refreshTab('dashboard');
      success('Task added', 'The task is now part of this project.');
      setTaskTitle('');
      setTaskHours('');
    },
    onError: (cause) => error('Could not add task', errorMessage(cause)),
  });
  const updateTaskMutation = useMutation({
    mutationFn: ({ id, status }: { id: number; status: TaskStatus }) => projectApi.updateTaskStatus(id, status),
    onSuccess: () => {
      refreshTab('tasks');
      refreshTab('dashboard');
      success('Task updated', 'The task status has been saved.');
    },
    onError: (cause) => error('Could not update task', errorMessage(cause)),
  });
  const addMemberMutation = useMutation({
    mutationFn: (payload: CreateProjectMemberPayload) => projectApi.addMember(project.id, payload),
    onSuccess: () => {
      refreshTab('members');
      refreshTab('dashboard');
      success('Team member added', 'The project allocation has been saved.');
      setMemberEmployeeID('');
      setMemberHours('');
    },
    onError: (cause) => error('Could not add team member', errorMessage(cause)),
  });
  const createAdjustmentMutation = useMutation({
    mutationFn: (payload: CreateBudgetAdjustmentPayload) => projectApi.createBudgetAdjustment(project.id, payload),
    onSuccess: () => {
      refreshTab('budget');
      refreshTab('dashboard');
      success('Change request submitted', 'The budget adjustment is pending review.');
      setRequestTitle('');
      setRequesterEmployeeID('');
      setBudgetImpact('');
      setAdditionalHours('');
    },
    onError: (cause) => error('Could not submit change request', errorMessage(cause)),
  });

  const activeTabMeta = PROJECT_TABS.find((tab) => tab.id === activeTab);
  const activeProject = dashboardQuery.data?.project ?? project;
  const canCreate = can('projects', 'create');
  const canUpdate = can('projects', 'update');

  return (
    <div className="project-details-page">
      <div className="project-details-page__topbar">
        <Heading level={1}>Project Details</Heading>
        <Button variant="outline" size="small" onClick={onBack}>
          <ArrowLeft size={15} /> Back to projects
        </Button>
      </div>
      <div className="canvas-elevated-card project-details-page__container">
        <header className="project-details-page__summary">
          <span className="project-details-page__icon"><FolderKanban size={22} aria-hidden="true" /></span>
          <div className="project-details-page__identity">
            <Caption>
              {activeProject.project_code || 'Project'}{activeProject.client_name ? ` · ${activeProject.client_name}` : ''}
            </Caption>
            <Heading level={2}>{activeProject.name}</Heading>
            <BodyText style={{ color: 'var(--ds-text-secondary)' }}>
              {activeProject.description || 'Project workspace and delivery details.'}
            </BodyText>
          </div>
          <StatusBadge status={activeProject.status} />
        </header>

        <div className="project-details-page__tabs">
          <Tabs
            tabs={PROJECT_TABS.map((tab) => ({
              id: tab.id,
              label: tab.available ? tab.label : `${tab.label} · Soon`,
              disabled: !tab.available,
            }))}
            activeId={activeTab}
            onChange={(id) => {
              const nextTab = PROJECT_TABS.find((tab) => tab.id === id);
              if (nextTab?.available) setActiveTab(nextTab.id);
            }}
            ariaLabel="Project sections"
            variant="monochrome"
            className="ds-tabs--divider-gap ds-tabs--compact"
          />
        </div>

        <div className="project-details-page__content">
      {activeTabMeta && !activeTabMeta.available ? (
        <Card style={{ textAlign: 'center', padding: '2.5rem 1rem' }}>
          <FileText size={32} color="var(--text-tertiary)" />
          <h2 className="section-title" style={{ marginTop: '0.75rem' }}>{activeTabMeta.label} are not available yet</h2>
          <p className="form-hint">This workflow needs backend endpoints and database support before it can store project data.</p>
        </Card>
      ) : null}

      {activeTab === 'overview' && (
        <ProjectOverview project={activeProject} query={dashboardQuery} />
      )}
      {activeTab === 'tasks' && (
        <ProjectTasks
          query={tasksQuery}
          canCreate={canCreate}
          canUpdate={canUpdate}
          title={taskTitle}
          hours={taskHours}
          priority={taskPriority}
          isCreating={createTaskMutation.isPending}
          updateTaskId={updateTaskMutation.variables?.id}
          onTitleChange={setTaskTitle}
          onHoursChange={setTaskHours}
          onPriorityChange={setTaskPriority}
          onCreate={() => createTaskMutation.mutate({
            project_id: project.id,
            title: taskTitle.trim(),
            priority: taskPriority,
            estimated_hours: Number(taskHours || 0),
          })}
          onStatusChange={(id, status) => updateTaskMutation.mutate({ id, status })}
        />
      )}
      {activeTab === 'team' && (
        <ProjectTeam
          query={membersQuery}
          canCreate={canCreate}
          employeeID={memberEmployeeID}
          role={memberRole}
          hours={memberHours}
          isSaving={addMemberMutation.isPending}
          onEmployeeIDChange={setMemberEmployeeID}
          onRoleChange={setMemberRole}
          onHoursChange={setMemberHours}
          onAdd={() => addMemberMutation.mutate({
            employee_id: Number(memberEmployeeID),
            project_role: memberRole.trim(),
            allocated_hours: Number(memberHours || 0),
            allocation_start: new Date().toISOString(),
          })}
        />
      )}
      {activeTab === 'budget' && (
        <ProjectBudget
          project={activeProject}
          query={adjustmentsQuery}
          canCreate={canCreate}
          requestTitle={requestTitle}
          requesterEmployeeID={requesterEmployeeID}
          budgetImpact={budgetImpact}
          additionalHours={additionalHours}
          isSaving={createAdjustmentMutation.isPending}
          onTitleChange={setRequestTitle}
          onRequesterChange={setRequesterEmployeeID}
          onImpactChange={setBudgetImpact}
          onAdditionalHoursChange={setAdditionalHours}
          onSubmit={() => createAdjustmentMutation.mutate({
            request_title: requestTitle.trim(),
            requester_employee_id: Number(requesterEmployeeID),
            client_requirement_change: false,
            additional_estimated_hours: Number(additionalHours || 0),
            budget_impact_hours: Number(budgetImpact || 0),
          })}
        />
      )}
        </div>
      </div>
    </div>
  );
};

const ProjectOverview: React.FC<{
  project: Project;
  query: UseQueryResult<ProjectDashboardSummary, Error>;
}> = ({ project, query }) => {
  const summary = query.data;

  if (query.isLoading) return <LoadingState label="Loading project overview…" />;
  if (query.isError) {
    return (
      <Card role="alert" style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', gap: 'var(--ds-space-3)' }}>
        <BodyText style={{ color: 'var(--ds-color-error-dark)' }}>{errorMessage(query.error)}</BodyText>
        <Button variant="outline" size="small" onClick={() => query.refetch()}>Retry</Button>
      </Card>
    );
  }

  const stats = [
    { label: 'Budgeted', value: hoursLabel(project.total_budgeted_hours), icon: BriefcaseBusiness },
    { label: 'Consumed', value: hoursLabel(summary?.approved_consumed_hours), icon: Clock3 },
    { label: 'Open tasks', value: summary?.open_tasks ?? 0, icon: ListTodo },
    { label: 'Team allocation', value: hoursLabel(summary?.total_allocated_hours), icon: Users },
  ];

  return (
    <div className="project-overview">
      <div className="project-overview__grid">
        {stats.map(({ label, value, icon: Icon }) => (
          <DsCard key={label} variant="outlined" className="project-overview__stat">
            <div className="project-overview__stat-header">
              <Caption>{label}</Caption>
              <span className="project-overview__stat-icon"><Icon size={18} aria-hidden="true" /></span>
            </div>
            <Heading level={2}>{value}</Heading>
          </DsCard>
        ))}
      </div>
      <div className="project-overview__lower">
        <DsCard variant="outlined" style={{ display: 'grid', gap: 'var(--ds-space-4)' }}>
          <div className="project-overview__section-header">
            <Heading level={4}>Budget health</Heading>
            <Badge variant={Number(summary?.budget_utilization ?? 0) >= 90 ? 'warning' : 'neutral'}>
              {Number(summary?.budget_utilization ?? 0).toFixed(1)}% used
            </Badge>
          </div>
          <div>
            <div className="project-overview__budget-labels">
              <Caption>Budget used</Caption>
              <Caption>{hoursLabel(summary?.remaining_budget_hours)} remaining</Caption>
            </div>
            <div
              className="project-overview__progress"
              role="progressbar"
              aria-label="Project budget utilization"
              aria-valuenow={Math.min(100, Math.max(0, summary?.budget_utilization ?? 0))}
              aria-valuemin={0}
              aria-valuemax={100}
            >
              <span style={{ width: `${Math.min(100, Math.max(0, summary?.budget_utilization ?? 0))}%` }} />
            </div>
          </div>
          <div className="project-overview__signals">
            <span>{summary?.pending_approvals ?? 0} pending approvals</span>
            <span>{summary?.outstanding_changes ?? 0} outstanding changes</span>
          </div>
        </DsCard>

        <DsCard variant="outlined" style={{ display: 'grid', gap: 'var(--ds-space-4)' }}>
          <Heading level={4}>At a glance</Heading>
          <div className="project-overview__details">
            <DetailItem label="Client" value={project.client_name || '—'} />
            <DetailItem label="Type" value={project.project_type || '—'} />
            <DetailItem label="Priority" value={project.priority || '—'} />
            <DetailItem label="Start date" value={dateLabel(project.start_date)} />
            <DetailItem label="End date" value={dateLabel(project.end_date)} />
          </div>
        </DsCard>
      </div>
    </div>
  );
};

const ProjectTasks: React.FC<{
  query: UseQueryResult<ProjectTask[], Error>;
  canCreate: boolean;
  canUpdate: boolean;
  title: string;
  hours: string;
  priority: string;
  isCreating: boolean;
  updateTaskId?: number;
  onTitleChange: (value: string) => void;
  onHoursChange: (value: string) => void;
  onPriorityChange: (value: string) => void;
  onCreate: () => void;
  onStatusChange: (id: number, status: TaskStatus) => void;
}> = (props) => {
  if (props.query.isLoading) return <LoadingState label="Loading tasks…" />;
  if (props.query.isError) return <Card role="alert" style={{ color: 'var(--color-danger, #c33)' }}>{errorMessage(props.query.error)}</Card>;
  const tasks = props.query.data ?? [];

  return (
    <div style={{ display: 'grid', gap: 'var(--space-4)' }}>
      {props.canCreate && (
        <Card>
          <form onSubmit={(event) => { event.preventDefault(); props.onCreate(); }} style={{ display: 'flex', alignItems: 'end', flexWrap: 'wrap', gap: 'var(--space-3)' }}>
            <div style={{ flex: '1 1 220px' }}>
              <Field label="Task title" name="task-title" required value={props.title} onChange={props.onTitleChange} />
            </div>
            <div style={{ width: 140 }}>
              <Field label="Estimated hours" name="task-hours" type="number" min={0} step={0.25} value={props.hours} onChange={props.onHoursChange} />
            </div>
            <label style={{ display: 'grid', gap: '0.35rem', color: 'var(--text-secondary)', fontSize: '0.8rem' }}>
              Priority
              <select className="form-control" value={props.priority} onChange={(event) => props.onPriorityChange(event.target.value)}>
                {['Low', 'Medium', 'High', 'Urgent'].map((priority) => <option key={priority}>{priority}</option>)}
              </select>
            </label>
            <Button type="submit" disabled={props.isCreating || !props.title.trim()}>
              <Plus size={15} /> Add task
            </Button>
          </form>
        </Card>
      )}
      <Card>
        <h2 className="section-title">Tasks <span className="form-hint">({tasks.length})</span></h2>
        {tasks.length === 0 ? (
          <EmptyState title="No tasks yet" description="Add a task to track project delivery." />
        ) : (
          <div style={{ display: 'grid', marginTop: 'var(--space-3)' }}>
            {tasks.map((task) => (
              <div key={task.id} style={{ display: 'grid', gridTemplateColumns: 'minmax(0, 1fr) auto', alignItems: 'center', gap: 'var(--space-3)', padding: '0.85rem 0', borderTop: '1px solid var(--border-default)' }}>
                <div style={{ minWidth: 0 }}>
                  <strong style={{ fontSize: '0.9rem' }}>{task.title}</strong>
                  <div className="form-hint" style={{ marginTop: '0.25rem' }}>
                    {task.assignee_name || 'Unassigned'} · {hoursLabel(task.estimated_hours)} · Due {dateLabel(task.due_date)}
                  </div>
                </div>
                {props.canUpdate ? (
                  <select
                    className="form-control"
                    aria-label={`Status for ${task.title}`}
                    value={task.status}
                    disabled={props.updateTaskId === task.id}
                    onChange={(event) => props.onStatusChange(task.id, event.target.value as TaskStatus)}
                    style={{ width: 'auto', minWidth: 130 }}
                  >
                    {(['Backlog', 'Todo', 'InProgress', 'Review', 'Done'] as TaskStatus[]).map((status) => (
                      <option key={status} value={status}>{status}</option>
                    ))}
                  </select>
                ) : <StatusBadge status={task.status} />}
              </div>
            ))}
          </div>
        )}
      </Card>
    </div>
  );
};

const ProjectTeam: React.FC<{
  query: UseQueryResult<ProjectMember[], Error>;
  canCreate: boolean;
  employeeID: string;
  role: string;
  hours: string;
  isSaving: boolean;
  onEmployeeIDChange: (value: string) => void;
  onRoleChange: (value: string) => void;
  onHoursChange: (value: string) => void;
  onAdd: () => void;
}> = (props) => {
  if (props.query.isLoading) return <LoadingState label="Loading project team…" />;
  if (props.query.isError) return <Card role="alert" style={{ color: 'var(--color-danger, #c33)' }}>{errorMessage(props.query.error)}</Card>;
  const members = props.query.data ?? [];

  return (
    <div style={{ display: 'grid', gap: 'var(--space-4)' }}>
      {props.canCreate && (
        <Card>
          <form onSubmit={(event) => { event.preventDefault(); props.onAdd(); }} style={{ display: 'flex', alignItems: 'end', flexWrap: 'wrap', gap: 'var(--space-3)' }}>
            <div style={{ width: 150 }}>
              <Field label="Employee ID" name="employee-id" type="number" min={1} required value={props.employeeID} onChange={props.onEmployeeIDChange} />
            </div>
            <div style={{ width: 180 }}>
              <Field label="Project role" name="project-role" required value={props.role} onChange={props.onRoleChange} />
            </div>
            <div style={{ width: 150 }}>
              <Field label="Allocated hours" name="allocated-hours" type="number" min={0} step={0.25} value={props.hours} onChange={props.onHoursChange} />
            </div>
            <Button type="submit" disabled={props.isSaving || !Number(props.employeeID)}>
              <Plus size={15} /> Add member
            </Button>
          </form>
        </Card>
      )}
      <Card>
        <h2 className="section-title">Project team <span className="form-hint">({members.length})</span></h2>
        {members.length === 0 ? (
          <EmptyState title="No team members yet" description="Add employees to record their roles and allocations." />
        ) : (
          <div style={{ display: 'grid', marginTop: 'var(--space-3)' }}>
            {members.map((member) => (
              <div key={member.id} style={{ display: 'grid', gridTemplateColumns: 'minmax(0, 1fr) auto', gap: 'var(--space-3)', alignItems: 'center', padding: '0.85rem 0', borderTop: '1px solid var(--border-default)' }}>
                <div>
                  <strong style={{ fontSize: '0.9rem' }}>{member.employee_name || `Employee #${member.employee_id}`}</strong>
                  <div className="form-hint" style={{ marginTop: '0.25rem' }}>{member.employee_email || member.project_role}</div>
                </div>
                <div style={{ textAlign: 'right' }}>
                  <StatusBadge status={member.project_role} />
                  <div className="form-hint" style={{ marginTop: '0.35rem' }}>{hoursLabel(member.allocated_hours)}</div>
                </div>
              </div>
            ))}
          </div>
        )}
      </Card>
    </div>
  );
};

const ProjectBudget: React.FC<{
  project: Project;
  query: UseQueryResult<ProjectBudgetAdjustment[], Error>;
  canCreate: boolean;
  requestTitle: string;
  requesterEmployeeID: string;
  budgetImpact: string;
  additionalHours: string;
  isSaving: boolean;
  onTitleChange: (value: string) => void;
  onRequesterChange: (value: string) => void;
  onImpactChange: (value: string) => void;
  onAdditionalHoursChange: (value: string) => void;
  onSubmit: () => void;
}> = (props) => {
  if (props.query.isLoading) return <LoadingState label="Loading budget changes…" />;
  if (props.query.isError) return <Card role="alert" style={{ color: 'var(--color-danger, #c33)' }}>{errorMessage(props.query.error)}</Card>;
  const adjustments = props.query.data ?? [];

  return (
    <div style={{ display: 'grid', gap: 'var(--space-4)' }}>
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(180px, 1fr))', gap: 'var(--space-4)' }}>
        <Card><div className="form-hint">Approved budget</div><strong style={{ display: 'block', marginTop: '0.5rem' }}>{hoursLabel(props.project.total_budgeted_hours)}</strong></Card>
        <Card><div className="form-hint">Billable hours budget</div><strong style={{ display: 'block', marginTop: '0.5rem' }}>{hoursLabel(props.project.billable_hours_budget)}</strong></Card>
        <Card><div className="form-hint">Non-billable allowance</div><strong style={{ display: 'block', marginTop: '0.5rem' }}>{hoursLabel(props.project.non_billable_allowance)}</strong></Card>
      </div>
      {props.canCreate && (
        <Card>
          <form onSubmit={(event) => { event.preventDefault(); props.onSubmit(); }} style={{ display: 'grid', gap: 'var(--space-3)' }}>
            <div>
              <h2 className="section-title">Request a budget change</h2>
              <p className="form-hint">Requests are created as pending and do not change the project budget.</p>
            </div>
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(180px, 1fr))', gap: 'var(--space-3)' }}>
              <Field label="Request title" name="request-title" required value={props.requestTitle} onChange={props.onTitleChange} />
              <Field label="Requester employee ID" name="requester-id" type="number" min={1} required value={props.requesterEmployeeID} onChange={props.onRequesterChange} />
              <Field label="Budget impact (hours)" name="budget-impact" type="number" min={0} step={0.25} required value={props.budgetImpact} onChange={props.onImpactChange} />
              <Field label="Additional estimated hours" name="additional-hours" type="number" min={0} step={0.25} value={props.additionalHours} onChange={props.onAdditionalHoursChange} />
            </div>
            <div><Button type="submit" disabled={props.isSaving || !props.requestTitle.trim() || !Number(props.requesterEmployeeID)}><Plus size={15} /> Submit request</Button></div>
          </form>
        </Card>
      )}
      <Card>
        <h2 className="section-title">Change requests <span className="form-hint">({adjustments.length})</span></h2>
        {adjustments.length === 0 ? (
          <EmptyState title="No budget changes" description="Budget change requests for this project will appear here." />
        ) : adjustments.map((adjustment) => (
          <div key={adjustment.id} style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 'var(--space-3)', padding: '0.85rem 0', borderTop: '1px solid var(--border-default)' }}>
            <div>
              <strong style={{ fontSize: '0.9rem' }}>{adjustment.request_title}</strong>
              <div className="form-hint" style={{ marginTop: '0.25rem' }}>
                Requested by {adjustment.requester_name || `Employee #${adjustment.requester_employee_id}`} · {dateLabel(adjustment.requested_at)}
              </div>
            </div>
            <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--space-3)' }}>
              <span className="form-hint">{hoursLabel(adjustment.budget_impact_hours)}</span>
              <StatusBadge status={adjustment.approval_status} />
            </div>
          </div>
        ))}
      </Card>
    </div>
  );
};

const DetailItem: React.FC<{ label: string; value: string }> = ({ label, value }) => (
  <div>
    <div className="form-hint">{label}</div>
    <div style={{ marginTop: '0.25rem', fontSize: '0.9rem' }}>{value}</div>
  </div>
);
