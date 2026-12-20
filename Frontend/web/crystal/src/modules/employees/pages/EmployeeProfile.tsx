import { useContext, useMemo, useState } from 'react'
import { createPortal } from 'react-dom'
import { useNavigate } from '@tanstack/react-router'
import {
  AlertTriangle,
  Archive,
  ArchiveRestore,
  ArrowLeft,
  Briefcase,
  Building2,
  CalendarCheck,
  CalendarDays,
  ClipboardCheck,
  ClipboardList,
  Clock,
  FileText,
  FolderKanban,
  IdCard,
  Mail,
  MapPin,
  Pencil,
  Phone,
  Plus,
  UserRound,
  Users,
} from 'lucide-react'
import {
  Avatar,
  AvatarFallback,
  AvatarImage,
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
import { PageHeaderContext } from '../../../components/layout/PageHeaderContext'
import { ApiError } from '@/core/api/client'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'
import { useQueryClient } from '@tanstack/react-query'
import { queryKeys } from '@/core/api/queryClient'
import { employeeApi } from '../api/employee.api'
import {
  useArchiveEmployee,
  useChangeEmployeeStatus,
  useDepartments,
  useDesignations,
  useEmployeeDetail,
  useEmployeeDirectoryOptions,
  useEmployeeWorkspace,
  useHistoryTab,
  useRestoreEmployee,
} from '../hooks/useEmployees'
import { EditEmployeeDialog } from '../components/EditEmployeeDialog'
import {
  ActivityTab,
  AssetsTab,
  AttendanceTab,
  ChecklistTab,
  CompensationTab,
  DocumentsTab,
  LeavesTab,
  ProjectsTab,
  TasksTab,
  TimeTrackingTab,
} from '../components/EmployeeRelatedTabs'
import {
  EMPLOYEE_STATUSES,
  dateInputValue,
  formatDate,
  formatDateTime,
  initials,
  labelize,
} from '../utils/employee.helpers'

const TABS = [
  'overview',
  'personal',
  'employment',
  'onboarding',
  'attendance',
  'leaves',
  'projects',
  'tasks',
  'time',
  'documents',
  'assets',
  'compensation',
  'activity',
] as const

type ProfileTab = (typeof TABS)[number]

const TAB_LABELS: Record<ProfileTab, string> = {
  overview: 'Overview',
  personal: 'Personal',
  employment: 'Employment',
  onboarding: 'Onboarding',
  attendance: 'Attendance',
  leaves: 'Leaves',
  projects: 'Projects',
  tasks: 'Tasks',
  time: 'Time tracking',
  documents: 'Documents',
  assets: 'Assets',
  compensation: 'Compensation',
  activity: 'Activity',
}

function Info({
  label,
  value,
  icon: Icon,
}: {
  label: string
  value?: string | number | null
  icon?: typeof Mail
}) {
  return (
    <div className="flex min-w-0 items-start gap-2">
      {Icon ? <Icon className="mt-0.5 size-3.5 shrink-0 text-text-soft" aria-hidden="true" /> : null}
      <div className="min-w-0">
        <p className="text-[10px] uppercase tracking-wide text-text-soft">{label}</p>
        <p className="truncate text-xs text-text-strong">
          {value === '' || value === null || value === undefined ? '—' : value}
        </p>
      </div>
    </div>
  )
}

function MetricTile({
  label,
  value,
  hint,
  icon: Icon,
}: {
  label: string
  value: string | number
  hint: string
  icon: typeof Clock
}) {
  return (
    <div className="group relative overflow-hidden rounded-2xl border border-border bg-bg-card p-4 transition-shadow hover:shadow-sm">
      <div className="flex items-start justify-between gap-3">
        <p className="text-[10px] font-medium uppercase tracking-wide text-text-soft">{label}</p>
        <span className="grid size-9 shrink-0 place-items-center rounded-xl bg-primary/10 text-primary">
          <Icon className="size-4" />
        </span>
      </div>
      <p className="mt-2 text-2xl font-medium tracking-tight text-text-strong">{value}</p>
      <p className="mt-1 text-[11px] text-text-soft">{hint}</p>
      <span className="absolute inset-x-0 bottom-0 h-0.5 bg-gradient-to-r from-emerald-500/70 via-sky-500/50 to-transparent" />
    </div>
  )
}

export default function EmployeeProfilePage({ employeeId }: { employeeId: string }) {
  const navigate = useNavigate()
  const pageHeaderHosts = useContext(PageHeaderContext)
  const queryClient = useQueryClient()
  const { can } = usePermissions()
  const { success, error, info } = useNotification()

  const [tab, setTab] = useState<ProfileTab>('overview')
  const [editOpen, setEditOpen] = useState(false)
  const [statusOpen, setStatusOpen] = useState(false)
  const [archiveOpen, setArchiveOpen] = useState(false)
  const [emergencyOpen, setEmergencyOpen] = useState(false)

  const [nextStatus, setNextStatus] = useState('Active')
  const [statusReason, setStatusReason] = useState('')
  const [exitDate, setExitDate] = useState('')
  const [archiveReason, setArchiveReason] = useState('')

  const [contactName, setContactName] = useState('')
  const [contactRelationship, setContactRelationship] = useState('')
  const [contactPhone, setContactPhone] = useState('')
  const [contactEmail, setContactEmail] = useState('')
  const [savingContact, setSavingContact] = useState(false)

  const { data, isLoading, isError, refetch } = useEmployeeDetail(employeeId)
  const workspace = useEmployeeWorkspace(employeeId)
  const employmentHistory = useHistoryTab(employeeId, tab === 'employment')

  const { data: departments } = useDepartments(editOpen)
  const { data: designations } = useDesignations(editOpen)
  const { data: managers } = useEmployeeDirectoryOptions(editOpen)

  const changeStatus = useChangeEmployeeStatus()
  const archiveEmployee = useArchiveEmployee()
  const restoreEmployee = useRestoreEmployee()

  const employee = data?.employee
  const canEdit = can('employees', 'update')
  const canArchive = can('employees', 'archive')

  const openStatusDialog = () => {
    if (!employee) return
    setNextStatus(employee.status)
    setStatusReason('')
    setExitDate(dateInputValue(employee.lastWorkingDay))
    setStatusOpen(true)
  }

  const openEmergencyDialog = () => {
    setContactName(data?.emergencyContact?.name ?? '')
    setContactRelationship(data?.emergencyContact?.relationship ?? '')
    setContactPhone(data?.emergencyContact?.phoneNumber ?? '')
    setContactEmail(data?.emergencyContact?.email ?? '')
    setEmergencyOpen(true)
  }

  const saveEmergencyContact = async () => {
    if (!contactName.trim() || !contactPhone.trim()) {
      info('Contact details incomplete', 'A name and phone number are required.')
      return
    }

    setSavingContact(true)
    try {
      await employeeApi.upsertEmergencyContact(employeeId, {
        name: contactName.trim(),
        relationship: contactRelationship.trim() || 'Contact',
        phoneNumber: contactPhone.trim(),
        email: contactEmail.trim() || null,
      })
      success('Emergency contact saved', 'The personal record was updated.')
      setEmergencyOpen(false)
      queryClient.invalidateQueries({ queryKey: queryKeys.employees.detail(employeeId) })
    } catch (err) {
      error('Could not save contact', err instanceof ApiError ? err.message : 'Try again.')
    } finally {
      setSavingContact(false)
    }
  }

  const submitStatusChange = async () => {
    if (!employee) return
    try {
      await changeStatus.mutateAsync({
        id: employee.id,
        status: nextStatus,
        exitDate: exitDate ? `${exitDate}T00:00:00Z` : null,
        reason: statusReason.trim() || null,
      })
      success('Status updated', `${employee.fullName} is now ${labelize(nextStatus)}.`)
      setStatusOpen(false)
    } catch (err) {
      error('Could not change status', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const submitArchive = async () => {
    if (!employee) return
    try {
      await archiveEmployee.mutateAsync({ id: employee.id, reason: archiveReason })
      success('Employee archived', 'The record is preserved and can be restored.')
      setArchiveOpen(false)
      setArchiveReason('')
    } catch (err) {
      error('Could not archive employee', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const handleRestore = async () => {
    if (!employee) return
    try {
      await restoreEmployee.mutateAsync(employee.id)
      success('Employee restored', 'The record is active again.')
    } catch (err) {
      error('Could not restore employee', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const employmentChanges = useMemo(
    () =>
      (employmentHistory.data ?? []).filter(
        (entry) => entry.entity === 'Employment' || entry.entity === 'Work configuration'
      ),
    [employmentHistory.data]
  )

  if (isLoading) {
    return (
      <div className="p-4 md:p-6">
        <div className="mx-auto max-w-7xl space-y-4">
          <div className="h-40 animate-pulse rounded-2xl bg-bg-card" />
          <div className="h-10 animate-pulse rounded-xl bg-bg-card" />
          <div className="h-64 animate-pulse rounded-xl bg-bg-card" />
        </div>
      </div>
    )
  }

  if (isError || !employee) {
    return (
      <div className="p-4 md:p-6">
        <div className="mx-auto max-w-lg rounded-2xl border border-border bg-bg-card p-8 text-center">
          <AlertTriangle className="mx-auto size-6 text-amber-500" />
          <h1 className="mt-3 text-sm font-semibold text-text-strong">Employee not found</h1>
          <p className="mt-1 text-xs text-text-sub">
            The record may have been removed or belongs to another workspace.
          </p>
          <div className="mt-4 flex justify-center gap-2">
            <Button variant="outline" onClick={() => refetch()}>
              Retry
            </Button>
            <Button onClick={() => navigate({ to: '/employees' })}>Back to directory</Button>
          </div>
        </div>
      </div>
    )
  }

  return (
    <div className="p-4 md:p-6">
      {pageHeaderHosts.heading
        ? createPortal(
            <h1 className="truncate text-lg font-medium tracking-tight text-text-strong">
              {employee.fullName}
            </h1>,
            pageHeaderHosts.heading
          )
        : null}
      {pageHeaderHosts.actions
        ? createPortal(
            <div className="flex items-center gap-2">
              {canEdit ? (
                <>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={openStatusDialog}
                    disabled={archiveEmployee.isPending || restoreEmployee.isPending}
                  >
                    Change status
                  </Button>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setEditOpen(true)}
                    disabled={archiveEmployee.isPending || restoreEmployee.isPending}
                  >
                    <Pencil className="mr-1.5 size-4" />
                    Edit
                  </Button>
                </>
              ) : null}
              {canArchive && !employee.isArchived ? (
                <Button
                  variant="outline"
                  size="sm"
                  onClick={() => setArchiveOpen(true)}
                  disabled={archiveEmployee.isPending || restoreEmployee.isPending}
                >
                  <Archive className="mr-1.5 size-4" />
                  Archive
                </Button>
              ) : null}
              {canArchive && employee.isArchived ? (
                <Button
                  variant="outline"
                  size="sm"
                  onClick={handleRestore}
                  disabled={archiveEmployee.isPending || restoreEmployee.isPending}
                >
                  <ArchiveRestore className="mr-1.5 size-4" />
                  Restore
                </Button>
              ) : null}
            </div>,
            pageHeaderHosts.actions
          )
        : null}
      {pageHeaderHosts.tabs
        ? createPortal(
            <div className="flex min-w-0 items-center justify-between gap-4">
              <nav
                className="employee-profile-tabs flex min-w-0 flex-1 items-center gap-2 overflow-x-auto"
                aria-label="Employee profile sections"
              >
                {TABS.map((entry) => (
                  <button
                    key={entry}
                    type="button"
                    onClick={() => setTab(entry)}
                    aria-current={tab === entry ? 'page' : undefined}
                    className={cn(
                      'whitespace-nowrap rounded-full border px-3 py-1.5 text-xs font-normal transition-colors',
                      tab === entry
                        ? 'border-primary/30 bg-primary-light text-primary'
                        : 'border-border bg-bg-card text-text-sub hover:bg-bg-card-hover hover:text-text-strong'
                    )}
                  >
                    {TAB_LABELS[entry]}
                  </button>
                ))}
              </nav>
              <Button
                variant="outline"
                size="sm"
                onClick={() => navigate({ to: '/employees' })}
                className="shrink-0"
              >
                <ArrowLeft className="mr-1.5 size-4" />
                Back
              </Button>
            </div>,
            pageHeaderHosts.tabs
          )
        : null}
      <div className="mx-auto max-w-7xl space-y-4">
        {tab === 'overview' ? (
          <div className="space-y-4">
            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4">
              <Card className="overflow-hidden">
                <CardContent className="flex h-full items-center gap-3 p-4">
                  <Avatar className="size-12 shrink-0 rounded-xl">
                    {employee.photoUrl ? <AvatarImage src={employee.photoUrl} alt="" /> : null}
                    <AvatarFallback className="rounded-xl bg-primary/15 text-sm font-medium text-primary">
                      {initials(employee.fullName)}
                    </AvatarFallback>
                  </Avatar>
                  <div className="min-w-0 flex-1">
                    <div className="flex items-center justify-between gap-2 text-[10px] text-text-sub">
                      <span className="truncate font-medium uppercase tracking-wide">
                        Profile completion
                      </span>
                      <span className="shrink-0 text-text-strong">
                        {employee.profileCompletion}%
                      </span>
                    </div>
                    <div className="mt-2 h-1.5 overflow-hidden rounded-full bg-bg-card-hover">
                      <div
                        className="h-full rounded-full bg-gradient-to-r from-emerald-500 to-sky-500"
                        style={{ width: `${employee.profileCompletion}%` }}
                      />
                    </div>
                  </div>
                </CardContent>
              </Card>
              {!workspace.isError ? (
                <>
                  <MetricTile
                    label="Present this month"
                    value={workspace.data?.presentDays ?? 0}
                    hint={`${workspace.data?.lateDays ?? 0} late arrivals`}
                    icon={CalendarDays}
                  />
                  <MetricTile
                    label="Leave available"
                    value={`${workspace.data?.availableLeaveDays ?? 0} days`}
                    hint="Across assigned policies"
                    icon={Users}
                  />
                  <MetricTile
                    label="Active projects"
                    value={workspace.data?.activeProjects ?? 0}
                    hint={`${workspace.data?.openTasks ?? 0} open tasks`}
                    icon={FolderKanban}
                  />
                  <MetricTile
                    label="Logged hours"
                    value={`${workspace.data?.totalHours ?? 0}h`}
                    hint={`${workspace.data?.activeAssets ?? 0} assigned assets`}
                    icon={Clock}
                  />
                  <MetricTile
                    label="Open tasks"
                    value={workspace.data?.openTasks ?? 0}
                    hint="Tasks requiring action"
                    icon={ClipboardList}
                  />
                  <MetricTile
                    label="Overdue tasks"
                    value={workspace.data?.overdueTasks ?? 0}
                    hint="Tasks past their due date"
                    icon={AlertTriangle}
                  />
                  <MetricTile
                    label="Absent days"
                    value={workspace.data?.absentDays ?? 0}
                    hint="Recorded absences"
                    icon={UserRound}
                  />
                </>
              ) : null}
            </div>
            {workspace.isError ? (
              <Card>
                <CardContent className="p-8 text-center">
                  <AlertTriangle className="mx-auto size-6 text-amber-500" />
                  <p className="mt-2 text-xs font-semibold text-text-strong">
                    This workspace section is restricted
                  </p>
                  <p className="mt-1 text-[11px] text-text-soft">
                    You can see the directory entry but not this employee's private records.
                  </p>
                </CardContent>
              </Card>
            ) : (
              <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1.7fr)_minmax(18rem,1fr)]">
                <Card>
                  <CardContent className="p-5">
                    <div className="mb-5">
                      <h2 className="text-sm font-medium text-text-strong">Employment overview</h2>
                      <p className="mt-1 text-[11px] text-text-soft">
                        Team placement and key employment details.
                      </p>
                    </div>

                    <div className="grid gap-4 md:grid-cols-2">
                      <section className="rounded-xl border border-border bg-bg-surface p-4">
                        <h3 className="mb-4 text-[11px] font-medium uppercase tracking-wide text-text-sub">
                          Team & role
                        </h3>
                        <div className="grid grid-cols-2 gap-x-4 gap-y-4">
                          <Info
                            icon={IdCard}
                            label="Employee ID"
                            value={employee.employeeCode}
                          />
                          <Info
                            icon={Building2}
                            label="Department"
                            value={employee.departmentName}
                          />
                          <Info
                            icon={Briefcase}
                            label="Designation"
                            value={employee.designationTitle}
                          />
                          <Info icon={Briefcase} label="Job title" value={employee.jobTitle} />
                          <Info
                            icon={Users}
                            label="Reporting manager"
                            value={employee.managerName}
                          />
                        </div>
                      </section>

                      <section className="rounded-xl border border-border bg-bg-surface p-4">
                        <h3 className="mb-4 text-[11px] font-medium uppercase tracking-wide text-text-sub">
                          Employment
                        </h3>
                        <div className="grid grid-cols-2 gap-x-4 gap-y-4">
                          <Info
                            icon={Briefcase}
                            label="Employment type"
                            value={labelize(employee.employmentType)}
                          />
                          <Info icon={MapPin} label="Work mode" value={labelize(employee.workMode)} />
                          <Info
                            icon={CalendarDays}
                            label="Joined"
                            value={formatDate(employee.dateOfJoining)}
                          />
                          <Info
                            icon={CalendarCheck}
                            label="Probation ends"
                            value={formatDate(employee.probationEndsAt)}
                          />
                          <Info
                            icon={CalendarDays}
                            label="Weekly working days"
                            value={employee.weeklyWorkingDays}
                          />
                          <Info
                            icon={FileText}
                            label="Document status"
                            value={`${workspace.data?.documentCount ?? 0} files · ${
                              workspace.data?.pendingDocumentCount ?? 0
                            } pending`}
                          />
                          <Info
                            icon={ClipboardCheck}
                            label="Onboarding"
                            value={labelize(employee.onboardingStatus)}
                          />
                        </div>
                      </section>
                    </div>
                  </CardContent>
                </Card>

                <Card>
                  <CardContent className="flex h-full flex-col p-5">
                    <div className="mb-4">
                      <h2 className="text-sm font-medium text-text-strong">Recent activity</h2>
                      <p className="mt-1 text-[11px] text-text-soft">Latest recorded changes.</p>
                    </div>

                    {(workspace.data?.recentActivity ?? []).length === 0 ? (
                      <p className="text-xs text-text-soft">No activity recorded yet.</p>
                    ) : (
                      <ol className="ml-1 space-y-4 border-l border-border pl-4">
                        {(workspace.data?.recentActivity ?? []).map((entry) => (
                          <li key={entry.id} className="relative">
                            <span className="absolute -left-[1.32rem] top-1 size-2 rounded-full bg-primary ring-4 ring-bg-card" />
                            <p className="text-[11px] text-text-strong">
                              {entry.details || labelize(entry.action)}
                            </p>
                            <p className="mt-1 text-[10px] text-text-soft">
                              {formatDateTime(entry.occurredAt)}
                            </p>
                          </li>
                        ))}
                      </ol>
                    )}

                    <Button
                      variant="ghost"
                      size="sm"
                      className="mt-auto w-full pt-4 text-primary"
                      onClick={() => setTab('activity')}
                    >
                      View full audit trail
                    </Button>
                  </CardContent>
                </Card>
              </div>
            )}
          </div>
        ) : null}

        {tab === 'personal' ? (
          <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
            <Card>
              <CardContent className="p-5">
                <div className="mb-4 flex items-start justify-between">
                  <div>
                    <h2 className="text-xs font-semibold text-text-strong">Personal details</h2>
                    <p className="text-[11px] text-text-soft">
                      Private information, restricted to HR and authorised managers.
                    </p>
                  </div>
                  {canEdit ? (
                    <Button variant="outline" size="sm" onClick={() => setEditOpen(true)}>
                      <Pencil className="mr-1.5 size-4" />
                      Edit
                    </Button>
                  ) : null}
                </div>

                {!data?.canViewSensitive ? (
                  <p className="rounded-lg border border-dashed border-border p-4 text-xs text-text-soft">
                    You do not have access to this employee's personal information.
                  </p>
                ) : (
                  <div className="grid grid-cols-2 gap-4">
                    <Info label="Date of birth" value={formatDate(employee.dateOfBirth)} />
                    <Info label="Gender" value={employee.gender} />
                    <Info label="Marital status" value={employee.maritalStatus} />
                    <Info label="Personal email" value={employee.personalEmail} />
                    <Info label="Alternate phone" value={employee.alternatePhone} />
                    <Info label="Profile completion" value={`${employee.profileCompletion}%`} />
                    <Info label="Current address" value={employee.address} />
                    <Info label="Permanent address" value={employee.permanentAddress} />
                    <Info label="City" value={employee.city} />
                    <Info label="Country" value={employee.country} />
                  </div>
                )}

                <Separator className="my-4" />

                <div className="space-y-2 text-xs text-text-sub">
                  <p className="flex items-center gap-2">
                    <Mail className="size-3.5 text-text-soft" /> {employee.email}
                  </p>
                  <p className="flex items-center gap-2">
                    <Phone className="size-3.5 text-text-soft" /> {employee.phoneNumber}
                  </p>
                  <p className="flex items-center gap-2">
                    <MapPin className="size-3.5 text-text-soft" />
                    {employee.workLocation ?? employee.officeLocation ?? 'No location'}
                  </p>
                </div>
              </CardContent>
            </Card>

            <Card>
              <CardContent className="p-5">
                <div className="mb-4 flex items-start justify-between">
                  <div>
                    <h2 className="text-xs font-semibold text-text-strong">Emergency contact</h2>
                    <p className="text-[11px] text-text-soft">
                      Who the workspace should contact if something happens.
                    </p>
                  </div>
                  {canEdit && data?.canViewSensitive ? (
                    <Button variant="outline" size="sm" onClick={openEmergencyDialog}>
                      {data?.emergencyContact ? 'Update' : 'Add'}
                    </Button>
                  ) : null}
                </div>

                {data?.emergencyContact ? (
                  <div className="rounded-xl border border-border bg-bg-surface p-4">
                    <p className="text-sm font-semibold text-text-strong">
                      {data.emergencyContact.name}
                    </p>
                    <p className="text-xs text-text-sub">
                      {data.emergencyContact.relationship}
                    </p>
                    <Separator className="my-3" />
                    <p className="text-xs text-text-sub">{data.emergencyContact.phoneNumber}</p>
                    {data.emergencyContact.email ? (
                      <p className="text-xs text-text-sub">{data.emergencyContact.email}</p>
                    ) : null}
                  </div>
                ) : (
                  <div className="rounded-xl border border-dashed border-border p-6 text-center">
                    <p className="text-xs text-text-sub">No emergency contact on file.</p>
                    {canEdit && data?.canViewSensitive ? (
                      <Button variant="outline" size="sm" className="mt-2" onClick={openEmergencyDialog}>
                        <Plus className="mr-1.5 size-4" />
                        Add contact
                      </Button>
                    ) : null}
                  </div>
                )}
              </CardContent>
            </Card>
          </div>
        ) : null}

        {tab === 'employment' ? (
          <div className="grid grid-cols-1 gap-4 lg:grid-cols-3">
            <Card className="lg:col-span-2">
              <CardContent className="p-5">
                <h2 className="text-xs font-semibold text-text-strong">Employment details</h2>
                <p className="mb-4 text-[11px] text-text-soft">
                  Role, reporting line and work configuration.
                </p>

                <div className="grid grid-cols-2 gap-4 sm:grid-cols-3">
                  <Info label="Status" value={labelize(employee.status)} />
                  <Info label="Employment type" value={labelize(employee.employmentType)} />
                  <Info label="Employee ID" value={employee.employeeCode} />
                  <Info label="Department" value={employee.departmentName} />
                  <Info label="Designation" value={employee.designationTitle} />
                  <Info label="Job title" value={employee.jobTitle} />
                  <Info label="Reporting manager" value={employee.managerName} />
                  <Info label="Joined" value={formatDate(employee.dateOfJoining)} />
                  <Info label="Confirmation date" value={formatDate(employee.confirmationDate)} />
                  <Info label="Probation ends" value={formatDate(employee.probationEndsAt)} />
                  <Info label="Notice period" value={employee.noticePeriodDays ? `${employee.noticePeriodDays} days` : '—'} />
                  <Info label="Last working day" value={formatDate(employee.lastWorkingDay)} />
                  <Info label="Work mode" value={labelize(employee.workMode)} />
                  <Info label="Weekly working days" value={employee.weeklyWorkingDays} />
                  <Info label="Work location" value={employee.workLocation} />
                </div>
              </CardContent>
            </Card>

            <Card>
              <CardContent className="p-5">
                <h2 className="text-xs font-semibold text-text-strong">Employment history</h2>
                <p className="mb-3 text-[11px] text-text-soft">
                  Department, designation and reporting changes.
                </p>

                {employmentHistory.isLoading ? (
                  <div className="space-y-2">
                    <div className="h-10 animate-pulse rounded-lg bg-bg-card-hover" />
                    <div className="h-10 animate-pulse rounded-lg bg-bg-card-hover" />
                  </div>
                ) : employmentChanges.length === 0 ? (
                  <p className="text-xs text-text-soft">No employment changes recorded.</p>
                ) : (
                  <ol className="space-y-3">
                    {employmentChanges.slice(0, 10).map((entry) => (
                      <li key={entry.id} className="border-l-2 border-primary/30 pl-3">
                        <p className="text-[11px] text-text-strong">
                          {entry.details || labelize(entry.action)}
                        </p>
                        {entry.previousValue || entry.newValue ? (
                          <p className="text-[10px] text-text-sub">
                            {entry.previousValue ?? '—'} → {entry.newValue ?? '—'}
                          </p>
                        ) : null}
                        <p className="text-[10px] text-text-soft">
                          {formatDateTime(entry.occurredAt)}
                        </p>
                      </li>
                    ))}
                  </ol>
                )}
              </CardContent>
            </Card>
          </div>
        ) : null}

        {tab === 'onboarding' ? (
          <ChecklistTab employeeId={employeeId} active canEdit={canEdit} />
        ) : null}
        {tab === 'attendance' ? <AttendanceTab employeeId={employeeId} active /> : null}
        {tab === 'leaves' ? <LeavesTab employeeId={employeeId} active /> : null}
        {tab === 'projects' ? <ProjectsTab employeeId={employeeId} active /> : null}
        {tab === 'tasks' ? <TasksTab employeeId={employeeId} active /> : null}
        {tab === 'time' ? <TimeTrackingTab employeeId={employeeId} active /> : null}
        {tab === 'documents' ? (
          <DocumentsTab employeeId={employeeId} active canEdit={canEdit} />
        ) : null}
        {tab === 'assets' ? <AssetsTab employeeId={employeeId} active /> : null}
        {tab === 'compensation' ? (
          <CompensationTab employeeId={employeeId} active canManage={can('payroll', 'update')} />
        ) : null}
        {tab === 'activity' ? <ActivityTab employeeId={employeeId} active /> : null}

      </div>

      {editOpen ? (
        <EditEmployeeDialog
          employee={employee}
          open={editOpen}
          onOpenChange={setEditOpen}
          departments={departments ?? []}
          designations={designations ?? []}
          managers={managers?.items ?? []}
          onSaved={() => refetch()}
        />
      ) : null}

      <Dialog open={statusOpen} onOpenChange={setStatusOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Change employment status</DialogTitle>
            <DialogDescription>
              Exiting or suspending an employee also disables their workspace login. Historical
              records are always preserved.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-3">
            <div className="space-y-1.5">
              <Label htmlFor="status-select">New status</Label>
              <select
                id="status-select"
                className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={nextStatus}
                onChange={(event) => setNextStatus(event.target.value)}
              >
                {EMPLOYEE_STATUSES.map((status) => (
                  <option key={status} value={status}>
                    {labelize(status)}
                  </option>
                ))}
              </select>
            </div>

            <div className="space-y-1.5">
              <Label htmlFor="exit-date">Effective / last working day</Label>
              <Input
                id="exit-date"
                type="date"
                value={exitDate}
                onChange={(event) => setExitDate(event.target.value)}
              />
            </div>

            <div className="space-y-1.5">
              <Label htmlFor="status-reason">Reason</Label>
              <Input
                id="status-reason"
                value={statusReason}
                onChange={(event) => setStatusReason(event.target.value)}
                placeholder="Confirmed after probation, resignation received…"
              />
            </div>
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={() => setStatusOpen(false)}>
              Cancel
            </Button>
            <Button
              onClick={submitStatusChange}
              disabled={changeStatus.isPending || nextStatus === employee.status}
            >
              {changeStatus.isPending ? 'Updating…' : 'Apply status'}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog open={archiveOpen} onOpenChange={setArchiveOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Archive employee</DialogTitle>
            <DialogDescription>
              Archiving removes {employee.fullName} from the active directory without deleting the
              record, documents or history.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-1.5">
            <Label htmlFor="profile-archive-reason">Reason (optional)</Label>
            <Input
              id="profile-archive-reason"
              value={archiveReason}
              onChange={(event) => setArchiveReason(event.target.value)}
            />
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={() => setArchiveOpen(false)}>
              Cancel
            </Button>
            <Button
              variant="destructive"
              onClick={submitArchive}
              disabled={archiveEmployee.isPending}
            >
              {archiveEmployee.isPending ? 'Archiving…' : 'Archive employee'}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog open={emergencyOpen} onOpenChange={setEmergencyOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Emergency contact</DialogTitle>
            <DialogDescription>
              Saved to the employee's personal record and visible to HR.
            </DialogDescription>
          </DialogHeader>

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            <div className="space-y-1.5">
              <Label htmlFor="contact-name">Name *</Label>
              <Input
                id="contact-name"
                value={contactName}
                onChange={(event) => setContactName(event.target.value)}
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="contact-relationship">Relationship</Label>
              <Input
                id="contact-relationship"
                value={contactRelationship}
                onChange={(event) => setContactRelationship(event.target.value)}
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="contact-phone">Phone *</Label>
              <Input
                id="contact-phone"
                value={contactPhone}
                onChange={(event) => setContactPhone(event.target.value)}
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="contact-email">Email</Label>
              <Input
                id="contact-email"
                type="email"
                value={contactEmail}
                onChange={(event) => setContactEmail(event.target.value)}
              />
            </div>
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={() => setEmergencyOpen(false)}>
              Cancel
            </Button>
            <Button onClick={saveEmergencyContact} disabled={savingContact}>
              {savingContact ? 'Saving…' : 'Save contact'}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  )
}
