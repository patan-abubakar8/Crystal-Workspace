import { useContext, useMemo, useState } from 'react'
import { createPortal } from 'react-dom'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { CalendarDays, Check, FolderKanban, Pencil, Plus, RefreshCw, Search, X } from 'lucide-react'
import {
  Badge,
  Button,
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  Input,
  Label,
} from '@/components/ui'
import { cn } from '@/lib/utils'
import { apiClient, ApiError } from '@/core/api/client'
import { queryKeys } from '@/core/api/queryClient'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'
import { PageHeaderContext } from '@/components/layout/PageHeaderContext'

interface LeaveType {
  id: string
  name: string
  code: string
  isPaid: boolean
  requiresApproval: boolean
  maxDaysPerRequest: number | null
  carryForward: boolean
  color: string
  isActive: boolean
}

interface LeaveTypeForm {
  name: string
  code: string
  isPaid: boolean
  requiresApproval: boolean
  maxDaysPerRequest: string
  carryForward: boolean
  color: string
  isActive: boolean
}

const EMPTY_FORM: LeaveTypeForm = {
  name: '',
  code: '',
  isPaid: true,
  requiresApproval: true,
  maxDaysPerRequest: '',
  carryForward: false,
  color: '#10b981',
  isActive: true,
}

interface ProjectTypeOption {
  id: string
  name: string
  isActive: boolean
}

