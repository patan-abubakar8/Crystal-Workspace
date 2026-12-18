import { useEffect, useMemo, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Plus, Search, UserRound, Users } from 'lucide-react'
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
import { apiClient, ApiError } from '@/core/api/client'
import { queryKeys } from '@/core/api/queryClient'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'

interface Employee {
  id: string
  employeeCode: string
  firstName: string
  middleName?: string | null
  lastName: string
  fullName: string
  email: string
  personalEmail?: string | null
  phoneNumber: string
  dateOfJoining: string
  employmentType: string
  status: string
  departmentId: string
  departmentName?: string | null
  designationId: string
  designationTitle?: string | null
  managerId?: string | null
  managerName?: string | null
  workLocation?: string | null
  officeLocation?: string | null
  city?: string | null
  country?: string | null
  onboardingStatus: string
}

interface EmployeeDetails {
  employee: Employee
  emergencyContact?: {
    name: string
    relationship: string
    phoneNumber: string
  } | null
  documents: { id: string; name: string; documentType: string }[]
}

interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
  hasNextPage: boolean
  hasPreviousPage: boolean
}

interface Department {
  id: string
  name: string
  code: string
}

interface Designation {
  id: string
  title: string
}

const PAGE_SIZE_OPTIONS = [10, 20, 50]

const STATUS_OPTIONS = ['Active', 'Probation', 'OnLeave', 'Resigned', 'Terminated']

const EMPLOYMENT_TYPES = ['FullTime', 'PartTime', 'Contract', 'Intern', 'Consultant']

const STATUS_VARIANT: Record<
  string,
  'success' | 'warning' | 'info' | 'muted' | 'destructive'
> = {
  Active: 'success',
  Probation: 'warning',
  OnLeave: 'info',
  Resigned: 'muted',
  Terminated: 'destructive',
}

const labelize = (value: string) => value.replace(/([a-z])([A-Z])/g, '$1 $2')

const formatDate = (value?: string | null) => {
  if (!value) return 'â€”'
  const parsed = new Date(value)
  return Number.isNaN(parsed.getTime()) ? 'â€”' : parsed.toLocaleDateString()
}

const initials = (name: string) =>
  name
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]?.toUpperCase())
    .join('') || 'NA'

const todayIso = () => new Date().toISOString().slice(0, 10)

const emptyForm = () => ({
  employeeCode: '',
  firstName: '',
  lastName: '',
  email: '',
  phoneNumber: '',
  dateOfJoining: todayIso(),
  employmentType: 'FullTime',
  departmentId: '',
  designationId: '',
  createLogin: true,
  temporaryPassword: '',
})

function DetailRow({ label, value }: { label: string; value?: string | null }) {
  return (
    <div>
      <p className="text-[11px] uppercase tracking-wide text-text-soft">{label}</p>
      <p className="text-xs text-text-strong">{value || 'â€”'}</p>
    </div>
  )
}

