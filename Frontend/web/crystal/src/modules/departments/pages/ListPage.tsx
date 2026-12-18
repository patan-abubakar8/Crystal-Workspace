import { useEffect, useMemo, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Building2, Plus, Search, UserRound, Users } from 'lucide-react'
import {
  Avatar,
  AvatarFallback,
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
import { cn } from '@/lib/utils'
import { apiClient, ApiError } from '@/core/api/client'
import { queryKeys } from '@/core/api/queryClient'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'

interface Department {
  id: string
  name: string
  code: string
  description?: string | null
  parentDepartmentId?: string | null
  managerEmployeeId?: string | null
  managerName?: string | null
  employeeCount: number
  isActive: boolean
}

interface Employee {
  id: string
  fullName: string
  email: string
  employeeCode: string
  designationTitle?: string | null
  status: string
}

interface PagedResult<T> {
  items: T[]
  totalCount: number
}

const initials = (name?: string | null) =>
  (name ?? '')
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]?.toUpperCase())
    .join('') || 'NA'

function SummaryCard({
  title,
  value,
  subtitle,
  icon: Icon,
}: {
  title: string
  value: number | string
  subtitle: string
  icon: typeof Users
}) {
  return (
    <Card>
      <CardContent className="p-4">
        <div className="mb-2 flex items-center justify-between">
          <p className="text-xs text-text-sub">{title}</p>
          <Icon className="size-4 text-primary" />
        </div>
        <p className="text-xs font-semibold text-text-strong">{value}</p>
        <p className="text-[11px] text-text-soft">{subtitle}</p>
      </CardContent>
    </Card>
  )
}

