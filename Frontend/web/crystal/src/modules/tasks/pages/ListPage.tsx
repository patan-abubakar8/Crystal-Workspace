import { useEffect, useMemo, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { CircleCheck, Plus, Search } from 'lucide-react'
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
} from '@/components/ui'
import { apiClient, ApiError } from '@/core/api/client'
import { queryKeys } from '@/core/api/queryClient'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'

interface TaskItem {
  id: string
  projectId: string
  projectName: string
  title: string
  description?: string | null
  status: string
  priority: string
  estimatedHours: number
  actualHours: number
  assigneeName?: string | null
  dueDate?: string | null
}

interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

interface ProjectOption {
  id: string
  name: string
}

interface EmployeeOption {
  id: string
  fullName: string
}

const STATUSES = ['Todo', 'InProgress', 'InReview', 'Done', 'Blocked']
const PRIORITIES = ['Low', 'Medium', 'High', 'Critical']
const PAGE_SIZE = 10

const STATUS_VARIANT: Record<
  string,
  'muted' | 'info' | 'warning' | 'success' | 'destructive'
> = {
  Todo: 'muted',
  InProgress: 'info',
  InReview: 'warning',
  Done: 'success',
  Blocked: 'destructive',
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

const emptyForm = () => ({
  projectId: '',
  title: '',
  description: '',
  status: 'Todo',
  priority: 'Medium',
  estimatedHours: '4',
  assigneeId: '',
  dueDate: '',
})

export default function TasksListPage() {
  const { can } = usePermissions()
  const { success, error } = useNotification()
  const queryClient = useQueryClient()

  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState('')
  const [priorityFilter, setPriorityFilter] = useState('')
  const [projectFilter, setProjectFilter] = useState('')
  const [page, setPage] = useState(1)

  const [createOpen, setCreateOpen] = useState(false)
  const [form, setForm] = useState(emptyForm)

  useEffect(() => {
    setPage(1)
  }, [search, statusFilter, priorityFilter, projectFilter])

  const { data: tasks, isLoading } = useQuery({
    queryKey: queryKeys.projects.all.concat('tasks', projectFilter),
    queryFn: () => {
      const query = new URLSearchParams({ page: '1', pageSize: '200' })
      if (projectFilter) query.set('projectId', projectFilter)
      return apiClient.get<PagedResult<TaskItem>>(`/projects/tasks?${query.toString()}`)
    },
  })

  const { data: projects } = useQuery({
    queryKey: queryKeys.projects.all.concat('options'),
    queryFn: () => apiClient.get<PagedResult<ProjectOption>>('/projects?page=1&pageSize=200'),
  })

  const { data: employees } = useQuery({
    queryKey: queryKeys.employees.list({ pageSize: 200 }),
    queryFn: () => apiClient.get<PagedResult<EmployeeOption>>('/employees?page=1&pageSize=200'),
    enabled: createOpen,
  })

  const filtered = useMemo(() => {
    const term = search.trim().toLowerCase()
    return (tasks?.items ?? []).filter((task) => {
      if (term && !task.title.toLowerCase().includes(term)) return false
      if (statusFilter && task.status !== statusFilter) return false
      if (priorityFilter && task.priority !== priorityFilter) return false
      return true
    })
  }, [tasks?.items, search, statusFilter, priorityFilter])

  const totalPages = Math.max(1, Math.ceil(filtered.length / PAGE_SIZE))
  const visible = filtered.slice((page - 1) * PAGE_SIZE, page * PAGE_SIZE)

  const updateStatus = useMutation({
    mutationFn: ({ id, status }: { id: string; status: string }) =>
      apiClient.patch<TaskItem>(`/projects/tasks/${id}/status`, { status }),
    onSuccess: (task) => {
      success('Task updated', `${task.title} is now ${labelize(task.status)}.`)
      queryClient.invalidateQueries({ queryKey: queryKeys.projects.all })
    },
    onError: (err) =>
      error('Could not update task', err instanceof ApiError ? err.message : 'Try again.'),
  })

  const createTask = useMutation({
    mutationFn: () =>
      apiClient.post<TaskItem>(`/projects/${form.projectId}/tasks`, {
        parentTaskId: null,
        title: form.title.trim(),
        description: form.description.trim() || null,
        status: form.status,
        priority: form.priority,
        estimatedHours: Number(form.estimatedHours) || 0,
        assignedToEmployeeId: form.assigneeId || null,
        dueDate: form.dueDate || null,
      }),
    onSuccess: (task) => {
      success('Task created', task.title)
      setCreateOpen(false)
      setForm(emptyForm())
      queryClient.invalidateQueries({ queryKey: queryKeys.projects.all })
    },
    onError: (err) =>
      error('Could not create task', err instanceof ApiError ? err.message : 'Check the form.'),
  })

  const canManage = can('projects', 'update')
  const canCreate = can('projects', 'create')
  const canSubmit = Boolean(form.projectId && form.title.trim())

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-7xl space-y-4">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h1 className="text-xs font-bold text-text-strong">Tasks</h1>
            <p className="mt-1 text-xs text-text-sub">
              Everything in flight across projects, with status and ownership.
            </p>
          </div>
          {canCreate ? (
            <Button onClick={() => setCreateOpen(true)}>
              <Plus className="mr-2 size-4" />
              New Task
            </Button>
          ) : null}
        </div>

        <Card>
          <CardContent className="p-5">
            <div className="flex flex-col gap-3 md:flex-row md:items-center">
              <div className="relative flex-1">
                <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-text-soft" />
                <Input
                  className="pl-9"
                  placeholder="Search tasksâ€¦"
                  value={search}
                  onChange={(event) => setSearch(event.target.value)}
                />
              </div>
              <select
                className="h-10 rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={projectFilter}
                onChange={(event) => setProjectFilter(event.target.value)}
              >
                <option value="">All projects</option>
                {(projects?.items ?? []).map((project) => (
                  <option key={project.id} value={project.id}>
                    {project.name}
                  </option>
                ))}
              </select>
              <select
                className="h-10 rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={statusFilter}
                onChange={(event) => setStatusFilter(event.target.value)}
              >
                <option value="">All statuses</option>
                {STATUSES.map((status) => (
                  <option key={status} value={status}>
                    {labelize(status)}
                  </option>
                ))}
              </select>
              <select
                className="h-10 rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={priorityFilter}
                onChange={(event) => setPriorityFilter(event.target.value)}
              >
                <option value="">All priorities</option>
                {PRIORITIES.map((priority) => (
                  <option key={priority} value={priority}>
                    {priority}
                  </option>
                ))}
              </select>
            </div>
          </CardContent>
        </Card>

        <Card>
          <div className="flex items-center justify-between border-b border-border px-5 py-3">
            <div className="flex items-center gap-2 text-xs text-text-sub">
              <CircleCheck className="size-4" />
              {isLoading ? 'Loading tasksâ€¦' : `${filtered.length} tasks`}
            </div>
          </div>

          <div className="overflow-x-auto">
            <table className="w-full min-w-[860px] text-left text-xs">
              <thead>
                <tr className="border-b border-border text-[11px] uppercase tracking-wide text-text-soft">
                  <th className="px-5 py-3 font-semibold">Task</th>
                  <th className="px-5 py-3 font-semibold">Project</th>
                  <th className="px-5 py-3 font-semibold">Assignee</th>
                  <th className="px-5 py-3 font-semibold">Priority</th>
                  <th className="px-5 py-3 font-semibold">Due</th>
                  <th className="px-5 py-3 font-semibold">Hours</th>
                  <th className="px-5 py-3 font-semibold">Status</th>
                </tr>
              </thead>
              <tbody>
                {visible.map((task) => (
                  <tr
                    key={task.id}
                    className="border-b border-border/60 transition-colors last:border-0 hover:bg-bg-card-hover/50"
                  >
                    <td className="px-5 py-3">
                      <p className="font-medium text-text-strong">{task.title}</p>
                      {task.description ? (
                        <p className="max-w-xs truncate text-[11px] text-text-soft">
                          {task.description}
                        </p>
                      ) : null}
                    </td>
                    <td className="px-5 py-3 text-text-sub">{task.projectName}</td>
                    <td className="px-5 py-3 text-text-sub">{task.assigneeName ?? 'Unassigned'}</td>
                    <td className="px-5 py-3">
                      <Badge variant={PRIORITY_VARIANT[task.priority] ?? 'muted'}>
                        {task.priority}
                      </Badge>
                    </td>
                    <td className="px-5 py-3 text-text-sub">{formatDate(task.dueDate)}</td>
                    <td className="px-5 py-3 text-text-sub">
                      {task.actualHours}h / {task.estimatedHours}h
                    </td>
                    <td className="px-5 py-3">
                      {canManage ? (
                        <select
                          className="h-8 rounded-md border border-input bg-background px-2 text-xs text-foreground"
                          value={task.status}
                          disabled={updateStatus.isPending}
                          onChange={(event) =>
                            updateStatus.mutate({ id: task.id, status: event.target.value })
                          }
                        >
                          {STATUSES.map((status) => (
                            <option key={status} value={status}>
                              {labelize(status)}
                            </option>
                          ))}
                        </select>
                      ) : (
                        <Badge variant={STATUS_VARIANT[task.status] ?? 'muted'}>
                          {labelize(task.status)}
                        </Badge>
                      )}
                    </td>
                  </tr>
                ))}

                {!isLoading && visible.length === 0 ? (
                  <tr>
                    <td colSpan={7} className="px-5 py-10 text-center text-xs text-text-soft">
                      No tasks match the current filters.
                    </td>
                  </tr>
                ) : null}
              </tbody>
            </table>
          </div>

          <div className="flex flex-col items-center justify-between gap-3 border-t border-border px-5 py-3 sm:flex-row">
            <p className="text-xs text-text-sub">
              Page {page} of {totalPages}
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
        </Card>
      </div>

      <Dialog
        open={createOpen}
        onOpenChange={(open) => {
          setCreateOpen(open)
          if (!open) setForm(emptyForm())
        }}
      >
        <DialogContent>
          <DialogHeader>
            <DialogTitle>New Task</DialogTitle>
            <DialogDescription>Add a task to one of your projects.</DialogDescription>
          </DialogHeader>

          <form
            className="space-y-3"
            onSubmit={(event) => {
              event.preventDefault()
              if (canSubmit) createTask.mutate()
            }}
          >
            <div className="space-y-1.5">
              <Label htmlFor="projectId">Project *</Label>
              <select
                id="projectId"
                className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={form.projectId}
                onChange={(event) => setForm({ ...form, projectId: event.target.value })}
              >
                <option value="">Select project</option>
                {(projects?.items ?? []).map((project) => (
                  <option key={project.id} value={project.id}>
                    {project.name}
                  </option>
                ))}
              </select>
            </div>

            <div className="space-y-1.5">
              <Label htmlFor="title">Title *</Label>
              <Input
                id="title"
                value={form.title}
                onChange={(event) => setForm({ ...form, title: event.target.value })}
              />
            </div>

            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
              <div className="space-y-1.5">
                <Label htmlFor="status">Status</Label>
                <select
                  id="status"
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={form.status}
                  onChange={(event) => setForm({ ...form, status: event.target.value })}
                >
                  {STATUSES.map((status) => (
                    <option key={status} value={status}>
                      {labelize(status)}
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
                <Label htmlFor="assignee">Assignee</Label>
                <select
                  id="assignee"
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={form.assigneeId}
                  onChange={(event) => setForm({ ...form, assigneeId: event.target.value })}
                >
                  <option value="">Unassigned</option>
                  {(employees?.items ?? []).map((employee) => (
                    <option key={employee.id} value={employee.id}>
                      {employee.fullName}
                    </option>
                  ))}
                </select>
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="estimatedHours">Estimated hours</Label>
                <Input
                  id="estimatedHours"
                  type="number"
                  min={0}
                  value={form.estimatedHours}
                  onChange={(event) => setForm({ ...form, estimatedHours: event.target.value })}
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="dueDate">Due date</Label>
                <Input
                  id="dueDate"
                  type="date"
                  value={form.dueDate}
                  onChange={(event) => setForm({ ...form, dueDate: event.target.value })}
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
                disabled={createTask.isPending}
              >
                Cancel
              </Button>
              <Button type="submit" disabled={!canSubmit || createTask.isPending}>
                {createTask.isPending ? 'Creatingâ€¦' : 'Create task'}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    </div>
  )
}