function ProjectTypesPanel({ canManage }: { canManage: boolean }) {
  const { success, error } = useNotification()
  const queryClient = useQueryClient()
  const [dialogOpen, setDialogOpen] = useState(false)
  const [editingType, setEditingType] = useState<ProjectTypeOption | null>(null)
  const [name, setName] = useState('')
  const [isActive, setIsActive] = useState(true)
  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState<'all' | 'active' | 'inactive'>('all')
  const { data: projectTypes = [], isLoading, isError, refetch } = useQuery({
    queryKey: queryKeys.projects.types(),
    queryFn: () => apiClient.get<ProjectTypeOption[]>('/projects/types'),
  })

  const saveProjectType = useMutation({
    mutationFn: () => editingType
      ? apiClient.put<ProjectTypeOption>(`/projects/types/${editingType.id}`, { name: name.trim(), isActive })
      : apiClient.post<ProjectTypeOption>('/projects/types', { name: name.trim() }),
    onSuccess: () => {
      success(
        editingType ? 'Project type updated' : 'Project type created',
        editingType ? 'The project type changes have been saved.' : 'The new project type is ready to use.'
      )
      setDialogOpen(false)
      setEditingType(null)
      setName('')
      setIsActive(true)
      queryClient.invalidateQueries({ queryKey: queryKeys.projects.types() })
      queryClient.invalidateQueries({ queryKey: queryKeys.projects.types(true) })
    },
    onError: (err) =>
      error(
        'Could not save project type',
        err instanceof ApiError ? err.message : 'Check the details and try again.'
      ),
  })

  const visibleTypes = useMemo(() => projectTypes
    .filter((type) => {
      const matchesSearch = type.name.toLowerCase().includes(search.trim().toLowerCase())
      const matchesStatus = statusFilter === 'all' ||
        (statusFilter === 'active' ? type.isActive : !type.isActive)
      return matchesSearch && matchesStatus
    })
    .sort((a, b) => a.name.localeCompare(b.name)), [projectTypes, search, statusFilter])

  const openCreateDialog = () => {
    setEditingType(null)
    setName('')
    setIsActive(true)
    setDialogOpen(true)
  }

  const openEditDialog = (type: ProjectTypeOption) => {
    setEditingType(type)
    setName(type.name)
    setIsActive(type.isActive)
    setDialogOpen(true)
  }

  return (
    <>
      <div className="flex min-h-full flex-col gap-4">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h2 className="text-lg font-medium tracking-tight text-text-strong">Project Types</h2>
            <p className="mt-1 text-xs text-text-sub">Configure the project types available in your workspace.</p>
          </div>
          <div className="flex flex-col gap-2 sm:flex-row sm:items-center">
            <div className="relative w-full sm:w-64">
              <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-text-soft" />
              <Input value={search} onChange={(event) => setSearch(event.target.value)} placeholder="Search project types..." aria-label="Search project types" className="h-9 rounded-md border-border bg-bg-surface pl-9" />
            </div>
            {canManage ? (
              <Button size="sm" onClick={openCreateDialog}>
                <Plus className="mr-1.5 size-4" />
                Create Project Type
              </Button>
            ) : null}
          </div>
        </div>

        <div className="flex items-center gap-2" role="group" aria-label="Filter project types">
          {(['all', 'active', 'inactive'] as const).map((filter) => (
            <button
              key={filter}
              type="button"
              aria-pressed={statusFilter === filter}
              onClick={() => setStatusFilter(filter)}
              className={cn(
                'rounded-full px-3 py-1.5 text-xs font-normal capitalize transition-colors',
                statusFilter === filter ? 'bg-primary-light text-primary' : 'text-text-sub hover:bg-bg-card-hover hover:text-text-strong'
              )}
            >
              {filter}
            </button>
          ))}
        </div>

        <div className="border-b border-border" />

        {isLoading ? (
          <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 xl:grid-cols-3">
            {[0, 1, 2].map((item) => <div key={item} className="h-[180px] animate-pulse rounded-3xl border border-border bg-bg-card" />)}
          </div>
        ) : isError ? (
          <div className="rounded-2xl border border-border bg-bg-card p-10 text-center">
            <p className="text-sm font-medium text-text-strong">Could not load project types</p>
            <p className="mt-1 text-xs text-text-sub">Check the API connection and try again.</p>
            <Button variant="outline" className="mt-3" onClick={() => refetch()}>
              <RefreshCw className="mr-1.5 size-4" />
              Retry
            </Button>
          </div>
        ) : visibleTypes.length === 0 ? (
          <div className="rounded-2xl border border-dashed border-border bg-bg-card px-5 py-14 text-center">
            <FolderKanban className="mx-auto size-8 text-text-disabled" />
            <p className="mt-3 text-sm font-medium text-text-strong">{projectTypes.length === 0 ? 'No project types yet' : 'No project types found'}</p>
            <p className="mt-1 text-xs text-text-sub">{projectTypes.length === 0 ? 'Add a project type to make it available when creating projects.' : 'Try a different search or status filter.'}</p>
            {canManage && projectTypes.length === 0 ? (
              <Button className="mt-4" onClick={openCreateDialog}>
                <Plus className="mr-2 size-4" />
                Add the first project type
              </Button>
            ) : null}
          </div>
        ) : (
          <div className="grid min-w-0 grid-cols-1 gap-x-8 gap-y-8 sm:grid-cols-2 xl:grid-cols-3">
            {visibleTypes.map((type) => (
              <article key={type.id} className="group relative isolate mx-auto flex min-h-[180px] w-full max-w-[360px] flex-col overflow-hidden rounded-3xl border border-border bg-bg-card p-5 shadow-[0_8px_28px_-10px_rgba(15,23,42,0.12)] transition-all duration-300 hover:-translate-y-1 hover:shadow-[0_20px_44px_-14px_rgba(15,23,42,0.2)]">
                <span aria-hidden="true" className="absolute inset-x-0 top-0 h-1 bg-primary" />
                <div className="flex items-start justify-between gap-3">
                  <div className="flex min-w-0 items-center gap-3">
                    <span className="grid size-11 shrink-0 place-items-center rounded-2xl bg-primary-light text-primary">
                      <FolderKanban className="size-5" />
                    </span>
                    <h3 className="truncate text-base font-normal text-text-strong">{type.name}</h3>
                  </div>
                  <Badge variant={type.isActive ? 'success' : 'muted'}>{type.isActive ? 'Active' : 'Inactive'}</Badge>
                </div>
                {canManage ? (
                  <div className="mt-auto flex justify-end border-t border-border pt-3">
                    <Button variant="ghost" size="sm" onClick={() => openEditDialog(type)} aria-label={`Edit ${type.name}`} className="text-primary">
                      <Pencil className="mr-1.5 size-4" />
                      Edit
                    </Button>
                  </div>
                ) : null}
              </article>
            ))}
          </div>
        )}
      </div>

      <Dialog
        open={dialogOpen}
        onOpenChange={(open) => {
          setDialogOpen(open)
          if (!open) {
            setEditingType(null)
            setName('')
            setIsActive(true)
          }
        }}
      >
        <DialogContent className="max-w-lg">
          <DialogHeader>
            <DialogTitle>{editingType ? 'Edit project type' : 'Add project type'}</DialogTitle>
            <DialogDescription>Set a project type employees can use when creating projects.</DialogDescription>
          </DialogHeader>
          <div className="space-y-1.5">
            <Label htmlFor="project-type-name">Name</Label>
            <Input id="project-type-name" value={name} onChange={(event) => setName(event.target.value)} placeholder="Fixed-price" maxLength={100} />
          </div>
          {editingType ? (
            <ToggleField checked={isActive} label="Active" onChange={setIsActive} />
          ) : null}
          <DialogFooter>
            <Button variant="outline" onClick={() => setDialogOpen(false)}>
              <X className="mr-1.5 size-4" />
              Cancel
            </Button>
            <Button onClick={() => saveProjectType.mutate()} disabled={!name.trim() || saveProjectType.isPending}>
              <Check className="mr-1.5 size-4" />
              {saveProjectType.isPending ? 'Saving…' : editingType ? 'Save changes' : 'Create project type'}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </>
  )
}