export default function DepartmentsListPage() {
  const { can } = usePermissions()
  const { success, error } = useNotification()
  const queryClient = useQueryClient()

  const [search, setSearch] = useState('')
  const [selectedId, setSelectedId] = useState<string>('')
  const [createOpen, setCreateOpen] = useState(false)
  const [form, setForm] = useState({ name: '', code: '', description: '' })

  const { data: departments, isLoading } = useQuery({
    queryKey: queryKeys.departments.all,
    queryFn: () => apiClient.get<Department[]>('/organization/departments'),
  })

  const filtered = useMemo(() => {
    const term = search.trim().toLowerCase()
    const list = departments ?? []
    if (!term) return list
    return list.filter(
      (department) =>
        department.name.toLowerCase().includes(term) ||
        department.code.toLowerCase().includes(term)
    )
  }, [departments, search])

  useEffect(() => {
    if (filtered.length === 0) {
      setSelectedId('')
      return
    }
    if (!filtered.some((department) => department.id === selectedId)) {
      setSelectedId(filtered[0].id)
    }
  }, [filtered, selectedId])

  const selected = filtered.find((department) => department.id === selectedId)

  const { data: team, isLoading: isTeamLoading } = useQuery({
    queryKey: queryKeys.employees.list({ departmentId: selectedId }),
    queryFn: () =>
      apiClient.get<PagedResult<Employee>>(
        `/employees?page=1&pageSize=100&departmentId=${selectedId}`
      ),
    enabled: Boolean(selectedId),
  })

  const createDepartment = useMutation({
    mutationFn: () =>
      apiClient.post<Department>('/organization/departments', {
        name: form.name.trim(),
        code: form.code.trim(),
        description: form.description.trim() || null,
        parentDepartmentId: null,
        managerEmployeeId: null,
      }),
    onSuccess: (department) => {
      success('Department created', `${department.name} is now available.`)
      setCreateOpen(false)
      setForm({ name: '', code: '', description: '' })
      setSelectedId(department.id)
      queryClient.invalidateQueries({ queryKey: queryKeys.departments.all })
    },
    onError: (err) => {
      error(
        'Could not create department',
        err instanceof ApiError ? err.message : 'Check the details and try again.'
      )
    },
  })

  const summary = useMemo(() => {
    const list = departments ?? []
    return {
      total: list.length,
      employees: list.reduce((sum, department) => sum + department.employeeCount, 0),
      active: list.filter((department) => department.isActive).length,
      withManager: list.filter((department) => department.managerName).length,
    }
  }, [departments])

  const canManage = can('departments', 'create')

  const canSubmit =
    form.name.trim().length > 0 && form.code.trim().length > 0

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-7xl space-y-4">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h1 className="text-xs font-bold text-text-strong">Departments</h1>
            <p className="mt-1 text-xs text-text-sub">
              Organisation structure, department leads and team membership.
            </p>
          </div>
          {canManage ? (
            <Button onClick={() => setCreateOpen(true)}>
              <Plus className="mr-2 size-4" />
              Create Department
            </Button>
          ) : null}
        </div>

        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4">
          <SummaryCard
            title="Departments"
            value={summary.total}
            subtitle="Registered business units"
            icon={Building2}
          />
          <SummaryCard
            title="Employees"
            value={summary.employees}
            subtitle="Mapped department members"
            icon={Users}
          />
          <SummaryCard
            title="Active"
            value={summary.active}
            subtitle="Currently in operation"
            icon={UserRound}
          />
          <SummaryCard
            title="With a manager"
            value={summary.withManager}
            subtitle="Departments with a lead"
            icon={UserRound}
          />
        </div>

        <div className="grid grid-cols-1 gap-4 lg:grid-cols-[320px_minmax(0,1fr)]">
          {/* Department list */}
          <Card className="overflow-hidden">
            <div className="border-b border-border p-4">
              <p className="mb-2 text-xs font-semibold text-text-strong">All departments</p>
              <div className="relative">
                <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-text-soft" />
                <Input
                  className="pl-9"
                  placeholder="Search department"
                  value={search}
                  onChange={(event) => setSearch(event.target.value)}
                />
              </div>
            </div>

            <div className="max-h-[60vh] overflow-y-auto p-2">
              {isLoading ? (
                <p className="p-4 text-xs text-text-soft">Loadingâ€¦</p>
              ) : filtered.length === 0 ? (
                <p className="p-4 text-xs text-text-soft">No departments found.</p>
              ) : (
                <ul className="space-y-1.5">
                  {filtered.map((department) => {
                    const isSelected = department.id === selectedId
                    return (
                      <li key={department.id}>
                        <button
                          type="button"
                          onClick={() => setSelectedId(department.id)}
                          className={cn(
                            'w-full rounded-lg border p-3 text-left transition-colors',
                            isSelected
                              ? 'border-primary/60 bg-primary/10'
                              : 'border-transparent hover:border-border hover:bg-bg-card-hover/50'
                          )}
                        >
                          <div className="flex items-center justify-between gap-2">
                            <p className="text-xs font-semibold text-text-strong">
                              {department.name}
                            </p>
                            <Badge variant={department.isActive ? 'success' : 'muted'}>
                              {department.isActive ? 'Active' : 'Inactive'}
                            </Badge>
                          </div>
                          <div className="mt-1 flex items-center gap-2 text-[11px] text-text-sub">
                            <span>{department.code}</span>
                            <span>Â·</span>
                            <span>
                              {department.employeeCount}{' '}
                              {department.employeeCount === 1 ? 'employee' : 'employees'}
                            </span>
                          </div>
                        </button>
                      </li>
                    )
                  })}
                </ul>
              )}
            </div>
          </Card>

          {/* Department detail */}
          <Card>
            {!selected ? (
              <CardContent className="p-8 text-center text-xs text-text-soft">
                Select a department to see its details.
              </CardContent>
            ) : (
              <>
                <div className="border-b border-border p-5">
                  <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
                    <div>
                      <h2 className="text-xs font-semibold text-text-strong">{selected.name}</h2>
                      <p className="text-xs text-text-sub">
                        {selected.description || 'No description provided.'}
                      </p>
                    </div>
                    <div className="flex flex-wrap gap-2">
                      <Badge variant="outline">{selected.code}</Badge>
                      <Badge variant={selected.isActive ? 'success' : 'muted'}>
                        {selected.isActive ? 'Active' : 'Inactive'}
                      </Badge>
                    </div>
                  </div>
                </div>

                <CardContent className="space-y-5 p-5">
                  <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
                    <div>
                      <p className="text-[11px] uppercase tracking-wide text-text-soft">
                        Department lead
                      </p>
                      <p className="text-xs text-text-strong">
                        {selected.managerName || 'Not assigned'}
                      </p>
                    </div>
                    <div>
                      <p className="text-[11px] uppercase tracking-wide text-text-soft">Members</p>
                      <p className="text-xs text-text-strong">{selected.employeeCount}</p>
                    </div>
                    <div>
                      <p className="text-[11px] uppercase tracking-wide text-text-soft">
                        Parent department
                      </p>
                      <p className="text-xs text-text-strong">
                        {(departments ?? []).find(
                          (department) => department.id === selected.parentDepartmentId
                        )?.name ?? 'Top level'}
                      </p>
                    </div>
                  </div>

                  <Separator />

                  <div>
                    <div className="mb-3 flex items-center justify-between">
                      <h3 className="text-xs font-semibold text-text-strong">Team</h3>
                      <span className="text-xs text-text-sub">
                        {isTeamLoading ? 'Loadingâ€¦' : `${team?.totalCount ?? 0} people`}
                      </span>
                    </div>

                    {isTeamLoading ? (
                      <p className="text-xs text-text-soft">Loading teamâ€¦</p>
                    ) : (team?.items?.length ?? 0) === 0 ? (
                      <p className="text-xs text-text-soft">
                        No employees are mapped to this department yet.
                      </p>
                    ) : (
                      <ul className="grid grid-cols-1 gap-2 md:grid-cols-2">
                        {team?.items.map((employee) => (
                          <li
                            key={employee.id}
                            className="flex items-center gap-3 rounded-lg border border-border bg-bg-card-hover/30 p-3"
                          >
                            <Avatar className="size-9 border border-border">
                              <AvatarFallback className="bg-primary/15 text-[11px] font-semibold text-primary">
                                {initials(employee.fullName)}
                              </AvatarFallback>
                            </Avatar>
                            <div className="min-w-0">
                              <p className="truncate text-xs font-medium text-text-strong">
                                {employee.fullName}
                              </p>
                              <p className="truncate text-[11px] text-text-sub">
                                {employee.designationTitle ?? employee.employeeCode}
                              </p>
                            </div>
                          </li>
                        ))}
                      </ul>
                    )}
                  </div>
                </CardContent>
              </>
            )}
          </Card>
        </div>
      </div>

      <Dialog
        open={createOpen}
        onOpenChange={(open) => {
          setCreateOpen(open)
          if (!open) setForm({ name: '', code: '', description: '' })
        }}
      >
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Create Department</DialogTitle>
            <DialogDescription>
              Add a business unit. A short unique code is required.
            </DialogDescription>
          </DialogHeader>

          <form
            className="space-y-3"
            onSubmit={(event) => {
              event.preventDefault()
              if (canSubmit) createDepartment.mutate()
            }}
          >
            <div className="space-y-1.5">
              <Label htmlFor="name">Department name *</Label>
              <Input
                id="name"
                value={form.name}
                onChange={(event) => setForm({ ...form, name: event.target.value })}
                placeholder="Engineering, Design, Marketingâ€¦"
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="code">Code *</Label>
              <Input
                id="code"
                value={form.code}
                onChange={(event) => setForm({ ...form, code: event.target.value.toUpperCase() })}
                placeholder="ENG"
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="description">Description</Label>
              <textarea
                id="description"
                rows={3}
                className="w-full rounded-md border border-input bg-background px-3 py-2 text-xs text-foreground placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring"
                value={form.description}
                onChange={(event) => setForm({ ...form, description: event.target.value })}
                placeholder="What does this department own?"
              />
            </div>

            <DialogFooter>
              <Button
                type="button"
                variant="outline"
                onClick={() => setCreateOpen(false)}
                disabled={createDepartment.isPending}
              >
                Cancel
              </Button>
              <Button type="submit" disabled={!canSubmit || createDepartment.isPending}>
                {createDepartment.isPending ? 'Creatingâ€¦' : 'Create'}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    </div>
  )
}




