import { useEffect, useMemo, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { CalendarDays, FolderKanban, Plus, Search, Users } from 'lucide-react'
import {
  Badge,
  Button,
  Card,
  CardContent,
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  Input,
  Label,
  Separator,
} from '@/components/ui'
import { apiClient, ApiError } from '@/core/api/client'
import { queryKeys } from '@/core/api/queryClient'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'

interface Project {
  id: string
  name: string
  code: string
  clientName?: string | null
  description?: string | null
  priority: string
  projectType: string
  startDate: string
  endDate?: string | null
  status: string
  budgetedHours: number
  billableHoursBudget: number
  budgetAmount?: number | null
  hourlyRate?: number | null
  managerEmployeeId?: string | null
  managerName?: string | null
  memberCount: number
  taskCount: number
  completedTaskCount: number
  customerId?: string | null
  currency: string
  clientPortalEnabled: boolean
  clientApprovalRequired: boolean
  progressPercent: number
  progressMethod: string
}

interface Customer {
  id: string
  name: string
  isActive: boolean
}

interface ProjectTypeOption {
  id: string
  name: string
  isActive: boolean
}

interface ProjectSummary {
  projectId: string
  budgetedHours: number
  allocatedHours: number
  submittedHours: number
  internallyApprovedHours: number
  clientApprovedHours: number
  billableHours: number
  remainingHours: number
  budgetValue: number
  labourCost: number
  progressPercent: number
  progressMethod: string
}

interface Milestone {
  id: string
  name: string
  dueDate: string
  isCompleted: boolean
}

interface ProjectUpdate {
  id: string
  title: string
  visibility: string
  publishedAt?: string | null
}

interface Requirement {
  id: string
  title: string
  status: string
  estimatedHours: number
  estimatedValue: number
}

interface Feedback {
  id: string
  comment: string
  status: string
  rating?: number | null
}

interface ProjectDocument {
  id: string
  title: string
  fileUrl?: string | null
  clientVisible: boolean
}

interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

interface TaskItem {
  id: string
  title: string
  status: string
  priority: string
  estimateHours?: number
  estimatedHours: number
  actualHours: number
  assigneeName?: string | null
  dueDate?: string | null
}

interface Board {
  projectId: string
  projectName: string
  columns: { status: string; tasks: TaskItem[] }[]
}

interface ProjectMember {
  id: string
  employeeName: string
  employeeCode: string
  role: string
  allocatedHours: number
}

interface Employee {
  id: string
  fullName: string
}

const PRIORITIES = ['Low', 'Medium', 'High', 'Critical']
const PAGE_SIZE = 9

const STATUS_VARIANT: Record<
  string,
  'success' | 'warning' | 'info' | 'muted' | 'destructive' | 'secondary'
> = {
  Draft: 'muted',
  Active: 'success',
  OnHold: 'warning',
  Completed: 'info',
  Cancelled: 'destructive',
}

const PRIORITY_VARIANT: Record<string, 'muted' | 'info' | 'warning' | 'destructive'> = {
  Low: 'muted',
  Medium: 'info',
  High: 'warning',
  Critical: 'destructive',
}

const labelize = (value: string) => value.replace(/([a-z])([A-Z])/g, '$1 $2')

const formatDate = (value?: string | null) => {
  if (!value) return 'â€”'
  const parsed = new Date(value)
  return Number.isNaN(parsed.getTime()) ? 'â€”' : parsed.toLocaleDateString()
}

const todayIso = () => new Date().toISOString().slice(0, 10)

const emptyForm = () => ({
  name: '',
  code: '',
  clientName: '',
  customerId: '',
  description: '',
  projectType: 'Fixed',
  priority: 'Medium',
  startDate: todayIso(),
  endDate: '',
  budgetedHours: '40',
  billableHoursBudget: '40',
  currency: 'USD',
  clientPortalEnabled: false,
  clientApprovalRequired: false,
  managerEmployeeId: '',
})

export default function ProjectsListPage() {
  const { can } = usePermissions()
  const { success, error } = useNotification()
  const queryClient = useQueryClient()

  const [search, setSearch] = useState('')
  const [appliedSearch, setAppliedSearch] = useState('')
  const [page, setPage] = useState(1)
  const [detailId, setDetailId] = useState<string | null>(null)
  const [createOpen, setCreateOpen] = useState(false)
  const [form, setForm] = useState(emptyForm)

  useEffect(() => {
    const timer = setTimeout(() => {
      setAppliedSearch(search)
      setPage(1)
    }, 300)
    return () => clearTimeout(timer)
  }, [search])

  const { data: projects, isLoading } = useQuery({
    queryKey: queryKeys.projects.all.concat(appliedSearch, page),
    queryFn: () => {
      const query = new URLSearchParams({ page: String(page), pageSize: String(PAGE_SIZE) })
      if (appliedSearch.trim()) query.set('search', appliedSearch.trim())
      return apiClient.get<PagedResult<Project>>(`/projects?${query.toString()}`)
    },
  })

  const { data: board, isLoading: isBoardLoading } = useQuery({
    queryKey: queryKeys.projects.tasks(detailId ?? ''),
    queryFn: () => apiClient.get<Board>(`/projects/${detailId}/board`),
    enabled: Boolean(detailId),
  })

  const { data: members } = useQuery({
    queryKey: queryKeys.projects.members(detailId ?? ''),
    queryFn: () => apiClient.get<ProjectMember[]>(`/projects/${detailId}/members`),
    enabled: Boolean(detailId),
  })

  const { data: employees } = useQuery({
    queryKey: queryKeys.employees.list({ pageSize: 200 }),
    queryFn: () => apiClient.get<PagedResult<Employee>>('/employees?page=1&pageSize=200'),
    enabled: createOpen,
  })

  const { data: customers } = useQuery({
    queryKey: ['customers', 'project-options'],
    queryFn: () =>
      apiClient.get<PagedResult<Customer>>('/communication/customers?page=1&pageSize=200'),
    enabled: createOpen,
  })

  const { data: projectTypes = [] } = useQuery({
    queryKey: queryKeys.projects.types(true),
    queryFn: () => apiClient.get<ProjectTypeOption[]>('/projects/types?activeOnly=true'),
    enabled: createOpen,
  })

  const { data: summary } = useQuery({
    queryKey: ['projects', detailId ?? '', 'summary'],
    queryFn: () => apiClient.get<ProjectSummary>(`/projects/${detailId}/summary`),
    enabled: Boolean(detailId),
  })

  const { data: milestones } = useQuery({
    queryKey: ['projects', detailId ?? '', 'milestones'],
    queryFn: () => apiClient.get<Milestone[]>(`/projects/${detailId}/milestones`),
    enabled: Boolean(detailId),
  })

  const { data: projectUpdates } = useQuery({
    queryKey: ['projects', detailId ?? '', 'updates'],
    queryFn: () => apiClient.get<ProjectUpdate[]>(`/projects/${detailId}/updates`),
    enabled: Boolean(detailId),
  })

  const { data: requirements } = useQuery({
    queryKey: ['projects', detailId ?? '', 'requirements'],
    queryFn: () => apiClient.get<Requirement[]>(`/projects/${detailId}/requirements`),
    enabled: Boolean(detailId),
  })

  const { data: feedback } = useQuery({
    queryKey: ['projects', detailId ?? '', 'feedback'],
    queryFn: () => apiClient.get<Feedback[]>(`/projects/${detailId}/feedback`),
    enabled: Boolean(detailId),
  })

  const { data: documents } = useQuery({
    queryKey: ['projects', detailId ?? '', 'documents'],
    queryFn: () => apiClient.get<ProjectDocument[]>(`/projects/${detailId}/documents`),
    enabled: Boolean(detailId),
  })

  const createProject = useMutation({
    mutationFn: () =>
      apiClient.post<Project>('/projects', {
        name: form.name.trim(),
        code: form.code.trim(),
        clientName: form.clientName.trim() || null,
        customerId: form.customerId || null,
        description: form.description.trim() || null,
        projectType: form.projectType.trim(),
        priority: form.priority,
        startDate: form.startDate,
        endDate: form.endDate || null,
        budgetedHours: Number(form.budgetedHours) || 0,
        billableHoursBudget: Number(form.billableHoursBudget) || 0,
        currency: form.currency,
        clientPortalEnabled: form.clientPortalEnabled,
        clientApprovalRequired: form.clientApprovalRequired,
        managerEmployeeId: form.managerEmployeeId || null,
      }),
    onSuccess: (project) => {
      success('Project created', `${project.name} was added.`)
      setCreateOpen(false)
      setForm(emptyForm())
      setPage(1)
      queryClient.invalidateQueries({ queryKey: queryKeys.projects.all })
    },
    onError: (err) =>
      error(
        'Could not create project',
        err instanceof ApiError ? err.message : 'Check the form and try again.'
      ),
  })

  const detail = useMemo(
    () => (projects?.items ?? []).find((project) => project.id === detailId),
    [projects, detailId]
  )

  const totalPages = Math.max(1, projects?.totalPages ?? 1)
  const canCreate = can('projects', 'create')

  const canSubmit =
    form.name.trim().length > 0 &&
    form.code.trim().length > 0 &&
    Boolean(form.customerId)

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-7xl space-y-4">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h1 className="text-xs font-bold text-text-strong">Projects</h1>
            <p className="mt-1 text-xs text-text-sub">
              Delivery portfolio, budgets and task progress across the workspace.
            </p>
          </div>
          {canCreate ? (
            <Button onClick={() => setCreateOpen(true)}>
              <Plus className="mr-2 size-4" />
              New Project
            </Button>
          ) : null}
        </div>

        <Card>
          <CardContent className="p-5">
            <div className="flex flex-col gap-3 sm:flex-row sm:items-center">
              <div className="relative flex-1">
                <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-text-soft" />
                <Input
                  className="pl-9"
                  placeholder="Search by name, code or clientâ€¦"
                  value={search}
                  onChange={(event) => setSearch(event.target.value)}
                />
              </div>
              <p className="text-xs text-text-sub">
                {isLoading ? 'Loadingâ€¦' : `${projects?.totalCount ?? 0} projects`}
              </p>
            </div>
          </CardContent>
        </Card>

        <div className="grid grid-cols-1 gap-3 md:grid-cols-2 xl:grid-cols-3">
          {(projects?.items ?? []).map((project) => {
            const progress = project.taskCount
              ? Math.round((project.completedTaskCount / project.taskCount) * 100)
              : 0
            return (
              <Card key={project.id} className="transition-colors hover:border-border-active">
                <CardContent className="space-y-3 p-5">
                  <div className="flex items-start justify-between gap-3">
                    <div className="min-w-0">
                      <p className="truncate text-xs font-semibold text-text-strong">
                        {project.name}
                      </p>
                      <p className="text-[11px] text-text-soft">
                        {project.code}
                        {project.clientName ? ` Â· ${project.clientName}` : ''}
                      </p>
                    </div>
                    <Badge variant={STATUS_VARIANT[project.status] ?? 'muted'}>
                      {labelize(project.status)}
                    </Badge>
                  </div>

                  <div className="flex flex-wrap items-center gap-1.5">
                    <Badge variant={PRIORITY_VARIANT[project.priority] ?? 'muted'}>
                      {project.priority}
                    </Badge>
                    <Badge variant="outline">{project.projectType}</Badge>
                  </div>

                  <div>
                    <div className="mb-1 flex items-center justify-between text-[11px] text-text-sub">
                      <span>
                        {project.completedTaskCount}/{project.taskCount} tasks
                      </span>
                      <span>{progress}%</span>
                    </div>
                    <div className="h-1.5 overflow-hidden rounded-full bg-bg-card-hover">
                      <div
                        className="h-full rounded-full bg-gradient-to-r from-sky-500 to-emerald-500"
                        style={{ width: `${progress}%` }}
                      />
                    </div>
                  </div>

                  <div className="flex flex-wrap items-center gap-3 text-[11px] text-text-sub">
                    <span className="inline-flex items-center gap-1">
                      <Users className="size-3" /> {project.memberCount}
                    </span>
                    <span className="inline-flex items-center gap-1">
                      <CalendarDays className="size-3" /> {formatDate(project.startDate)}
                    </span>
                    <span className="truncate">{project.managerName ?? 'No manager'}</span>
                  </div>

                  <Button
                    variant="outline"
                    size="sm"
                    className="w-full"
                    onClick={() => setDetailId(project.id)}
                  >
                    Open project
                  </Button>
                </CardContent>
              </Card>
            )
          })}
        </div>

        {!isLoading && (projects?.items?.length ?? 0) === 0 ? (
          <Card>
            <CardContent className="flex flex-col items-center gap-2 p-10 text-center">
              <FolderKanban className="size-6 text-text-soft" />
              <p className="text-xs text-text-sub">No projects match the current search.</p>
            </CardContent>
          </Card>
        ) : null}

        <div className="flex items-center justify-between">
          <p className="text-xs text-text-sub">
            Page {projects?.page ?? page} of {totalPages}
          </p>
          <div className="flex gap-2">
            <Button
              variant="outline"
              size="sm"
              disabled={page <= 1}
              onClick={() => setPage((current) => Math.max(1, current - 1))}
            >
              Previous
            </Button>
            <Button
              variant="outline"
              size="sm"
              disabled={page >= totalPages}
              onClick={() => setPage((current) => Math.min(totalPages, current + 1))}
            >
              Next
            </Button>
          </div>
        </div>
      </div>

      {/* Project detail */}
      <Dialog open={Boolean(detailId)} onOpenChange={(open) => !open && setDetailId(null)}>
        <DialogContent className="max-w-3xl">
          <DialogHeader>
            <DialogTitle>{detail?.name ?? 'Project'}</DialogTitle>
            <DialogDescription>
              {detail ? `${detail.code} Â· ${labelize(detail.status)} Â· ${detail.projectType}` : ''}
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-4">
            {detail ? (
              <>
                <div className="grid grid-cols-2 gap-3 sm:grid-cols-4">
                  {[
                    { label: 'Manager', value: detail.managerName ?? 'â€”' },
                    { label: 'Members', value: String(detail.memberCount) },
                    { label: 'Budgeted hours', value: `${detail.budgetedHours}h` },
                    { label: 'Billed hours', value: `${detail.billableHoursBudget}h` },
                    { label: 'Start', value: formatDate(detail.startDate) },
                    { label: 'End', value: formatDate(detail.endDate) },
                    { label: 'Priority', value: detail.priority },
                    {
                      label: 'Budget',
                      value: detail.budgetAmount != null ? `$${detail.budgetAmount}` : 'â€”',
                    },
                  ].map((item) => (
                    <div key={item.label}>
                      <p className="text-[10px] uppercase tracking-wide text-text-soft">
                        {item.label}
                      </p>
                      <p className="truncate text-xs text-text-strong">{item.value}</p>
                    </div>
                  ))}
                </div>

                {detail.description ? (
                  <p className="text-xs text-text-sub">{detail.description}</p>
                ) : null}

                {summary ? (
                  <div className="grid grid-cols-2 gap-2 sm:grid-cols-4">
                    {[
                      ['Budget', `${summary.remainingHours.toFixed(1)}h remaining`],
                      ['Submitted', `${summary.submittedHours.toFixed(1)}h`],
                      ['Internal approved', `${summary.internallyApprovedHours.toFixed(1)}h`],
                      ['Client approved', `${summary.clientApprovedHours.toFixed(1)}h`],
                    ].map(([label, value]) => (
                      <div key={label} className="rounded-lg border border-border bg-bg-card-hover/20 p-3">
                        <p className="text-[10px] text-text-soft">{label}</p>
                        <p className="text-xs font-semibold text-text-strong">{value}</p>
                      </div>
                    ))}
                  </div>
                ) : null}

                <Separator />

                <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
                  <div>
                    <h3 className="mb-2 text-xs font-semibold text-text-strong">Milestones</h3>
                    <ul className="space-y-1 text-[11px] text-text-sub">
                      {(milestones ?? []).slice(0, 4).map((milestone) => (
                        <li key={milestone.id} className="rounded-md border border-border px-2 py-1.5">
                          {milestone.name} · {formatDate(milestone.dueDate)}
                          {milestone.isCompleted ? ' · Complete' : ''}
                        </li>
                      ))}
                      {!milestones?.length ? <li className="text-text-soft">No milestones.</li> : null}
                    </ul>
                  </div>
                  <div>
                    <h3 className="mb-2 text-xs font-semibold text-text-strong">Client collaboration</h3>
                    <p className="text-[11px] text-text-sub">
                      {(projectUpdates ?? []).length} updates · {(requirements ?? []).length} requirements · {(feedback ?? []).length} feedback · {(documents ?? []).length} documents
                    </p>
                    {(requirements ?? []).slice(0, 3).map((item) => (
                      <p key={item.id} className="mt-1 text-[11px] text-text-sub">
                        {item.title} · {item.status}
                      </p>
                    ))}
                    {(feedback ?? []).slice(0, 2).map((item) => (
                      <p key={item.id} className="mt-1 text-[11px] text-text-sub">
                        Feedback: {item.status}
                      </p>
                    ))}
                  </div>
                </div>

                <div>
                  <h3 className="mb-2 text-xs font-semibold text-text-strong">Team</h3>
                  {(members ?? []).length > 0 ? (
                    <ul className="flex flex-wrap gap-2">
                      {(members ?? []).map((member) => (
                        <li
                          key={member.id}
                          className="rounded-md border border-border bg-bg-card-hover/30 px-2.5 py-1.5 text-[11px] text-text-sub"
                        >
                          <span className="font-medium text-text-strong">
                            {member.employeeName}
                          </span>{' '}
                          Â· {member.role} Â· {member.allocatedHours}h
                        </li>
                      ))}
                    </ul>
                  ) : (
                    <p className="text-xs text-text-soft">No team members assigned.</p>
                  )}
                </div>

                <div>
                  <h3 className="mb-2 text-xs font-semibold text-text-strong">Task board</h3>
                  {isBoardLoading ? (
                    <p className="text-xs text-text-soft">Loading boardâ€¦</p>
                  ) : (
                    <div className="grid grid-cols-1 gap-2 sm:grid-cols-3 lg:grid-cols-5">
                      {(board?.columns ?? []).map((column) => (
                        <div
                          key={column.status}
                          className="rounded-lg border border-border bg-bg-card-hover/20 p-2"
                        >
                          <p className="mb-1.5 flex items-center justify-between text-[10px] font-semibold uppercase tracking-wide text-text-soft">
                            {labelize(column.status)}
                            <span>{column.tasks.length}</span>
                          </p>
                          <ul className="space-y-1.5">
                            {column.tasks.map((task) => (
                              <li
                                key={task.id}
                                className="rounded-md border border-border bg-card p-2 text-[11px] text-text-sub"
                              >
                                <p className="font-medium text-text-strong">{task.title}</p>
                                {task.assigneeName ? <p>{task.assigneeName}</p> : null}
                              </li>
                            ))}
                            {column.tasks.length === 0 ? (
                              <li className="text-[10px] text-text-soft">Empty</li>
                            ) : null}
                          </ul>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              </>
            ) : (
              <p className="py-6 text-center text-xs text-text-soft">Loading projectâ€¦</p>
            )}
          </div>
        </DialogContent>
      </Dialog>

      {/* Create project */}
      <Dialog
        open={createOpen}
        onOpenChange={(open) => {
          setCreateOpen(open)
          if (!open) setForm(emptyForm())
        }}
      >
        <DialogContent className="max-w-2xl">
          <DialogHeader>
            <DialogTitle>New Project</DialogTitle>
            <DialogDescription>Set up the delivery basics; details can be edited later.</DialogDescription>
          </DialogHeader>

          <form
            className="space-y-3"
            onSubmit={(event) => {
              event.preventDefault()
              if (canSubmit) createProject.mutate()
            }}
          >
            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
              <div className="space-y-1.5">
                <Label htmlFor="name">Project name *</Label>
                <Input
                  id="name"
                  value={form.name}
                  onChange={(event) => setForm({ ...form, name: event.target.value })}
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="code">Code *</Label>
                <Input
                  id="code"
                  value={form.code}
                  onChange={(event) => setForm({ ...form, code: event.target.value.toUpperCase() })}
                  placeholder="PRJ-001"
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="clientName">Client</Label>
                <Input
                  id="clientName"
                  value={form.clientName}
                  onChange={(event) => setForm({ ...form, clientName: event.target.value })}
                />
              </div>
              <div className="space-y-1.5 sm:col-span-2">
                <Label htmlFor="customer">Customer *</Label>
                <select
                  id="customer"
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={form.customerId}
                  onChange={(event) => setForm({ ...form, customerId: event.target.value })}
                >
                  <option value="">Select customer</option>
                  {(customers?.items ?? []).filter((customer) => customer.isActive).map((customer) => (
                    <option key={customer.id} value={customer.id}>
                      {customer.name}
                    </option>
                  ))}
                </select>
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="projectType">Project type</Label>
                <select
                  id="projectType"
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={form.projectType}
                  onChange={(event) => setForm({ ...form, projectType: event.target.value })}
                  required
                >
                  <option value="">Select project type</option>
                  {projectTypes.map((type) => (
                    <option key={type.id} value={type.name}>
                      {type.name}
                    </option>
                  ))}
                </select>
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="priority">Priority</Label>
                <select
                  id="priority"
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={form.priority}
                  onChange={(event) => setForm({ ...form, priority: event.target.value })}
                >
                  {PRIORITIES.map((priority) => (
                    <option key={priority} value={priority}>
                      {priority}
                    </option>
                  ))}
                </select>
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="manager">Manager</Label>
                <select
                  id="manager"
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={form.managerEmployeeId}
                  onChange={(event) => setForm({ ...form, managerEmployeeId: event.target.value })}
                >
                  <option value="">Not assigned</option>
                  {(employees?.items ?? []).map((employee) => (
                    <option key={employee.id} value={employee.id}>
                      {employee.fullName}
                    </option>
                  ))}
                </select>
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="startDate">Start date *</Label>
                <Input
                  id="startDate"
                  type="date"
                  value={form.startDate}
                  onChange={(event) => setForm({ ...form, startDate: event.target.value })}
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="endDate">End date</Label>
                <Input
                  id="endDate"
                  type="date"
                  value={form.endDate}
                  onChange={(event) => setForm({ ...form, endDate: event.target.value })}
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="budgetedHours">Budgeted hours</Label>
                <Input
                  id="budgetedHours"
                  type="number"
                  min={0}
                  value={form.budgetedHours}
                  onChange={(event) => setForm({ ...form, budgetedHours: event.target.value })}
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="billableHours">Billable hours</Label>
                <Input
                  id="billableHours"
                  type="number"
                  min={0}
                  value={form.billableHoursBudget}
                  onChange={(event) =>
                    setForm({ ...form, billableHoursBudget: event.target.value })
                  }
                />
              </div>
            </div>

            <div className="space-y-1.5">
              <Label htmlFor="description">Description</Label>
              <textarea
                id="description"
                rows={3}
                className="w-full rounded-md border border-input bg-background px-3 py-2 text-xs text-foreground placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring"
                value={form.description}
                onChange={(event) => setForm({ ...form, description: event.target.value })}
              />
            </div>

            <DialogFooter>
              <Button
                type="button"
                variant="outline"
                onClick={() => setCreateOpen(false)}
                disabled={createProject.isPending}
              >
                Cancel
              </Button>
              <Button type="submit" disabled={!canSubmit || createProject.isPending}>
                {createProject.isPending ? 'Creatingâ€¦' : 'Create project'}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    </div>
  )
}




