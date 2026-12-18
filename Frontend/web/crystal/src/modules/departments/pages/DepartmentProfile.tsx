import { useState } from 'react'
import { Link } from '@tanstack/react-router'
import {
  AlertTriangle,
  Archive,
  ArrowLeft,
  Building2,
  Mail,
  MapPin,
  Pencil,
  Plus,
  RotateCcw,
  Search,
  Trash2,
  Users,
} from 'lucide-react'
import {
  Avatar,
  AvatarFallback,
  AvatarImage,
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
import { ApiError } from '@/core/api/client'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'
import { EmployeeStatusBadge } from '@/modules/employees/components/EmployeeStatusBadge'
import type { DepartmentDetail, TeamListItem } from '../api/department.types'
import {
  useArchiveDepartment,
  useArchiveTeam,
  useChangeDepartmentStatus,
  useDeleteDepartment,
  useDepartmentActivity,
  useDepartmentDetail,
  useDepartmentEmployees,
  useDepartmentTeams,
  useDepartmentTransfers,
  useRestoreDepartment,
  useRestoreTeam,
} from '../hooks/useDepartments'
import { DepartmentFormDialog } from '../components/DepartmentFormDialog'
import { DepartmentStatusBadge } from '../components/DepartmentStatusBadge'
import { TransferEmployeesDialog } from '../components/TransferEmployeesDialog'
import { TeamFormDialog } from '../components/TeamFormDialog'
import { TeamMembersDialog } from '../components/TeamMembersDialog'
import {
  DEPARTMENT_CATEGORIES,
  formatDate,
  formatDateTime,
  initials,
  labelize,
} from '../utils/department.helpers'

const TABS = [
  { key: 'overview', label: 'Overview' },
  { key: 'employees', label: 'Employees' },
  { key: 'teams', label: 'Teams' },
  { key: 'activity', label: 'Activity' },
  { key: 'transfers', label: 'Transfers' },
] as const

type TabKey = (typeof TABS)[number]['key']

function DetailRow({ label, value }: { label: string; value?: string | number | null }) {
  return (
    <div>
      <p className="text-[10px] uppercase tracking-wide text-text-soft">{label}</p>
      <p className="mt-0.5 text-xs text-text-strong">{value ?? '—'}</p>
    </div>
  )
}

export default function DepartmentProfilePage({ departmentId }: { departmentId: string }) {
  const { can } = usePermissions()
  const { success, error } = useNotification()

  const [tab, setTab] = useState<TabKey>('overview')
  const [editOpen, setEditOpen] = useState(false)
  const [teamFormOpen, setTeamFormOpen] = useState(false)
  const [editingTeam, setEditingTeam] = useState<TeamListItem | null>(null)
  const [membersTeam, setMembersTeam] = useState<TeamListItem | null>(null)
  const [statusOpen, setStatusOpen] = useState(false)
  const [statusValue, setStatusValue] = useState('Active')
  const [statusReason, setStatusReason] = useState('')
  const [archiveOpen, setArchiveOpen] = useState(false)
  const [archiveReason, setArchiveReason] = useState('')
  const [deleteOpen, setDeleteOpen] = useState(false)
  const [transferOpen, setTransferOpen] = useState(false)
  const [selectedEmployees, setSelectedEmployees] = useState<Set<string>>(new Set())
  const [employeeSearch, setEmployeeSearch] = useState('')
  const [employeePage, setEmployeePage] = useState(1)

  const { data: department, isLoading, isError, refetch } = useDepartmentDetail(departmentId)
  const { data: activity } = useDepartmentActivity(departmentId, tab === 'activity')
  const { data: transfers } = useDepartmentTransfers(departmentId)
  const { data: teams } = useDepartmentTeams(departmentId)
  const { data: employees, isLoading: isEmployeesLoading } = useDepartmentEmployees(
    departmentId,
    { page: employeePage, pageSize: 10, search: employeeSearch.trim() || undefined },
    tab === 'employees'
  )

  const archiveDepartment = useArchiveDepartment()
  const restoreDepartment = useRestoreDepartment()
  const archiveTeamMutation = useArchiveTeam()
  const restoreTeamMutation = useRestoreTeam()
  const changeStatus = useChangeDepartmentStatus()
  const deleteDepartment = useDeleteDepartment()

  const canUpdate = can('departments', 'update')
  const canArchive = can('departments', 'archive')
  const canDelete = can('departments', 'delete')
  const canManagePeople = can('departments', 'update')

  if (isLoading) {
    return (
      <div className="p-4 md:p-6">
        <div className="mx-auto max-w-6xl space-y-4">
          <div className="h-24 animate-pulse rounded-2xl bg-bg-card" />
          <div className="h-64 animate-pulse rounded-2xl bg-bg-card" />
        </div>
      </div>
    )
  }

  if (isError || !department) {
    return (
      <div className="p-4 md:p-6">
        <div className="mx-auto max-w-xl rounded-2xl border border-border bg-bg-card p-8 text-center">
          <AlertTriangle className="mx-auto size-6 text-amber-500" />
          <h1 className="mt-3 text-sm font-semibold text-text-strong">Department unavailable</h1>
          <p className="mt-1 text-xs text-text-sub">
            It may have been removed, or your role does not have access to it.
          </p>
          <div className="mt-4 flex justify-center gap-2">
            <Button variant="outline" onClick={() => refetch()}>
              Retry
            </Button>
            <Button variant="outline" asChild>
              <Link to="/departments">Back to directory</Link>
            </Button>
          </div>
        </div>
      </div>
    )
  }

  const openStatusDialog = () => {
    setStatusValue(department.status)
    setStatusReason('')
    setStatusOpen(true)
  }

  const submitStatus = async () => {
    try {
      await changeStatus.mutateAsync({
        id: department.id,
        status: statusValue,
        reason: statusReason || null,
      })
      success('Status updated', `${department.name} is now ${labelize(statusValue)}.`)
      setStatusOpen(false)
    } catch (err) {
      error('Could not change status', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const confirmArchive = async () => {
    try {
      await archiveDepartment.mutateAsync({ id: department.id, reason: archiveReason })
      success('Department archived', `${department.name} is preserved for history.`)
      setArchiveOpen(false)
    } catch (err) {
      error('Could not archive department', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const handleRestore = async () => {
    try {
      await restoreDepartment.mutateAsync(department.id)
      success('Department restored', `${department.name} is active again.`)
    } catch (err) {
      error('Could not restore department', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const confirmDelete = async () => {
    try {
      await deleteDepartment.mutateAsync(department.id)
      success('Department deleted', `${department.name} was removed.`)
      setDeleteOpen(false)
    } catch (err) {
      error('Could not delete department', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const teamItems = teams?.items ?? []
  const employeeItems = employees?.items ?? []
  const employeeTotalPages = Math.max(1, employees?.totalPages ?? 1)

  const toggleEmployee = (id: string) => {
    setSelectedEmployees((current) => {
      const next = new Set(current)
      if (next.has(id)) next.delete(id)
      else next.add(id)
      return next
    })
  }

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-6xl space-y-4">
        <div className="flex items-center gap-2 text-[11px] text-text-soft">
          <Link to="/departments" className="inline-flex items-center gap-1 hover:text-text-strong">
            <ArrowLeft className="size-3.5" />
            Department directory
          </Link>
          <span>/</span>
          <span className="text-text-strong">{department.name}</span>
        </div>

        <Card>
          <CardContent className="flex flex-col gap-4 p-5 lg:flex-row lg:items-start lg:justify-between">
            <div className="flex items-start gap-4">
              <span className="grid size-14 shrink-0 place-items-center overflow-hidden rounded-xl bg-primary/15 text-primary">
                {department.logoUrl ? (
                  <img src={department.logoUrl} alt="" className="size-full object-cover" />
                ) : (
                  <Building2 className="size-6" />
                )}
              </span>
              <div className="min-w-0">
                <div className="flex flex-wrap items-center gap-2">
                  <h1 className="text-lg font-semibold tracking-tight text-text-strong">
                    {department.name}
                  </h1>
                  <DepartmentStatusBadge status={department.status} />
                  {department.isArchived ? <Badge variant="muted">Archived</Badge> : null}
                </div>
                <p className="mt-0.5 text-[11px] text-text-soft">
                  {department.code}
                  {department.category ? ` · ${department.category}` : ''}
                  {department.parentName ? ` · under ${department.parentName}` : ' · top level'}
                </p>
                <div className="mt-2 flex flex-wrap items-center gap-3 text-[11px] text-text-sub">
                  <span className="inline-flex items-center gap-1">
                    <Users className="size-3.5" />
                    {department.employeeCount} employees
                  </span>
                  <span className="inline-flex items-center gap-1">
                    <Building2 className="size-3.5" />
                    {department.teamCount} teams
                  </span>
                  {department.location ? (
                    <span className="inline-flex items-center gap-1">
                      <MapPin className="size-3.5" />
                      {department.location}
                    </span>
                  ) : null}
                  {department.email ? (
                    <span className="inline-flex items-center gap-1">
                      <Mail className="size-3.5" />
                      {department.email}
                    </span>
                  ) : null}
                </div>
              </div>
            </div>

            <div className="flex flex-wrap items-center gap-2">
              {canUpdate && !department.isArchived ? (
                <>
                  <Button variant="outline" onClick={() => setEditOpen(true)}>
                    <Pencil className="mr-2 size-4" />
                    Edit
                  </Button>
                  <Button variant="outline" onClick={openStatusDialog}>
                    Change status
                  </Button>
                </>
              ) : null}
              {canArchive && !department.isArchived ? (
                <Button variant="outline" onClick={() => setArchiveOpen(true)}>
                  <Archive className="mr-2 size-4" />
                  Archive
                </Button>
              ) : null}
              {canArchive && department.isArchived ? (
                <Button
                  variant="outline"
                  onClick={handleRestore}
                  disabled={restoreDepartment.isPending}
                >
                  <RotateCcw className="mr-2 size-4" />
                  Restore
                </Button>
              ) : null}
              {canDelete ? (
                <Button
                  variant="ghost"
                  onClick={() => setDeleteOpen(true)}
                  disabled={department.employeeCount > 0 || department.childCount > 0}
                  title={
                    department.employeeCount > 0 || department.childCount > 0
                      ? 'Move employees and child departments out first'
                      : 'Delete this department'
                  }
                >
                  <Trash2 className="mr-2 size-4" />
                  Delete
                </Button>
              ) : null}
            </div>
          </CardContent>
        </Card>

        {department.isArchived ? (
          <div className="rounded-xl border border-amber-500/30 bg-amber-500/5 p-3">
            <p className="text-xs text-text-strong">
              This department is archived
              {department.archivedAt ? ` since ${formatDate(department.archivedAt)}` : ''}. Its
              record, employees history and transfers are kept.
            </p>
            {department.archiveReason ? (
              <p className="mt-1 text-[11px] text-text-sub">Reason: {department.archiveReason}</p>
            ) : null}
          </div>
        ) : null}

        <div className="flex flex-wrap gap-1 border-b border-border">
          {TABS.map((item) => (
            <button
              key={item.key}
              type="button"
              onClick={() => setTab(item.key)}
              className={cn(
                'rounded-t-lg px-3 py-2 text-xs font-medium transition-colors',
                tab === item.key
                  ? 'border-b-2 border-primary text-text-strong'
                  : 'text-text-soft hover:text-text-strong'
              )}
            >
              {item.label}
            </button>
          ))}
        </div>

        {tab === 'overview' ? (
          <div className="grid grid-cols-1 gap-4 lg:grid-cols-3">
            <Card className="lg:col-span-2">
              <CardContent className="p-5">
                <h2 className="text-xs font-semibold text-text-strong">Department profile</h2>
                <p className="mb-4 text-[11px] text-text-soft">
                  Structure, ownership and contact details.
                </p>

                {department.description ? (
                  <p className="mb-4 text-xs leading-relaxed text-text-sub">
                    {department.description}
                  </p>
                ) : null}

                <div className="grid grid-cols-2 gap-3 sm:grid-cols-3">
                  <DetailRow label="Department head" value={department.managerName} />
                  <DetailRow label="Assistant head" value={department.assistantManagerName} />
                  <DetailRow label="Administrator" value={department.administratorName} />
                  <DetailRow label="Reporting manager" value={department.reportingManagerName} />
                                    <DetailRow label="Active employees" value={`${department.activeEmployeeCount} of ${department.employeeCount}`} />
                  <DetailRow label="Teams" value={department.teamCount} />
                  <DetailRow label="Location" value={department.location} />
                  <DetailRow label="Office" value={department.officeLocation} />
                  <DetailRow label="Cost center" value={department.costCenterCode} />
                  <DetailRow label="Group email" value={department.email} />
                  <DetailRow label="Contact" value={department.contactNumber} />
                  <DetailRow label="Effective from" value={formatDate(department.effectiveFrom)} />
                  <DetailRow label="Created" value={formatDate(department.createdAt)} />
                  <DetailRow label="Last updated" value={formatDate(department.updatedAt)} />
                </div>
              </CardContent>
            </Card>

            <Card>
              <CardContent className="p-5">
                <h2 className="text-xs font-semibold text-text-strong">Leadership</h2>
                <p className="mb-3 text-[11px] text-text-soft">
                  People accountable for this department.
                </p>

                {department.leadership.length === 0 ? (
                  <div className="rounded-lg border border-dashed border-border p-4 text-center">
                    <p className="text-xs text-text-sub">
                      No leadership assigned. Use Edit to assign a head.
                    </p>
                  </div>
                ) : (
                  <ul className="space-y-2">
                    {department.leadership.map((leader) => (
                      <li key={`${leader.employeeId}-${leader.role}`}>
                        <Link
                          to="/employees/$employeeId"
                          params={{ employeeId: leader.employeeId }}
                          className="flex items-center gap-2.5 rounded-lg p-2 transition-colors hover:bg-bg-card-hover"
                        >
                          <Avatar className="size-8">
                            {leader.photoUrl ? <AvatarImage src={leader.photoUrl} alt="" /> : null}
                            <AvatarFallback className="bg-primary/15 text-[10px] font-semibold text-primary">
                              {initials(leader.fullName)}
                            </AvatarFallback>
                          </Avatar>
                          <div className="min-w-0 flex-1">
                            <p className="truncate text-xs font-medium text-text-strong">
                              {leader.fullName}
                            </p>
                            <p className="truncate text-[11px] text-text-soft">
                              {labelize(leader.role)}
                              {leader.designationTitle ? ` · ${leader.designationTitle}` : ''}
                            </p>
                          </div>
                          <EmployeeStatusBadge status={leader.status} />
                        </Link>
                      </li>
                    ))}
                  </ul>
                )}
              </CardContent>
            </Card>
          </div>
        ) : null}

        {tab === 'employees' ? (
          <Card>
            <CardContent className="p-5">
              <div className="flex flex-col gap-2 sm:flex-row sm:items-center sm:justify-between">
                <div>
                  <h2 className="text-xs font-semibold text-text-strong">Department employees</h2>
                  <p className="text-[11px] text-text-soft">
                    People whose primary department is {department.name}.
                  </p>
                </div>
                <div className="flex flex-wrap items-center gap-2">
                  <div className="relative">
                    <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-text-soft" />
                    <Input
                      className="h-9 w-56 pl-9"
                      placeholder="Search this department…"
                      value={employeeSearch}
                      onChange={(event) => {
                        setEmployeeSearch(event.target.value)
                        setEmployeePage(1)
                      }}
                    />
                  </div>
                  {canManagePeople && selectedEmployees.size > 0 ? (
                    <Button size="sm" onClick={() => setTransferOpen(true)}>
                      Transfer {selectedEmployees.size}
                    </Button>
                  ) : null}
                </div>
              </div>

              <Separator className="my-3" />

              {isEmployeesLoading ? (
                <div className="space-y-2">
                  {Array.from({ length: 4 }).map((_, index) => (
                    <div key={index} className="h-12 animate-pulse rounded-lg bg-bg-card-hover" />
                  ))}
                </div>
              ) : employeeItems.length === 0 ? (
                <div className="rounded-lg border border-dashed border-border p-8 text-center">
                  <Users className="mx-auto size-7 text-text-disabled" />
                  <p className="mt-2 text-xs text-text-sub">
                    No employees assigned to this department yet.
                  </p>
                </div>
              ) : (
                <ul className="space-y-1">
                  {employeeItems.map((employee) => (
                    <li
                      key={employee.id}
                      className="flex items-center gap-3 rounded-lg px-2 py-2 transition-colors hover:bg-bg-card-hover"
                    >
                      {canManagePeople ? (
                        <input
                          type="checkbox"
                          aria-label={`Select ${employee.fullName}`}
                          className="size-3.5 accent-primary"
                          checked={selectedEmployees.has(employee.id)}
                          onChange={() => toggleEmployee(employee.id)}
                        />
                      ) : null}
                      <Avatar className="size-8">
                        {employee.photoUrl ? <AvatarImage src={employee.photoUrl} alt="" /> : null}
                        <AvatarFallback className="bg-primary/15 text-[10px] font-semibold text-primary">
                          {initials(employee.fullName)}
                        </AvatarFallback>
                      </Avatar>
                      <Link
                        to="/employees/$employeeId"
                        params={{ employeeId: employee.id }}
                        className="min-w-0 flex-1"
                      >
                        <p className="truncate text-xs font-medium text-text-strong hover:underline">
                          {employee.fullName}
                        </p>
                        <p className="truncate text-[11px] text-text-soft">
                          {employee.employeeCode} ·{' '}
                          {employee.designationTitle ?? employee.email}
                        </p>
                      </Link>
                      <EmployeeStatusBadge status={employee.status} />
                    </li>
                  ))}
                </ul>
              )}

              <div className="mt-3 flex items-center justify-between text-[11px] text-text-soft">
                <span>{employees?.totalCount ?? 0} employees</span>
                <div className="flex gap-2">
                  <Button
                    size="sm"
                    variant="outline"
                    disabled={employeePage <= 1}
                    onClick={() => setEmployeePage((value) => Math.max(1, value - 1))}
                  >
                    Previous
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    disabled={employeePage >= employeeTotalPages}
                    onClick={() =>
                      setEmployeePage((value) => Math.min(employeeTotalPages, value + 1))
                    }
                  >
                    Next
                  </Button>
                </div>
              </div>
            </CardContent>
          </Card>
        ) : null}

        {tab === 'teams' ? (
          <Card>
            <CardContent className="p-5">
              <div className="flex items-center justify-between">
                <div>
                  <h2 className="text-xs font-semibold text-text-strong">Teams</h2>
                  <p className="text-[11px] text-text-soft">
                    Working groups inside {department.name}, their leaders and members.
                  </p>
                </div>
                {can('departments', 'update') && !department.isArchived ? (
                  <Button
                    size="sm"
                    onClick={() => {
                      setEditingTeam(null)
                      setTeamFormOpen(true)
                    }}
                  >
                    <Plus className="mr-2 size-4" />
                    Add team
                  </Button>
                ) : null}
              </div>

              <Separator className="my-3" />

              {teamItems.length === 0 ? (
                <div className="rounded-lg border border-dashed border-border p-8 text-center">
                  <Users className="mx-auto size-7 text-text-disabled" />
                  <p className="mt-2 text-xs text-text-sub">
                    No teams yet. Teams group the people who work together inside this department.
                  </p>
                </div>
              ) : (
                <ul className="space-y-2">
                  {teamItems.map((team) => (
                    <li key={team.id} className="rounded-lg border border-border p-3">
                      <div className="flex flex-wrap items-start justify-between gap-2">
                        <div className="min-w-0">
                          <div className="flex flex-wrap items-center gap-2">
                            <p className="truncate text-xs font-medium text-text-strong">
                              {team.name}
                            </p>
                            <Badge variant={team.isArchived ? 'muted' : 'success'}>
                              {labelize(team.status)}
                            </Badge>
                          </div>
                          <p className="mt-0.5 text-[11px] text-text-soft">
                            {team.code}
                            {team.leaderName ? ` · led by ${team.leaderName}` : ' · no leader'}
                            {` · ${team.memberCount} member${team.memberCount === 1 ? '' : 's'}`}
                          </p>
                        </div>
                        <div className="flex flex-wrap items-center gap-1">
                          <Button size="sm" variant="ghost" onClick={() => setMembersTeam(team)}>
                            Members
                          </Button>
                          {can('departments', 'update') && !team.isArchived ? (
                            <Button
                              size="sm"
                              variant="ghost"
                              onClick={() => {
                                setEditingTeam(team)
                                setTeamFormOpen(true)
                              }}
                            >
                              Edit
                            </Button>
                          ) : null}
                          {can('departments', 'archive') ? (
                            team.isArchived ? (
                              <Button
                                size="sm"
                                variant="ghost"
                                onClick={() => restoreTeamMutation.mutate(team.id)}
                                disabled={restoreTeamMutation.isPending}
                              >
                                Restore
                              </Button>
                            ) : (
                              <Button
                                size="sm"
                                variant="ghost"
                                onClick={() =>
                                  archiveTeamMutation.mutate({
                                    id: team.id,
                                    reason: 'Archived from the department workspace',
                                  })
                                }
                                disabled={archiveTeamMutation.isPending}
                              >
                                Archive
                              </Button>
                            )
                          ) : null}
                        </div>
                      </div>
                    </li>
                  ))}
                </ul>
              )}
            </CardContent>
          </Card>
        ) : null}

        {tab === 'activity' ? (
          <Card>
            <CardContent className="p-5">
              <h2 className="text-xs font-semibold text-text-strong">Activity</h2>
              <p className="mb-4 text-[11px] text-text-soft">
                Every structural, leadership and status change on this department.
              </p>

              {!activity || activity.length === 0 ? (
                <p className="text-xs text-text-soft">No recorded activity yet.</p>
              ) : (
                <ol className="space-y-3">
                  {activity.map((entry) => (
                    <li key={entry.id} className="flex gap-3">
                      <span className="mt-1 size-2 shrink-0 rounded-full bg-primary" />
                      <div className="min-w-0">
                        <p className="text-xs text-text-strong">
                          {entry.details || labelize(entry.action)}
                        </p>
                        <p className="text-[11px] text-text-soft">
                          {labelize(entry.action)} · {entry.performedBy} ·{' '}
                          {formatDateTime(entry.occurredAt)}
                        </p>
                      </div>
                    </li>
                  ))}
                </ol>
              )}
            </CardContent>
          </Card>
        ) : null}

        {tab === 'transfers' ? (
          <Card>
            <CardContent className="p-5">
              <h2 className="text-xs font-semibold text-text-strong">Transfer history</h2>
              <p className="mb-4 text-[11px] text-text-soft">
                Employees moved into or out of this department.
              </p>

              {!transfers || transfers.length === 0 ? (
                <p className="text-xs text-text-soft">No transfers recorded for this department.</p>
              ) : (
                <ul className="space-y-2">
                  {transfers.map((transfer) => (
                    <li
                      key={transfer.id}
                      className="rounded-lg border border-border p-2.5 text-xs text-text-sub"
                    >
                      <div className="flex flex-wrap items-center justify-between gap-2">
                        <Link
                          to="/employees/$employeeId"
                          params={{ employeeId: transfer.employeeId }}
                          className="font-medium text-text-strong hover:underline"
                        >
                          {transfer.employeeName}
                        </Link>
                        <span className="text-[11px] text-text-soft">
                          {formatDate(transfer.effectiveDate)}
                        </span>
                      </div>
                      <p className="mt-0.5 text-[11px] text-text-soft">
                        {transfer.fromDepartmentName ?? 'Unassigned'} → {transfer.toDepartmentName}
                        {transfer.reason ? ` · ${transfer.reason}` : ''}
                      </p>
                    </li>
                  ))}
                </ul>
              )}
            </CardContent>
          </Card>
        ) : null}
      </div>

      <DepartmentFormDialog
        open={editOpen}
        onOpenChange={setEditOpen}
        department={department as DepartmentDetail}
      />
      <TeamFormDialog
        open={teamFormOpen}
        onOpenChange={setTeamFormOpen}
        departmentId={department.id}
        team={editingTeam}
      />
      <TeamMembersDialog
        open={Boolean(membersTeam)}
        onOpenChange={(open) => !open && setMembersTeam(null)}
        team={membersTeam}
        departmentId={department.id}
      />
      <TransferEmployeesDialog
        open={transferOpen}
        onOpenChange={setTransferOpen}
        departmentId={department.id}
        departmentName={department.name}
        employeeIds={Array.from(selectedEmployees)}
        onDone={() => setSelectedEmployees(new Set())}
      />

      <Dialog open={statusOpen} onOpenChange={setStatusOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Change department status</DialogTitle>
            <DialogDescription>
              Inactive pauses the department without removing it. Archiving is a separate action
              with its own history entry.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-3">
            <div className="space-y-1.5">
              <Label htmlFor="department-status-change">Status</Label>
              <select
                id="department-status-change"
                className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={statusValue}
                onChange={(event) => setStatusValue(event.target.value)}
              >
                <option value="Draft">Draft</option>
                <option value="Active">Active</option>
                <option value="Inactive">Inactive</option>
              </select>
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="department-status-reason">Reason</Label>
              <Input
                id="department-status-reason"
                value={statusReason}
                onChange={(event) => setStatusReason(event.target.value)}
                placeholder="Reorganisation, hiring freeze…"
              />
            </div>
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={() => setStatusOpen(false)}>
              Cancel
            </Button>
            <Button onClick={submitStatus} disabled={changeStatus.isPending}>
              {changeStatus.isPending ? 'Saving…' : 'Save status'}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog open={archiveOpen} onOpenChange={setArchiveOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Archive department</DialogTitle>
            <DialogDescription>
              Archiving is blocked while employees or child departments remain. Move them first —
              the transfer history is kept.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-1.5">
            <Label htmlFor="department-archive">Reason (optional)</Label>
            <Input
              id="department-archive"
              value={archiveReason}
              onChange={(event) => setArchiveReason(event.target.value)}
              placeholder="Closed function, merged team…"
            />
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={() => setArchiveOpen(false)}>
              Cancel
            </Button>
            <Button
              variant="destructive"
              onClick={confirmArchive}
              disabled={archiveDepartment.isPending}
            >
              {archiveDepartment.isPending ? 'Archiving…' : 'Archive department'}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog open={deleteOpen} onOpenChange={setDeleteOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Delete department</DialogTitle>
            <DialogDescription>
              Deleting is permanent. Departments with employees, teams or transfer history
              must be archived instead.
            </DialogDescription>
          </DialogHeader>

          <DialogFooter>
            <Button variant="outline" onClick={() => setDeleteOpen(false)}>
              Cancel
            </Button>
            <Button
              variant="destructive"
              onClick={confirmDelete}
              disabled={deleteDepartment.isPending}
            >
              {deleteDepartment.isPending ? 'Deleting…' : 'Delete department'}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  )
}