function ToggleField({
  checked,
  label,
  onChange,
}: {
  checked: boolean
  label: string
  onChange: (checked: boolean) => void
}) {
  return (
    <label className="flex items-center gap-2 text-xs text-text-sub">
      <input
        type="checkbox"
        checked={checked}
        onChange={(event) => onChange(event.target.checked)}
        className="size-4 accent-[hsl(var(--primary))]"
      />
      {label}
    </label>
  )
}

export default function SetupDataPage() {
  const { heading: pageHeaderHost, tabs: pageTabsHost } = useContext(PageHeaderContext)
  const { can } = usePermissions()
  const { success, error } = useNotification()
  const queryClient = useQueryClient()
  const canViewLeaveTypes = can('leave', 'view')
  const canViewProjectTypes = can('projects', 'view')
  const canManageLeaveTypes = can('leave', 'manage')
  const canManageProjectTypes = can('projects', 'manage')

  const [requestedTab, setRequestedTab] = useState<'leave' | 'projects'>('leave')
  const [dialogOpen, setDialogOpen] = useState(false)
  const [editingId, setEditingId] = useState<string | null>(null)
  const [form, setForm] = useState<LeaveTypeForm>(EMPTY_FORM)
  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState<'all' | 'active' | 'inactive'>('all')
  const activeTab = requestedTab === 'projects'
    ? canViewProjectTypes ? 'projects' : 'leave'
    : canViewLeaveTypes ? 'leave' : 'projects'

  const {
    data: leaveTypes = [],
    isLoading,
    isError,
    refetch,
  } = useQuery({
    queryKey: queryKeys.leaves.types,
    queryFn: () => apiClient.get<LeaveType[]>('/leaves/types'),
    enabled: canViewLeaveTypes && activeTab === 'leave',
  })

  const saveLeaveType = useMutation({
    mutationFn: ({ id, values }: { id: string | null; values: LeaveTypeForm }) => {
      const body = {
        name: values.name.trim(),
        code: values.code.trim().toUpperCase(),
        isPaid: values.isPaid,
        requiresApproval: values.requiresApproval,
        maxDaysPerRequest: values.maxDaysPerRequest
          ? Number(values.maxDaysPerRequest)
          : null,
        carryForward: values.carryForward,
        color: values.color || null,
      }

      return id
        ? apiClient.put<LeaveType>(`/leaves/types/${id}`, {
            ...body,
            isActive: values.isActive,
          })
        : apiClient.post<LeaveType>('/leaves/types', body)
    },
    onSuccess: (_, variables) => {
      success(
        variables.id ? 'Leave type updated' : 'Leave type created',
        variables.id
          ? 'The leave type changes have been saved.'
          : 'The new leave type is ready to use.'
      )
      setDialogOpen(false)
      setEditingId(null)
      setForm(EMPTY_FORM)
      queryClient.invalidateQueries({ queryKey: queryKeys.leaves.types })
    },
    onError: (err) =>
      error(
        'Could not save leave type',
        err instanceof ApiError ? err.message : 'Check the details and try again.'
      ),
  })

  const sortedLeaveTypes = useMemo(
    () => [...leaveTypes].sort((a, b) => a.name.localeCompare(b.name)),
    [leaveTypes]
  )
  const visibleLeaveTypes = useMemo(
    () =>
      sortedLeaveTypes.filter((type) => {
        const matchesSearch = `${type.name} ${type.code}`.toLowerCase().includes(search.trim().toLowerCase())
        const matchesStatus =
          statusFilter === 'all' ||
          (statusFilter === 'active' ? type.isActive : !type.isActive)
        return matchesSearch && matchesStatus
      }),
    [search, sortedLeaveTypes, statusFilter]
  )

  const openCreateDialog = () => {
    setEditingId(null)
    setForm(EMPTY_FORM)
    setDialogOpen(true)
  }

  const openEditDialog = (type: LeaveType) => {
    setEditingId(type.id)
    setForm({
      name: type.name,
      code: type.code,
      isPaid: type.isPaid,
      requiresApproval: type.requiresApproval,
      maxDaysPerRequest: type.maxDaysPerRequest?.toString() ?? '',
      carryForward: type.carryForward,
      color: type.color || EMPTY_FORM.color,
      isActive: type.isActive,
    })
    setDialogOpen(true)
  }

  const updateForm = <K extends keyof LeaveTypeForm>(key: K, value: LeaveTypeForm[K]) => {
    setForm((current) => ({ ...current, [key]: value }))
  }

  const isValid =
    form.name.trim().length > 0 &&
    form.code.trim().length > 0 &&
    (!form.maxDaysPerRequest ||
      (Number.isFinite(Number(form.maxDaysPerRequest)) &&
        Number(form.maxDaysPerRequest) > 0))

  return (
    <div className="min-h-full p-4 md:p-6">
      {pageHeaderHost
        ? createPortal(
            <h1 className="truncate text-lg font-medium tracking-tight text-text-strong">
              Setup Data
            </h1>,
            pageHeaderHost
          )
        : null}
      {pageTabsHost
        ? createPortal(
            <div className="flex items-center gap-2 overflow-x-auto [scrollbar-width:none] [&::-webkit-scrollbar]:hidden" role="tablist" aria-label="Setup data">
              {canViewLeaveTypes ? (
                <button
                  type="button"
                  role="tab"
                  aria-selected={activeTab === 'leave'}
                  onClick={() => setRequestedTab('leave')}
                  className={cn(
                    'shrink-0 rounded-full px-3 py-1.5 text-xs font-normal transition-colors',
                    activeTab === 'leave' ? 'bg-primary-light text-primary' : 'text-text-sub hover:bg-bg-card-hover hover:text-text-strong'
                  )}
                >
                  Leave Types
                </button>
              ) : null}
              {canViewProjectTypes ? (
                <button
                  type="button"
                  role="tab"
                  aria-selected={activeTab === 'projects'}
                  onClick={() => setRequestedTab('projects')}
                  className={cn(
                    'shrink-0 rounded-full px-3 py-1.5 text-xs font-normal transition-colors',
                    activeTab === 'projects' ? 'bg-primary-light text-primary' : 'text-text-sub hover:bg-bg-card-hover hover:text-text-strong'
                  )}
                >
                  Project Types
                </button>
              ) : null}
            </div>,
            pageTabsHost
          )
        : null}
      {activeTab === 'projects' ? (
        <ProjectTypesPanel canManage={canManageProjectTypes} />
      ) : (
      <>
      <div className="flex min-h-full flex-col gap-4">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h2 className="text-lg font-medium tracking-tight text-text-strong">Leave Types</h2>
            <p className="mt-1 text-xs text-text-sub">
              Configure leave options available across your workspace.
            </p>
          </div>
          <div className="flex flex-col gap-2 sm:flex-row sm:items-center">
            <div className="relative w-full sm:w-64">
              <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-text-soft" />
              <Input
                value={search}
                onChange={(event) => setSearch(event.target.value)}
                placeholder="Search leave types..."
                aria-label="Search leave types"
                className="h-9 rounded-md border-border bg-bg-surface pl-9"
              />
            </div>
            {canManageLeaveTypes ? (
              <Button size="sm" onClick={openCreateDialog}>
                <Plus className="mr-1.5 size-4" />
                Create Leave Type
              </Button>
            ) : null}
          </div>
        </div>

        <div className="flex items-center gap-2" role="group" aria-label="Filter leave types">
          {(['all', 'active', 'inactive'] as const).map((filter) => (
            <button
              key={filter}
              type="button"
              aria-pressed={statusFilter === filter}
              onClick={() => setStatusFilter(filter)}
              className={cn(
                'rounded-full px-3 py-1.5 text-xs font-normal capitalize transition-colors',
                statusFilter === filter
                  ? 'bg-primary-light text-primary'
                  : 'text-text-sub hover:bg-bg-card-hover hover:text-text-strong'
              )}
            >
              {filter}
            </button>
          ))}
        </div>

        <div className="border-b border-border" />

        {isLoading ? (
          <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 xl:grid-cols-3">
            {[0, 1, 2].map((item) => (
              <div
                key={item}
                className="h-[270px] animate-pulse rounded-3xl border border-border bg-bg-card"
              />
            ))}
          </div>
        ) : isError ? (
          <div className="rounded-2xl border border-border bg-bg-card p-10 text-center">
            <p className="text-sm font-medium text-text-strong">Could not load leave types</p>
            <p className="mt-1 text-xs text-text-sub">Check the API connection and try again.</p>
            <Button variant="outline" className="mt-3" onClick={() => refetch()}>
              <RefreshCw className="mr-1.5 size-4" />
              Retry
            </Button>
          </div>
        ) : visibleLeaveTypes.length === 0 ? (
          <div className="rounded-2xl border border-dashed border-border bg-bg-card px-5 py-14 text-center">
            <CalendarDays className="mx-auto size-8 text-text-disabled" />
            <p className="mt-3 text-sm font-medium text-text-strong">
              {leaveTypes.length === 0 ? 'No leave types yet' : 'No leave types found'}
            </p>
            <p className="mt-1 text-xs text-text-sub">
              {leaveTypes.length === 0
                ? 'Add a leave type to make it available in leave requests.'
                : 'Try a different search or status filter.'}
            </p>
            {canManageLeaveTypes && leaveTypes.length === 0 ? (
              <Button className="mt-4" onClick={openCreateDialog}>
                <Plus className="mr-2 size-4" />
                Add the first leave type
              </Button>
            ) : null}
          </div>
        ) : (
          <div className="grid min-w-0 grid-cols-1 gap-x-8 gap-y-8 sm:grid-cols-2 xl:grid-cols-3">
            {visibleLeaveTypes.map((type) => {
              const accent = type.color || '#10b981'
              return (
                <article
                  key={type.id}
                  className="group relative isolate mx-auto flex min-h-[270px] w-full max-w-[360px] flex-col overflow-hidden rounded-3xl border border-border bg-bg-card p-5 shadow-[0_8px_28px_-10px_rgba(15,23,42,0.12)] transition-all duration-300 hover:-translate-y-1 hover:shadow-[0_20px_44px_-14px_rgba(15,23,42,0.2)]"
                >
                  <span
                    aria-hidden="true"
                    className="absolute inset-x-0 top-0 h-1"
                    style={{ backgroundColor: accent }}
                  />
                  <div className="flex items-start justify-between gap-3">
                    <div className="flex min-w-0 items-center gap-3">
                      <span
                        className="grid size-11 shrink-0 place-items-center rounded-2xl bg-bg-surface"
                        style={{ color: accent }}
                      >
                        <CalendarDays className="size-5" />
                      </span>
                      <div className="min-w-0">
                        <h2 className="truncate text-base font-normal text-text-strong">
                          {type.name}
                        </h2>
                        <p className="mt-1 font-mono text-[11px] tracking-wide text-text-soft">
                          {type.code}
                        </p>
                      </div>
                    </div>
                    <Badge variant={type.isActive ? 'success' : 'muted'}>
                      {type.isActive ? 'Active' : 'Inactive'}
                    </Badge>
                  </div>

                  <div className="mt-5 grid grid-cols-2 gap-2">
                    <div className="rounded-xl border border-border bg-bg-surface p-3">
                      <p className="text-[10px] uppercase tracking-wide text-text-soft">Paid leave</p>
                      <p className="mt-1 text-xs text-text-strong">
                        {type.isPaid ? 'Paid' : 'Unpaid'}
                      </p>
                    </div>
                    <div className="rounded-xl border border-border bg-bg-surface p-3">
                      <p className="text-[10px] uppercase tracking-wide text-text-soft">Per request</p>
                      <p className="mt-1 text-xs text-text-strong">
                        {type.maxDaysPerRequest
                          ? `${type.maxDaysPerRequest} days`
                          : 'No limit'}
                      </p>
                    </div>
                  </div>

                  <div className="mt-3 flex flex-wrap gap-1.5">
                    <Badge variant={type.requiresApproval ? 'outline' : 'muted'}>
                      {type.requiresApproval ? 'Approval required' : 'No approval'}
                    </Badge>
                    <Badge variant={type.carryForward ? 'outline' : 'muted'}>
                      {type.carryForward ? 'Carry forward' : 'No carry forward'}
                    </Badge>
                  </div>

                  {canManageLeaveTypes ? (
                    <div className="mt-auto flex justify-end border-t border-border pt-3">
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => openEditDialog(type)}
                        aria-label={`Edit ${type.name}`}
                        className="text-primary"
                      >
                        <Pencil className="mr-1.5 size-4" />
                        Edit
                      </Button>
                    </div>
                  ) : null}
                </article>
              )
            })}
          </div>
        )}
      </div>

      <Dialog
        open={dialogOpen}
        onOpenChange={(open) => {
          setDialogOpen(open)
          if (!open) {
            setEditingId(null)
            setForm(EMPTY_FORM)
          }
        }}
      >
        <DialogContent className="max-w-lg">
          <DialogHeader>
            <DialogTitle>{editingId ? 'Edit leave type' : 'Add leave type'}</DialogTitle>
            <DialogDescription>
              Set the rules employees will see when requesting this type of leave.
            </DialogDescription>
          </DialogHeader>

          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-1.5">
              <Label htmlFor="leave-type-name">Name</Label>
              <Input
                id="leave-type-name"
                value={form.name}
                onChange={(event) => updateForm('name', event.target.value)}
                placeholder="Annual leave"
                maxLength={100}
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="leave-type-code">Code</Label>
              <Input
                id="leave-type-code"
                value={form.code}
                onChange={(event) => updateForm('code', event.target.value.toUpperCase())}
                placeholder="ANNUAL"
                maxLength={20}
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="leave-type-limit">Maximum days per request</Label>
              <Input
                id="leave-type-limit"
                type="number"
                min="1"
                value={form.maxDaysPerRequest}
                onChange={(event) => updateForm('maxDaysPerRequest', event.target.value)}
                placeholder="No limit"
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="leave-type-color">Color</Label>
              <Input
                id="leave-type-color"
                type="color"
                value={form.color}
                onChange={(event) => updateForm('color', event.target.value)}
                className="h-9 p-1"
              />
            </div>
            <div className="space-y-3 sm:col-span-2">
              <ToggleField
                checked={form.isPaid}
                label="Paid leave"
                onChange={(checked) => updateForm('isPaid', checked)}
              />
              <ToggleField
                checked={form.requiresApproval}
                label="Requires manager approval"
                onChange={(checked) => updateForm('requiresApproval', checked)}
              />
              <ToggleField
                checked={form.carryForward}
                label="Allow unused balance to carry forward"
                onChange={(checked) => updateForm('carryForward', checked)}
              />
              {editingId ? (
                <ToggleField
                  checked={form.isActive}
                  label="Active"
                  onChange={(checked) => updateForm('isActive', checked)}
                />
              ) : null}
            </div>
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={() => setDialogOpen(false)}>
              <X className="mr-1.5 size-4" />
              Cancel
            </Button>
            <Button
              onClick={() => saveLeaveType.mutate({ id: editingId, values: form })}
              disabled={!isValid || saveLeaveType.isPending}
            >
              <Check className="mr-1.5 size-4" />
              {saveLeaveType.isPending
                ? 'Saving…'
                : editingId
                  ? 'Save changes'
                  : 'Create leave type'}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
      </>
      )}
    </div>
  )
}