export default function EmployeesListPage() {
  const { can } = usePermissions()
  const { success, error } = useNotification()
  const queryClient = useQueryClient()

  const [search, setSearch] = useState('')
  const [appliedSearch, setAppliedSearch] = useState('')
  const [departmentId, setDepartmentId] = useState('')
  const [status, setStatus] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(20)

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

  const filters = { page, pageSize, search: appliedSearch, departmentId, status }

  const { data: employees, isLoading } = useQuery({
    queryKey: queryKeys.employees.list(filters),
    queryFn: () => {
      const query = new URLSearchParams({
        page: String(page),
        pageSize: String(pageSize),
      })
      if (appliedSearch.trim()) query.set('search', appliedSearch.trim())
      if (departmentId) query.set('departmentId', departmentId)
      if (status) query.set('status', status)
      return apiClient.get<PagedResult<Employee>>(`/employees?${query.toString()}`)
    },
  })

  const { data: departments } = useQuery({
    queryKey: queryKeys.departments.all,
    queryFn: () => apiClient.get<Department[]>('/organization/departments'),
  })

  const { data: designations } = useQuery({
    queryKey: ['organization', 'designations'],
    queryFn: () => apiClient.get<Designation[]>('/organization/designations'),
    enabled: createOpen,
  })

  const { data: details, isLoading: isDetailsLoading } = useQuery({
    queryKey: queryKeys.employees.detail(detailId ?? ''),
    queryFn: () => apiClient.get<EmployeeDetails>(`/employees/${detailId}`),
    enabled: Boolean(detailId),
  })

  const createEmployee = useMutation({
    mutationFn: () =>
      apiClient.post<Employee>('/employees', {
        employeeCode: form.employeeCode.trim(),
        firstName: form.firstName.trim(),
        lastName: form.lastName.trim(),
        email: form.email.trim(),
        phoneNumber: form.phoneNumber.trim(),
        dateOfJoining: form.dateOfJoining,
        employmentType: form.employmentType,
        departmentId: form.departmentId,
        designationId: form.designationId,
        createLogin: form.createLogin,
        temporaryPassword: form.createLogin ? form.temporaryPassword || undefined : undefined,
      }),
    onSuccess: (employee) => {
      success('Employee created', `${employee.fullName} was added to the directory.`)
      setCreateOpen(false)
      setForm(emptyForm())
      setPage(1)
      queryClient.invalidateQueries({ queryKey: queryKeys.employees.all })
    },
    onError: (err) => {
      error(
        'Could not create employee',
        err instanceof ApiError ? err.message : 'Check the form and try again.'
      )
    },
  })

  const totalCount = employees?.totalCount ?? 0
  const totalPages = Math.max(1, employees?.totalPages ?? 1)

  const canCreate = can('employees', 'create')

  const canSubmit = useMemo(() => {
    const base =
      form.employeeCode.trim() &&
      form.firstName.trim() &&
      form.lastName.trim() &&
      form.email.trim() &&
      form.phoneNumber.trim() &&
      form.dateOfJoining &&
      form.departmentId &&
      form.designationId
    return Boolean(base) && (!form.createLogin || form.temporaryPassword.length >= 6)
  }, [form])

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-7xl space-y-4">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h1 className="text-xs font-bold text-text-strong">Employees</h1>
            <p className="mt-1 text-xs text-text-sub">
              Browse the employee directory, filter by department and keep records up to date.
            </p>
          </div>
          {canCreate ? (
            <Button onClick={() => setCreateOpen(true)}>
              <Plus className="mr-2 size-4" />
              Add Employee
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
                  placeholder="Search by name, email or employee codeâ€¦"
                  value={search}
                  onChange={(event) => setSearch(event.target.value)}
                />
              </div>

              <select
                className="h-10 rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={departmentId}
                onChange={(event) => {
                  setDepartmentId(event.target.value)
                  setPage(1)
                }}
              >
                <option value="">All departments</option>
                {(departments ?? []).map((department) => (
                  <option key={department.id} value={department.id}>
                    {department.name}
                  </option>
                ))}
              </select>

              <select
                className="h-10 rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={status}
                onChange={(event) => {
                  setStatus(event.target.value)
                  setPage(1)
                }}
              >
                <option value="">All statuses</option>
                {STATUS_OPTIONS.map((option) => (
                  <option key={option} value={option}>
                    {labelize(option)}
                  </option>
                ))}
              </select>

              <select
                className="h-10 rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={pageSize}
                onChange={(event) => {
                  setPageSize(Number(event.target.value))
                  setPage(1)
                }}
              >
                {PAGE_SIZE_OPTIONS.map((option) => (
                  <option key={option} value={option}>
                    {option} / page
                  </option>
                ))}
              </select>
            </div>
          </CardContent>
        </Card>

        <Card>
          <div className="flex items-center justify-between border-b border-border px-5 py-3">
            <div className="flex items-center gap-2 text-xs text-text-sub">
              <Users className="size-4" />
              {isLoading ? 'Loading employeesâ€¦' : `${totalCount} employees`}
            </div>
          </div>

          <div className="overflow-x-auto">
            <table className="w-full min-w-[820px] text-left text-xs">
              <thead>
                <tr className="border-b border-border text-[11px] uppercase tracking-wide text-text-soft">
                  <th className="px-5 py-3 font-semibold">Employee</th>
                  <th className="px-5 py-3 font-semibold">Email</th>
                  <th className="px-5 py-3 font-semibold">Department</th>
                  <th className="px-5 py-3 font-semibold">Designation</th>
                  <th className="px-5 py-3 font-semibold">Joined</th>
                  <th className="px-5 py-3 font-semibold">Status</th>
                  <th className="px-5 py-3" />
                </tr>
              </thead>
              <tbody>
                {(employees?.items ?? []).map((employee) => (
                  <tr
                    key={employee.id}
                    className="border-b border-border/60 transition-colors last:border-0 hover:bg-bg-card-hover/50"
                  >
                    <td className="px-5 py-3">
                      <div className="flex items-center gap-3">
                        <Avatar className="size-9 border border-border">
                          <AvatarFallback className="bg-primary/15 text-[11px] font-semibold text-primary">
                            {initials(employee.fullName)}
                          </AvatarFallback>
                        </Avatar>
                        <div>
                          <p className="font-medium text-text-strong">{employee.fullName}</p>
                          <p className="text-[11px] text-text-soft">{employee.employeeCode}</p>
                        </div>
                      </div>
                    </td>
                    <td className="px-5 py-3 text-text-sub">{employee.email}</td>
                    <td className="px-5 py-3 text-text-sub">{employee.departmentName ?? 'â€”'}</td>
                    <td className="px-5 py-3 text-text-sub">{employee.designationTitle ?? 'â€”'}</td>
                    <td className="px-5 py-3 text-text-sub">{formatDate(employee.dateOfJoining)}</td>
                    <td className="px-5 py-3">
                      <Badge variant={STATUS_VARIANT[employee.status] ?? 'muted'}>
                        {labelize(employee.status)}
                      </Badge>
                    </td>
                    <td className="px-5 py-3 text-right">
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => setDetailId(employee.id)}
                      >
                        <UserRound className="mr-1.5 size-4" />
                        View
                      </Button>
                    </td>
                  </tr>
                ))}

                {!isLoading && (employees?.items?.length ?? 0) === 0 ? (
                  <tr>
                    <td colSpan={7} className="px-5 py-10 text-center text-xs text-text-soft">
                      No employees match the current filters.
                    </td>
                  </tr>
                ) : null}
              </tbody>
            </table>
          </div>

          <div className="flex flex-col items-center justify-between gap-3 border-t border-border px-5 py-3 sm:flex-row">
            <p className="text-xs text-text-sub">
              Page {employees?.page ?? page} of {totalPages} Â· {totalCount} total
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

      {/* Employee details */}
      <Dialog open={Boolean(detailId)} onOpenChange={(open) => !open && setDetailId(null)}>
        <DialogContent className="max-w-2xl">
          <DialogHeader>
            <DialogTitle>{details?.employee.fullName ?? 'Employee'}</DialogTitle>
            <DialogDescription>
              {details?.employee.designationTitle ?? 'Employee'} Â·{' '}
              {details?.employee.departmentName ?? 'Department'}
            </DialogDescription>
          </DialogHeader>

          {isDetailsLoading || !details ? (
            <p className="py-8 text-center text-xs text-text-soft">Loading profileâ€¦</p>
          ) : (
            <div className="space-y-4">
              <div className="grid grid-cols-2 gap-4 sm:grid-cols-3">
                <DetailRow label="Employee code" value={details.employee.employeeCode} />
                <DetailRow label="Work email" value={details.employee.email} />
                <DetailRow label="Personal email" value={details.employee.personalEmail} />
                <DetailRow label="Phone" value={details.employee.phoneNumber} />
                <DetailRow label="Manager" value={details.employee.managerName} />
                <DetailRow
                  label="Employment type"
                  value={labelize(details.employee.employmentType)}
                />
                <DetailRow label="Joined" value={formatDate(details.employee.dateOfJoining)} />
                <DetailRow
                  label="Location"
                  value={details.employee.officeLocation ?? details.employee.workLocation}
                />
                <DetailRow
                  label="City / Country"
                  value={[details.employee.city, details.employee.country].filter(Boolean).join(', ')}
                />
              </div>

              <Separator />

              <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                <div>
                  <p className="mb-2 text-xs font-semibold uppercase tracking-wide text-text-soft">
                    Status
                  </p>
                  <div className="flex flex-wrap gap-2">
                    <Badge variant={STATUS_VARIANT[details.employee.status] ?? 'muted'}>
                      {labelize(details.employee.status)}
                    </Badge>
                    <Badge variant="outline">
                      Onboarding: {labelize(details.employee.onboardingStatus)}
                    </Badge>
                  </div>
                </div>

                <div>
                  <p className="mb-2 text-xs font-semibold uppercase tracking-wide text-text-soft">
                    Emergency contact
                  </p>
                  {details.emergencyContact ? (
                    <p className="text-xs text-text-sub">
                      {details.emergencyContact.name} Â· {details.emergencyContact.relationship}
                      <br />
                      {details.emergencyContact.phoneNumber}
                    </p>
                  ) : (
                    <p className="text-xs text-text-soft">Not provided.</p>
                  )}
                </div>
              </div>

              <div>
                <p className="mb-2 text-xs font-semibold uppercase tracking-wide text-text-soft">
                  Documents
                </p>
                {details.documents.length > 0 ? (
                  <ul className="space-y-1.5">
                    {details.documents.map((document) => (
                      <li
                        key={document.id}
                        className="rounded-md border border-border bg-bg-card-hover/30 px-3 py-2 text-xs text-text-sub"
                      >
                        {document.name} Â· {document.documentType}
                      </li>
                    ))}
                  </ul>
                ) : (
                  <p className="text-xs text-text-soft">No documents uploaded.</p>
                )}
              </div>
            </div>
          )}
        </DialogContent>
      </Dialog>

      {/* Create employee */}
      <Dialog
        open={createOpen}
        onOpenChange={(open) => {
          setCreateOpen(open)
          if (!open) setForm(emptyForm())
        }}
      >
        <DialogContent className="max-w-2xl">
          <DialogHeader>
            <DialogTitle>Add Employee</DialogTitle>
            <DialogDescription>
              Create an employee record. Enabling login also creates a user account.
            </DialogDescription>
          </DialogHeader>

          <form
            className="space-y-4"
            onSubmit={(event) => {
              event.preventDefault()
              if (canSubmit) createEmployee.mutate()
            }}
          >
            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
              <div className="space-y-1.5">
                <Label htmlFor="employeeCode">Employee code *</Label>
                <Input
                  id="employeeCode"
                  value={form.employeeCode}
                  onChange={(event) => setForm({ ...form, employeeCode: event.target.value })}
                  placeholder="EMP-0001"
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="phoneNumber">Phone *</Label>
                <Input
                  id="phoneNumber"
                  value={form.phoneNumber}
                  onChange={(event) => setForm({ ...form, phoneNumber: event.target.value })}
                  placeholder="+91 90000 00000"
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="firstName">First name *</Label>
                <Input
                  id="firstName"
                  value={form.firstName}
                  onChange={(event) => setForm({ ...form, firstName: event.target.value })}
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="lastName">Last name *</Label>
                <Input
                  id="lastName"
                  value={form.lastName}
                  onChange={(event) => setForm({ ...form, lastName: event.target.value })}
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="email">Work email *</Label>
                <Input
                  id="email"
                  type="email"
                  value={form.email}
                  onChange={(event) => setForm({ ...form, email: event.target.value })}
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="dateOfJoining">Date of joining *</Label>
                <Input
                  id="dateOfJoining"
                  type="date"
                  value={form.dateOfJoining}
                  onChange={(event) => setForm({ ...form, dateOfJoining: event.target.value })}
                />
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="departmentId">Department *</Label>
                <select
                  id="departmentId"
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={form.departmentId}
                  onChange={(event) => setForm({ ...form, departmentId: event.target.value })}
                >
                  <option value="">Select department</option>
                  {(departments ?? []).map((department) => (
                    <option key={department.id} value={department.id}>
                      {department.name}
                    </option>
                  ))}
                </select>
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="designationId">Designation *</Label>
                <select
                  id="designationId"
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={form.designationId}
                  onChange={(event) => setForm({ ...form, designationId: event.target.value })}
                >
                  <option value="">Select designation</option>
                  {(designations ?? []).map((designation) => (
                    <option key={designation.id} value={designation.id}>
                      {designation.title}
                    </option>
                  ))}
                </select>
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="employmentType">Employment type</Label>
                <select
                  id="employmentType"
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={form.employmentType}
                  onChange={(event) => setForm({ ...form, employmentType: event.target.value })}
                >
                  {EMPLOYMENT_TYPES.map((type) => (
                    <option key={type} value={type}>
                      {labelize(type)}
                    </option>
                  ))}
                </select>
              </div>
            </div>

            <div className="rounded-lg border border-border bg-bg-card-hover/30 p-3">
              <label className="flex items-center gap-2 text-xs text-text-strong">
                <input
                  type="checkbox"
                  className="size-4 accent-[hsl(var(--primary))]"
                  checked={form.createLogin}
                  onChange={(event) => setForm({ ...form, createLogin: event.target.checked })}
                />
                Create a login account for this employee
              </label>
              {form.createLogin ? (
                <div className="mt-3 space-y-1.5">
                  <Label htmlFor="temporaryPassword">Temporary password *</Label>
                  <Input
                    id="temporaryPassword"
                    type="password"
                    value={form.temporaryPassword}
                    onChange={(event) =>
                      setForm({ ...form, temporaryPassword: event.target.value })
                    }
                    placeholder="At least 6 characters"
                  />
                </div>
              ) : null}
            </div>

            <DialogFooter>
              <Button
                type="button"
                variant="outline"
                onClick={() => setCreateOpen(false)}
                disabled={createEmployee.isPending}
              >
                Cancel
              </Button>
              <Button type="submit" disabled={!canSubmit || createEmployee.isPending}>
                {createEmployee.isPending ? 'Creatingâ€¦' : 'Create employee'}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    </div>
  )
}




