import { useEffect, useState } from 'react'
import {
  BadgeCheck,
  CheckCircle2,
  Clock,
  Download,
  FileText,
  ExternalLink,
  ListChecks,
  Loader2,
  Pencil,
  Plus,
  ShieldAlert,
  Trash2,
  TrendingUp,
  Upload,
} from 'lucide-react'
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
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ApiError } from '@/core/api/client'
import { queryKeys } from '@/core/api/queryClient'
import { useNotification } from '@/core/context/NotificationContext'
import { employeeApi } from '../api/employee.api'
import type { EmployeeChecklist, EmployeeDocument, SalaryRevision } from '../api/employee.types'
import {
  useAssetsTab,
  useAttendanceTab,
  useChecklistsTab,
  useCompensationTab,
  useHistoryTab,
  useLeavesTab,
  useProjectsTab,
  useTasksTab,
  useTimeLogsTab,
} from '../hooks/useEmployees'
import {
  DOCUMENT_TYPES,
  formatCurrency,
  formatDate,
  formatDateTime,
  labelize,
} from '../utils/employee.helpers'

const thClass =
  'px-3 py-2 text-left text-[10px] font-semibold uppercase tracking-wide text-text-soft'
const tdClass = 'px-3 py-2 text-xs text-text-sub'

function TabShell({
  title,
  description,
  isLoading,
  isError,
  isEmpty,
  emptyTitle,
  emptyHint,
  children,
}: {
  title: string
  description: string
  isLoading: boolean
  isError: boolean
  isEmpty: boolean
  emptyTitle: string
  emptyHint: string
  children: React.ReactNode
}) {
  return (
    <Card>
      <CardContent className="p-5">
        <div className="mb-4">
          <h2 className="text-xs font-semibold text-text-strong">{title}</h2>
          <p className="text-[11px] text-text-soft">{description}</p>
        </div>

        {isLoading ? (
          <div className="space-y-2">
            {Array.from({ length: 4 }).map((_, index) => (
              <div key={index} className="h-9 animate-pulse rounded-lg bg-bg-card-hover" />
            ))}
          </div>
        ) : isError ? (
          <div className="rounded-lg border border-dashed border-border p-6 text-center">
            <ShieldAlert className="mx-auto size-5 text-amber-500" />
            <p className="mt-2 text-xs text-text-strong">You do not have access to this section</p>
            <p className="text-[11px] text-text-soft">
              Ask an HR administrator for access to this employee's private records.
            </p>
          </div>
        ) : isEmpty ? (
          <div className="rounded-lg border border-dashed border-border p-8 text-center">
            <p className="text-xs font-medium text-text-strong">{emptyTitle}</p>
            <p className="mt-1 text-[11px] text-text-soft">{emptyHint}</p>
          </div>
        ) : (
          children
        )}
      </CardContent>
    </Card>
  )
}

function SummaryTile({ label, value }: { label: string; value: string | number }) {
  return (
    <div className="rounded-lg border border-border bg-bg-surface p-3">
      <p className="text-[10px] uppercase tracking-wide text-text-soft">{label}</p>
      <p className="mt-0.5 text-sm font-semibold text-text-strong">{value}</p>
    </div>
  )
}

const formatTime = (value?: string | null) => {
  if (!value) return '—'
  const parsed = new Date(value)
  return Number.isNaN(parsed.getTime())
    ? '—'
    : parsed.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}

export function AttendanceTab({ employeeId, active }: { employeeId: string; active: boolean }) {
  const { data, isLoading, isError } = useAttendanceTab(employeeId, active)

  return (
    <TabShell
      title="Attendance"
      description="Current month presence, late arrivals and recorded working hours."
      isLoading={isLoading}
      isError={isError}
      isEmpty={!data || data.records.length === 0}
      emptyTitle="No attendance records"
      emptyHint="Attendance appears here once the employee starts clocking in."
    >
      {data ? (
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-2 sm:grid-cols-5">
            <SummaryTile label="Present" value={data.presentDays} />
            <SummaryTile label="Absent" value={data.absentDays} />
            <SummaryTile label="Late" value={data.lateDays} />
            <SummaryTile label="On leave" value={data.leaveDays} />
            <SummaryTile label="Hours" value={`${data.totalHours.toFixed(1)}h`} />
          </div>

          <div className="overflow-x-auto">
            <table className="w-full min-w-[520px]">
              <thead>
                <tr className="border-b border-border">
                  <th className={thClass}>Date</th>
                  <th className={thClass}>Status</th>
                  <th className={thClass}>In</th>
                  <th className={thClass}>Out</th>
                  <th className={thClass}>Hours</th>
                  <th className={thClass}>Work mode</th>
                </tr>
              </thead>
              <tbody>
                {data.records.map((record) => (
                  <tr key={record.id} className="border-b border-border/60 last:border-0">
                    <td className={tdClass}>{formatDate(record.date)}</td>
                    <td className={tdClass}>
                      <Badge
                        variant={
                          record.status === 'Absent'
                            ? 'destructive'
                            : record.status === 'Late'
                              ? 'warning'
                              : 'success'
                        }
                      >
                        {labelize(record.status)}
                      </Badge>
                    </td>
                    <td className={tdClass}>{formatTime(record.clockIn)}</td>
                    <td className={tdClass}>{formatTime(record.clockOut)}</td>
                    <td className={tdClass}>{(record.totalMinutes / 60).toFixed(1)}h</td>
                    <td className={tdClass}>{labelize(record.workMode)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      ) : null}
    </TabShell>
  )
}

export function LeavesTab({ employeeId, active }: { employeeId: string; active: boolean }) {
  const { data, isLoading, isError } = useLeavesTab(employeeId, active)

  return (
    <TabShell
      title="Leave"
      description="Allocated balances and the latest leave requests, owned by the Leave module."
      isLoading={isLoading}
      isError={isError}
      isEmpty={!data || (data.balances.length === 0 && data.requests.length === 0)}
      emptyTitle="No leave data"
      emptyHint="Assign a leave policy to start tracking balances and requests."
    >
      {data ? (
        <div className="space-y-4">
          {data.balances.length > 0 ? (
            <div className="grid grid-cols-1 gap-2 sm:grid-cols-2 lg:grid-cols-3">
              {data.balances.map((balance) => (
                <div key={balance.id} className="rounded-lg border border-border bg-bg-surface p-3">
                  <div className="flex items-center justify-between text-xs">
                    <span className="font-medium text-text-strong">{balance.leaveType}</span>
                    <span className="text-text-soft">{balance.year}</span>
                  </div>
                  <p className="mt-1 text-sm font-semibold text-text-strong">
                    {balance.availableDays} <span className="text-[11px] text-text-soft">days left</span>
                  </p>
                  <p className="text-[11px] text-text-soft">
                    {balance.usedDays} used of {balance.entitledDays}
                  </p>
                </div>
              ))}
            </div>
          ) : null}

          {data.requests.length > 0 ? (
            <div className="overflow-x-auto">
              <table className="w-full min-w-[560px]">
                <thead>
                  <tr className="border-b border-border">
                    <th className={thClass}>Type</th>
                    <th className={thClass}>From</th>
                    <th className={thClass}>To</th>
                    <th className={thClass}>Days</th>
                    <th className={thClass}>Status</th>
                    <th className={thClass}>Applied</th>
                  </tr>
                </thead>
                <tbody>
                  {data.requests.map((request) => (
                    <tr key={request.id} className="border-b border-border/60 last:border-0">
                      <td className={tdClass}>{request.leaveType}</td>
                      <td className={tdClass}>{formatDate(request.startDate)}</td>
                      <td className={tdClass}>{formatDate(request.endDate)}</td>
                      <td className={tdClass}>{request.totalDays}</td>
                      <td className={tdClass}>
                        <Badge
                          variant={
                            request.status === 'Approved'
                              ? 'success'
                              : request.status === 'Rejected'
                                ? 'destructive'
                                : 'warning'
                          }
                        >
                          {labelize(request.status)}
                        </Badge>
                      </td>
                      <td className={tdClass}>{formatDate(request.appliedAt)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          ) : null}
        </div>
      ) : null}
    </TabShell>
  )
}

export function ProjectsTab({ employeeId, active }: { employeeId: string; active: boolean }) {
  const { data, isLoading, isError } = useProjectsTab(employeeId, active)

  return (
    <TabShell
      title="Projects"
      description="Project membership and allocated effort, owned by the Projects module."
      isLoading={isLoading}
      isError={isError}
      isEmpty={!data || data.length === 0}
      emptyTitle="No project assignments"
      emptyHint="Add this employee to a project from the Projects module."
    >
      <div className="overflow-x-auto">
        <table className="w-full min-w-[560px]">
          <thead>
            <tr className="border-b border-border">
              <th className={thClass}>Project</th>
              <th className={thClass}>Role</th>
              <th className={thClass}>Status</th>
              <th className={thClass}>Allocated</th>
              <th className={thClass}>Start</th>
            </tr>
          </thead>
          <tbody>
            {(data ?? []).map((project) => (
              <tr key={project.projectId} className="border-b border-border/60 last:border-0">
                <td className={tdClass}>
                  <p className="font-medium text-text-strong">{project.name}</p>
                  <p className="text-[11px] text-text-soft">{project.code}</p>
                </td>
                <td className={tdClass}>{project.role}</td>
                <td className={tdClass}>
                  <Badge variant={project.status === 'Active' ? 'success' : 'muted'}>
                    {labelize(project.status)}
                  </Badge>
                </td>
                <td className={tdClass}>{project.allocatedHours}h</td>
                <td className={tdClass}>{formatDate(project.startDate)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </TabShell>
  )
}

export function TasksTab({ employeeId, active }: { employeeId: string; active: boolean }) {
  const { data, isLoading, isError } = useTasksTab(employeeId, active)

  return (
    <TabShell
      title="Tasks"
      description="Assigned work with overdue detection, owned by the Tasks module."
      isLoading={isLoading}
      isError={isError}
      isEmpty={!data || data.length === 0}
      emptyTitle="No assigned tasks"
      emptyHint="Tasks assigned to this employee will appear here."
    >
      <div className="overflow-x-auto">
        <table className="w-full min-w-[620px]">
          <thead>
            <tr className="border-b border-border">
              <th className={thClass}>Task</th>
              <th className={thClass}>Project</th>
              <th className={thClass}>Status</th>
              <th className={thClass}>Priority</th>
              <th className={thClass}>Due</th>
              <th className={thClass}>Hours</th>
            </tr>
          </thead>
          <tbody>
            {(data ?? []).map((task) => (
              <tr key={task.id} className="border-b border-border/60 last:border-0">
                <td className={tdClass}>
                  <span className="font-medium text-text-strong">{task.title}</span>
                  {task.isOverdue ? (
                    <Badge variant="destructive" className="ml-2">
                      Overdue
                    </Badge>
                  ) : null}
                </td>
                <td className={tdClass}>{task.projectName}</td>
                <td className={tdClass}>
                  <Badge variant={task.status === 'Done' ? 'success' : 'info'}>
                    {labelize(task.status)}
                  </Badge>
                </td>
                <td className={tdClass}>{labelize(task.priority)}</td>
                <td className={tdClass}>{formatDate(task.dueDate)}</td>
                <td className={tdClass}>
                  {task.actualHours.toFixed(1)} / {task.estimatedHours.toFixed(1)}h
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </TabShell>
  )
}

export function TimeTrackingTab({ employeeId, active }: { employeeId: string; active: boolean }) {
  const { data, isLoading, isError } = useTimeLogsTab(employeeId, active)
  const totalHours = (data ?? []).reduce((sum, log) => sum + log.hours, 0)

  return (
    <TabShell
      title="Time tracking"
      description="Timesheet entries for the last 30 days, owned by the Time Tracking module."
      isLoading={isLoading}
      isError={isError}
      isEmpty={!data || data.length === 0}
      emptyTitle="No time logs"
      emptyHint="Logged hours from projects and timesheets appear here."
    >
      <div className="space-y-3">
        <div className="grid grid-cols-2 gap-2 sm:grid-cols-3">
          <SummaryTile label="Logged hours" value={`${totalHours.toFixed(1)}h`} />
          <SummaryTile label="Entries" value={(data ?? []).length} />
          <SummaryTile
            label="Billable hours"
            value={`${(data ?? []).filter((log) => log.billable).reduce((sum, log) => sum + log.hours, 0).toFixed(1)}h`}
          />
        </div>

        <div className="overflow-x-auto">
          <table className="w-full min-w-[560px]">
            <thead>
              <tr className="border-b border-border">
                <th className={thClass}>Date</th>
                <th className={thClass}>Project</th>
                <th className={thClass}>Task</th>
                <th className={thClass}>Hours</th>
                <th className={thClass}>Billable</th>
              </tr>
            </thead>
            <tbody>
              {(data ?? []).map((log) => (
                <tr key={log.id} className="border-b border-border/60 last:border-0">
                  <td className={tdClass}>{formatDate(log.date)}</td>
                  <td className={tdClass}>{log.projectName}</td>
                  <td className={tdClass}>{log.taskTitle ?? '—'}</td>
                  <td className={tdClass}>{log.hours.toFixed(1)}h</td>
                  <td className={tdClass}>
                    <Badge variant={log.billable ? 'success' : 'muted'}>
                      {log.billable ? 'Billable' : 'Internal'}
                    </Badge>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </TabShell>
  )
}

export function AssetsTab({ employeeId, active }: { employeeId: string; active: boolean }) {
  const { data, isLoading, isError } = useAssetsTab(employeeId, active)

  return (
    <TabShell
      title="Assets"
      description="Assigned equipment and return history, owned by the Assets module."
      isLoading={isLoading}
      isError={isError}
      isEmpty={!data || data.length === 0}
      emptyTitle="No assigned assets"
      emptyHint="Assign a laptop, phone or accessory from the Assets module."
    >
      <div className="overflow-x-auto">
        <table className="w-full min-w-[620px]">
          <thead>
            <tr className="border-b border-border">
              <th className={thClass}>Asset</th>
              <th className={thClass}>Category</th>
              <th className={thClass}>Serial</th>
              <th className={thClass}>Assigned</th>
              <th className={thClass}>Returned</th>
              <th className={thClass}>Condition</th>
            </tr>
          </thead>
          <tbody>
            {(data ?? []).map((asset) => (
              <tr key={asset.assignmentId} className="border-b border-border/60 last:border-0">
                <td className={tdClass}>
                  <p className="font-medium text-text-strong">{asset.name}</p>
                  <p className="text-[11px] text-text-soft">{asset.assetTag}</p>
                </td>
                <td className={tdClass}>{asset.category ?? '—'}</td>
                <td className={tdClass}>{asset.serialNumber ?? '—'}</td>
                <td className={tdClass}>{formatDate(asset.assignedAt)}</td>
                <td className={tdClass}>
                  {asset.returnedAt ? (
                    formatDate(asset.returnedAt)
                  ) : (
                    <Badge variant="success">In use</Badge>
                  )}
                </td>
                <td className={tdClass}>
                  {asset.conditionOnReturn ?? asset.conditionOnAssign}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </TabShell>
  )
}

function AddDocumentDialog({
  employeeId,
  open,
  onOpenChange,
  onSaved,
}: {
  employeeId: string
  open: boolean
  onOpenChange: (open: boolean) => void
  onSaved: () => void
}) {
  const { success, error } = useNotification()
  const [mode, setMode] = useState<'upload' | 'link'>('upload')
  const [file, setFile] = useState<File | null>(null)
  const [title, setTitle] = useState('')
  const [type, setType] = useState('Identity')
  const [fileUrl, setFileUrl] = useState('')
  const [fileName, setFileName] = useState('')
  const [expiresAt, setExpiresAt] = useState('')
  const [notes, setNotes] = useState('')

  const reset = () => {
    setTitle('')
    setType('Identity')
    setFileUrl('')
    setFileName('')
    setExpiresAt('')
    setNotes('')
    setFile(null)
    setMode('upload')
  }

  const addDocument = useMutation({
    mutationFn: () => {
      if (mode === 'upload') {
        if (!file) throw new ApiError('Choose a file to upload', 400)

        const formData = new FormData()
        formData.append('file', file)
        formData.append('type', type)
        formData.append('title', title.trim())
        if (expiresAt) formData.append('expiresAt', `${expiresAt}T00:00:00Z`)
        if (notes.trim()) formData.append('notes', notes.trim())

        return employeeApi.uploadDocument(employeeId, formData)
      }

      return employeeApi.addDocument(employeeId, {
        type,
        title: title.trim(),
        fileName: fileName.trim() || title.trim(),
        fileUrl: fileUrl.trim(),
        expiresAt: expiresAt ? `${expiresAt}T00:00:00Z` : null,
        notes: notes.trim() || null,
      })
    },
    onSuccess: () => {
      success('Document added', 'The document is now part of the employee record.')
      onOpenChange(false)
      reset()
      onSaved()
    },
    onError: (err) => {
      error('Could not add document', err instanceof ApiError ? err.message : 'Try again.')
    },
  })

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Add employee document</DialogTitle>
          <DialogDescription>
            Upload the file itself (PDF, image or Word document up to 10 MB) or register a link to
            an external document store.
          </DialogDescription>
        </DialogHeader>

        <form
          className="space-y-3"
          onSubmit={(event) => {
            event.preventDefault()
            const ready =
              title.trim() && (mode === 'upload' ? Boolean(file) : Boolean(fileUrl.trim()))
            if (ready) addDocument.mutate()
          }}
        >
          <div className="flex gap-1 rounded-lg border border-border p-1">
            {(['upload', 'link'] as const).map((option) => (
              <button
                key={option}
                type="button"
                onClick={() => setMode(option)}
                className={
                  mode === option
                    ? 'flex-1 rounded-md bg-text-strong px-2 py-1.5 text-[11px] font-medium text-bg-base'
                    : 'flex-1 rounded-md px-2 py-1.5 text-[11px] font-medium text-text-sub hover:bg-bg-card-hover'
                }
              >
                {option === 'upload' ? 'Upload file' : 'External link'}
              </button>
            ))}
          </div>
          <div className="space-y-1.5">
            <Label htmlFor="doc-title">Document title *</Label>
            <Input
              id="doc-title"
              value={title}
              onChange={(event) => setTitle(event.target.value)}
              placeholder="Passport, offer letter, degree certificate…"
            />
          </div>

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            <div className="space-y-1.5">
              <Label htmlFor="doc-type">Category</Label>
              <select
                id="doc-type"
                className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={type}
                onChange={(event) => setType(event.target.value)}
              >
                {DOCUMENT_TYPES.map((option) => (
                  <option key={option} value={option}>
                    {option}
                  </option>
                ))}
              </select>
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="doc-expiry">Expires on</Label>
              <Input
                id="doc-expiry"
                type="date"
                value={expiresAt}
                onChange={(event) => setExpiresAt(event.target.value)}
              />
            </div>
          </div>

          {mode === 'upload' ? (
            <div className="space-y-1.5">
              <Label htmlFor="doc-file">File *</Label>
              <label
                htmlFor="doc-file"
                className="flex cursor-pointer items-center gap-2 rounded-md border border-dashed border-border px-3 py-2.5 text-xs text-text-sub hover:bg-bg-card-hover"
              >
                <Upload className="size-4 text-text-soft" />
                <span className="truncate">
                  {file ? file.name : 'Choose a PDF, image or Word document'}
                </span>
              </label>
              <input
                id="doc-file"
                type="file"
                className="hidden"
                accept=".pdf,.png,.jpg,.jpeg,.doc,.docx"
                onChange={(event) => setFile(event.target.files?.[0] ?? null)}
              />
              {file ? (
                <p className="text-[10px] text-text-soft">
                  {(file.size / 1024).toFixed(0)} KB · stored securely on this workspace
                </p>
              ) : null}
            </div>
          ) : (
            <>
              <div className="space-y-1.5">
                <Label htmlFor="doc-url">Document link *</Label>
                <Input
                  id="doc-url"
                  value={fileUrl}
                  onChange={(event) => setFileUrl(event.target.value)}
                  placeholder="https://files.example.com/passport.pdf"
                />
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="doc-file-name">File name</Label>
                <Input
                  id="doc-file-name"
                  value={fileName}
                  onChange={(event) => setFileName(event.target.value)}
                  placeholder="passport.pdf"
                />
              </div>
            </>
          )}

          <div className="space-y-1.5">
            <Label htmlFor="doc-notes">Notes</Label>
            <Input
              id="doc-notes"
              value={notes}
              onChange={(event) => setNotes(event.target.value)}
              placeholder="Any review notes for HR"
            />
          </div>

          <DialogFooter>
            <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
              Cancel
            </Button>
            <Button
              type="submit"
              disabled={
                !title.trim() ||
                (mode === 'upload' ? !file : !fileUrl.trim()) ||
                addDocument.isPending
              }
            >
              {addDocument.isPending
                ? mode === 'upload'
                  ? 'Uploading…'
                  : 'Saving…'
                : mode === 'upload'
                  ? 'Upload document'
                  : 'Add document'}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}

export function DocumentsTab({
  employeeId,
  active,
  canEdit,
}: {
  employeeId: string
  active: boolean
  canEdit: boolean
}) {
  const queryClient = useQueryClient()
  const { success, error } = useNotification()
  const [addOpen, setAddOpen] = useState(false)
  const [verifyingId, setVerifyingId] = useState<string | null>(null)
  const [downloadingId, setDownloadingId] = useState<string | null>(null)
  const [removingId, setRemovingId] = useState<string | null>(null)

  // Lazy: the query only runs when the Documents tab becomes active.
  const documentsQuery = useQuery({
    queryKey: [...queryKeys.employees.detail(employeeId), 'documents-tab'],
    queryFn: () => employeeApi.detail(employeeId),
    enabled: active,
    retry: false,
  })

  const refresh = () => {
    queryClient.invalidateQueries({ queryKey: queryKeys.employees.detail(employeeId) })
    documentsQuery.refetch()
  }

  const verify = async (document: EmployeeDocument) => {
    setVerifyingId(document.id)
    try {
      await employeeApi.verifyDocument(document.id, !document.isVerified)
      success(document.isVerified ? 'Verification removed' : 'Document verified', document.title)
      refresh()
    } catch (err) {
      error('Could not update verification', err instanceof ApiError ? err.message : 'Try again.')
    } finally {
      setVerifyingId(null)
    }
  }

  const download = async (document: EmployeeDocument) => {
    setDownloadingId(document.id)
    try {
      const blob = await employeeApi.downloadDocument(document.id)
      const url = URL.createObjectURL(blob)
      const link = window.document.createElement('a')
      link.href = url
      link.download = document.fileName
      link.click()
      URL.revokeObjectURL(url)
    } catch (err) {
      error('Could not download document', err instanceof ApiError ? err.message : 'Try again.')
    } finally {
      setDownloadingId(null)
    }
  }

  const remove = async (document: EmployeeDocument) => {
    setRemovingId(document.id)
    try {
      await employeeApi.deleteDocument(document.id)
      success('Document removed', document.title)
      refresh()
    } catch (err) {
      error('Could not remove document', err instanceof ApiError ? err.message : 'Try again.')
    } finally {
      setRemovingId(null)
    }
  }

  const items = documentsQuery.data?.documents ?? []

  return (
    <>
      {canEdit ? (
        <div className="flex justify-end">
          <Button size="sm" onClick={() => setAddOpen(true)}>
            <Plus className="mr-1.5 size-4" />
            Add document
          </Button>
        </div>
      ) : null}

      <TabShell
        title="Documents"
        description="Categorised employee documents with expiry tracking and verification."
        isLoading={active && documentsQuery.isPending}
        isError={documentsQuery.isError}
        isEmpty={items.length === 0}
        emptyTitle="No documents on file"
        emptyHint={
          canEdit
            ? 'Add the offer letter, identity proof or signed agreements to complete the record.'
            : 'Documents uploaded by HR will appear here.'
        }
      >
        <div className="space-y-3">
          <div className="overflow-x-auto">
            <table className="w-full min-w-[700px]">
              <thead>
                <tr className="border-b border-border">
                  <th className={thClass}>Document</th>
                  <th className={thClass}>Category</th>
                  <th className={thClass}>Uploaded</th>
                  <th className={thClass}>Expires</th>
                  <th className={thClass}>Status</th>
                  <th className={thClass}>Actions</th>
                </tr>
              </thead>
              <tbody>
                {items.map((document) => (
                  <tr key={document.id} className="border-b border-border/60 last:border-0">
                    <td className={tdClass}>
                      <p className="font-medium text-text-strong">{document.title}</p>
                      <p className="text-[11px] text-text-soft">
                      {document.fileName}
                      {document.sizeBytes
                        ? ` · ${(document.sizeBytes / 1024).toFixed(0)} KB`
                        : ''}
                    </p>
                    </td>
                    <td className={tdClass}>{labelize(document.type)}</td>
                    <td className={tdClass}>
                      {formatDate(document.uploadedAt)}
                      {document.uploadedBy ? (
                        <span className="block text-[10px] text-text-soft">
                          by {document.uploadedBy}
                        </span>
                      ) : null}
                    </td>
                    <td className={tdClass}>{formatDate(document.expiresAt)}</td>
                    <td className={tdClass}>
                      <Badge variant={document.isVerified ? 'success' : 'warning'}>
                        {document.isVerified ? 'Verified' : 'Pending'}
                      </Badge>
                    </td>
                    <td className={tdClass}>
                      <div className="flex items-center gap-1">
                        {document.hasStoredFile ? (
                          <Button
                            variant="ghost"
                            size="sm"
                            title="Download document"
                            disabled={downloadingId === document.id}
                            onClick={() => download(document)}
                          >
                            {downloadingId === document.id ? (
                              <Loader2 className="size-4 animate-spin" />
                            ) : (
                              <Download className="size-4" />
                            )}
                          </Button>
                        ) : (
                          <Button variant="ghost" size="sm" asChild>
                            <a
                              href={document.fileUrl}
                              target="_blank"
                              rel="noreferrer"
                              title="Open document"
                            >
                              <ExternalLink className="size-4" />
                            </a>
                          </Button>
                        )}
                        {canEdit ? (
                          <>
                            <Button
                              variant="ghost"
                              size="sm"
                              title={document.isVerified ? 'Remove verification' : 'Verify document'}
                              disabled={verifyingId === document.id}
                              onClick={() => verify(document)}
                            >
                              {verifyingId === document.id ? (
                                <Loader2 className="size-4 animate-spin" />
                              ) : (
                                <BadgeCheck className="size-4" />
                              )}
                            </Button>
                            <Button
                              variant="ghost"
                              size="sm"
                              title="Remove document"
                              disabled={removingId === document.id}
                              onClick={() => remove(document)}
                            >
                              {removingId === document.id ? (
                                <Loader2 className="size-4 animate-spin" />
                              ) : (
                                <Trash2 className="size-4 text-rose-500" />
                              )}
                            </Button>
                          </>
                        ) : null}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      </TabShell>

      <AddDocumentDialog
        employeeId={employeeId}
        open={addOpen}
        onOpenChange={setAddOpen}
        onSaved={refresh}
      />
    </>
  )
}

export function CompensationTab({
  employeeId,
  active,
  canManage,
}: {
  employeeId: string
  active: boolean
  canManage?: boolean
}) {
  const queryClient = useQueryClient()
  const { success, error } = useNotification()
  const { data, isLoading, isError } = useCompensationTab(employeeId, active)

  const [editorOpen, setEditorOpen] = useState(false)
  const [editingRevision, setEditingRevision] = useState<SalaryRevision | null>(null)
  const [removingId, setRemovingId] = useState<string | null>(null)

  const refresh = () => {
    queryClient.invalidateQueries({ queryKey: queryKeys.employees.tab(employeeId, 'compensation') })
    queryClient.invalidateQueries({ queryKey: queryKeys.employees.history(employeeId) })
  }

  const removeRevision = async (revision: SalaryRevision) => {
    setRemovingId(revision.id)
    try {
      await employeeApi.deleteCompensationRevision(employeeId, revision.id)
      success('Revision deleted', `Effective ${formatDate(revision.effectiveFrom)}`)
      refresh()
    } catch (err) {
      error('Could not delete revision', err instanceof ApiError ? err.message : 'Try again.')
    } finally {
      setRemovingId(null)
    }
  }

  if (active && data && !data.canView) {
    return (
      <Card>
        <CardContent className="p-8 text-center">
          <ShieldAlert className="mx-auto size-6 text-amber-500" />
          <h2 className="mt-2 text-sm font-semibold text-text-strong">
            Compensation is restricted
          </h2>
          <p className="mx-auto mt-1 max-w-md text-xs text-text-sub">
            Salary information requires the payroll permission, or access to your own record. Ask a
            payroll administrator if you need visibility.
          </p>
        </CardContent>
      </Card>
    )
  }

  return (
    <>
      {canManage ? (
        <div className="flex justify-end">
          <Button
            size="sm"
            onClick={() => {
              setEditingRevision(null)
              setEditorOpen(true)
            }}
          >
            <Plus className="mr-1.5 size-4" />
            New revision
          </Button>
        </div>
      ) : null}

      <TabShell
      title="Compensation"
      description="Effective-dated salary revisions, owned by the Payroll module."
      isLoading={isLoading}
      isError={isError}
      isEmpty={!data || data.components.length === 0}
      emptyTitle="No salary structure"
      emptyHint="Set up a salary structure from the Payroll module."
    >
      {data ? (
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-2 sm:grid-cols-4">
            <SummaryTile label="Currency" value={data.currency ?? '—'} />
            <SummaryTile label="Gross" value={formatCurrency(data.gross, data.currency)} />
            <SummaryTile label="Net" value={formatCurrency(data.net, data.currency)} />
            <SummaryTile label="Revisions" value={data.history.length} />
          </div>

          <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
            <div className="rounded-lg border border-border">
              <div className="border-b border-border px-3 py-2">
                <p className="flex items-center gap-1.5 text-xs font-semibold text-text-strong">
                  <TrendingUp className="size-3.5" /> Structure
                </p>
              </div>
              <ul className="divide-y divide-border/60">
                {data.components.map((component) => (
                  <li
                    key={component.label}
                    className="flex items-center justify-between px-3 py-2 text-xs"
                  >
                    <span className="text-text-sub">{component.label}</span>
                    <span
                      className={
                        component.kind === 'deduction'
                          ? 'text-rose-500'
                          : 'text-text-strong'
                      }
                    >
                      {formatCurrency(component.amount, data.currency)}
                    </span>
                  </li>
                ))}
              </ul>
            </div>

            <div className="rounded-lg border border-border">
              <div className="border-b border-border px-3 py-2">
                <p className="flex items-center gap-1.5 text-xs font-semibold text-text-strong">
                  <Clock className="size-3.5" /> Revision history
                </p>
              </div>
              <ul className="divide-y divide-border/60">
                {data.history.map((revision) => (
                  <li key={revision.id} className="px-3 py-2">
                    <div className="flex items-center justify-between gap-2 text-xs">
                      <span className="text-text-strong">
                        {formatCurrency(revision.gross, data.currency)} gross
                      </span>
                      <div className="flex items-center gap-1">
                        <Badge variant={revision.isActive ? 'success' : 'muted'}>
                          {revision.isActive ? 'Active' : 'Previous'}
                        </Badge>
                        {canManage ? (
                          <>
                            <Button
                              variant="ghost"
                              size="sm"
                              title="Edit revision"
                              onClick={() => {
                                setEditingRevision(revision)
                                setEditorOpen(true)
                              }}
                            >
                              <Pencil className="size-3.5" />
                            </Button>
                            <Button
                              variant="ghost"
                              size="sm"
                              title="Delete revision"
                              disabled={removingId === revision.id}
                              onClick={() => removeRevision(revision)}
                            >
                              {removingId === revision.id ? (
                                <Loader2 className="size-3.5 animate-spin" />
                              ) : (
                                <Trash2 className="size-3.5 text-rose-500" />
                              )}
                            </Button>
                          </>
                        ) : null}
                      </div>
                    </div>
                    <p className="text-[11px] text-text-soft">
                      From {formatDate(revision.effectiveFrom)}
                      {revision.effectiveTo ? ` to ${formatDate(revision.effectiveTo)}` : ''}
                      {revision.reason ? ` · ${revision.reason}` : ''}
                    </p>
                  </li>
                ))}
              </ul>
            </div>
          </div>
        </div>
      ) : null}
    </TabShell>

      <SalaryRevisionDialog
        employeeId={employeeId}
        open={editorOpen}
        revision={editingRevision}
        currency={data?.currency ?? null}
        onOpenChange={setEditorOpen}
        onSaved={refresh}
      />
    </>
  )
}

const REVISION_COMPONENTS = [
  { key: 'basic', label: 'Basic' },
  { key: 'hra', label: 'HRA' },
  { key: 'conveyance', label: 'Conveyance' },
  { key: 'medicalAllowance', label: 'Medical' },
  { key: 'specialAllowance', label: 'Special allowance' },
  { key: 'providentFund', label: 'Provident fund' },
  { key: 'professionalTax', label: 'Professional tax' },
  { key: 'tds', label: 'TDS' },
] as const

type RevisionKey = (typeof REVISION_COMPONENTS)[number]['key']
type RevisionForm = Record<RevisionKey, string>

const emptyRevisionForm = (): RevisionForm => ({
  basic: '',
  hra: '',
  conveyance: '',
  medicalAllowance: '',
  specialAllowance: '',
  providentFund: '',
  professionalTax: '',
  tds: '',
})

function SalaryRevisionDialog({
  employeeId,
  open,
  revision,
  currency,
  onOpenChange,
  onSaved,
}: {
  employeeId: string
  open: boolean
  revision: SalaryRevision | null
  currency?: string | null
  onOpenChange: (open: boolean) => void
  onSaved: () => void
}) {
  const { success, error } = useNotification()
  const [form, setForm] = useState<RevisionForm>(emptyRevisionForm)
  const [effectiveFrom, setEffectiveFrom] = useState('')
  const [currencyCode, setCurrencyCode] = useState('USD')
  const [reason, setReason] = useState('')

  useEffect(() => {
    if (!open) return

    setForm(
      revision
        ? {
            basic: String(revision.basic),
            hra: String(revision.hra),
            conveyance: String(revision.conveyance),
            medicalAllowance: String(revision.medicalAllowance),
            specialAllowance: String(revision.specialAllowance),
            providentFund: String(revision.providentFund),
            professionalTax: String(revision.professionalTax),
            tds: String(revision.tds),
          }
        : emptyRevisionForm()
    )
    setEffectiveFrom(revision?.effectiveFrom ?? new Date().toISOString().slice(0, 10))
    setCurrencyCode(revision?.currency ?? currency ?? 'USD')
    setReason(revision?.reason ?? '')
  }, [open, revision, currency])

  const amount = (key: RevisionKey) => Number(form[key] || 0) || 0
  const gross =
    amount('basic') +
    amount('hra') +
    amount('conveyance') +
    amount('medicalAllowance') +
    amount('specialAllowance')
  const deductions = amount('providentFund') + amount('professionalTax') + amount('tds')

  const save = useMutation({
    mutationFn: () => {
      const payload = {
        basic: amount('basic'),
        hra: amount('hra'),
        conveyance: amount('conveyance'),
        medicalAllowance: amount('medicalAllowance'),
        specialAllowance: amount('specialAllowance'),
        providentFund: amount('providentFund'),
        professionalTax: amount('professionalTax'),
        tds: amount('tds'),
        currency: currencyCode.trim() || 'USD',
        effectiveFrom,
        revisionReason: reason.trim() || null,
      }

      return revision
        ? employeeApi.updateCompensationRevision(employeeId, revision.id, payload)
        : employeeApi.createCompensationRevision(employeeId, payload)
    },
    onSuccess: () => {
      success(
        revision ? 'Revision updated' : 'Revision created',
        `Effective ${formatDate(effectiveFrom)}. Earlier revisions close the day before.`
      )
      onOpenChange(false)
      onSaved()
    },
    onError: (err) => {
      error('Could not save revision', err instanceof ApiError ? err.message : 'Try again.')
    },
  })

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{revision ? 'Edit salary revision' : 'New salary revision'}</DialogTitle>
          <DialogDescription>
            Revisions are effective-dated. Saving re-derives every window so payroll always reads a
            single active structure.
          </DialogDescription>
        </DialogHeader>

        <form
          className="space-y-3"
          onSubmit={(event) => {
            event.preventDefault()
            if (effectiveFrom) save.mutate()
          }}
        >
          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-1.5">
              <Label htmlFor="revision-effective">Effective from *</Label>
              <Input
                id="revision-effective"
                type="date"
                value={effectiveFrom}
                onChange={(event) => setEffectiveFrom(event.target.value)}
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="revision-currency">Currency</Label>
              <Input
                id="revision-currency"
                value={currencyCode}
                maxLength={3}
                onChange={(event) => setCurrencyCode(event.target.value.toUpperCase())}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            {REVISION_COMPONENTS.map((component) => (
              <div key={component.key} className="space-y-1.5">
                <Label htmlFor={`revision-${component.key}`}>{component.label}</Label>
                <Input
                  id={`revision-${component.key}`}
                  type="number"
                  min={0}
                  step="0.01"
                  value={form[component.key]}
                  onChange={(event) =>
                    setForm((current) => ({ ...current, [component.key]: event.target.value }))
                  }
                />
              </div>
            ))}
          </div>

          <div className="grid grid-cols-2 gap-3 rounded-lg border border-border bg-bg-surface p-3">
            <div>
              <p className="text-[10px] uppercase tracking-wide text-text-soft">Gross</p>
              <p className="text-sm font-semibold text-text-strong">
                {formatCurrency(gross, currencyCode)}
              </p>
            </div>
            <div>
              <p className="text-[10px] uppercase tracking-wide text-text-soft">Net</p>
              <p className="text-sm font-semibold text-text-strong">
                {formatCurrency(gross - deductions, currencyCode)}
              </p>
            </div>
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="revision-reason">Reason</Label>
            <Input
              id="revision-reason"
              value={reason}
              onChange={(event) => setReason(event.target.value)}
              placeholder="Annual appraisal, promotion, correction…"
            />
          </div>

          <DialogFooter>
            <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
              Cancel
            </Button>
            <Button type="submit" disabled={!effectiveFrom || save.isPending}>
              {save.isPending ? 'Saving…' : revision ? 'Save revision' : 'Create revision'}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}

const CHECKLIST_OWNERS = ['Hr', 'Manager', 'Employee', 'It', 'Finance'] as const

export function ChecklistTab({
  employeeId,
  active,
  canEdit,
}: {
  employeeId: string
  active: boolean
  canEdit: boolean
}) {
  const queryClient = useQueryClient()
  const { success, error } = useNotification()
  const { data, isLoading, isError } = useChecklistsTab(employeeId, active)

  const [busyKey, setBusyKey] = useState<string | null>(null)
  const [newTask, setNewTask] = useState<{ checklistId: string; title: string; owner: string } | null>(
    null
  )

  const refresh = () => {
    queryClient.invalidateQueries({ queryKey: queryKeys.employees.tab(employeeId, 'checklists') })
    queryClient.invalidateQueries({ queryKey: queryKeys.employees.history(employeeId) })
    queryClient.invalidateQueries({ queryKey: queryKeys.employees.detail(employeeId) })
  }

  const start = async (kind: 'Onboarding' | 'Offboarding') => {
    setBusyKey(kind)
    try {
      await employeeApi.startChecklist(employeeId, { kind })
      success(`${kind} started`, 'The default checklist was copied onto this record.')
      refresh()
    } catch (err) {
      error(`Could not start ${kind.toLowerCase()}`, err instanceof ApiError ? err.message : 'Try again.')
    } finally {
      setBusyKey(null)
    }
  }

  const toggleTask = async (checklistId: string, taskId: string, completed: boolean) => {
    setBusyKey(taskId)
    try {
      await employeeApi.updateChecklistTask(checklistId, taskId, {
        status: completed ? 'Pending' : 'Completed',
      })
      refresh()
    } catch (err) {
      error('Could not update item', err instanceof ApiError ? err.message : 'Try again.')
    } finally {
      setBusyKey(null)
    }
  }

  const removeTask = async (checklistId: string, taskId: string) => {
    setBusyKey(taskId)
    try {
      await employeeApi.removeChecklistTask(checklistId, taskId)
      refresh()
    } catch (err) {
      error('Could not remove item', err instanceof ApiError ? err.message : 'Try again.')
    } finally {
      setBusyKey(null)
    }
  }

  const addTask = async () => {
    if (!newTask || !newTask.title.trim()) return

    setBusyKey(`add-${newTask.checklistId}`)
    try {
      await employeeApi.addChecklistTask(newTask.checklistId, {
        title: newTask.title.trim(),
        category: 'General',
        owner: newTask.owner,
        isRequired: false,
      })
      success('Item added', newTask.title.trim())
      setNewTask(null)
      refresh()
    } catch (err) {
      error('Could not add item', err instanceof ApiError ? err.message : 'Try again.')
    } finally {
      setBusyKey(null)
    }
  }

  const checklists = data ?? []

  return (
    <>
      {canEdit ? (
        <div className="flex flex-wrap justify-end gap-2">
          <Button
            variant="outline"
            size="sm"
            disabled={busyKey === 'Onboarding'}
            onClick={() => start('Onboarding')}
          >
            <Plus className="mr-1.5 size-4" />
            Start onboarding
          </Button>
          <Button
            variant="outline"
            size="sm"
            disabled={busyKey === 'Offboarding'}
            onClick={() => start('Offboarding')}
          >
            <Plus className="mr-1.5 size-4" />
            Start offboarding
          </Button>
        </div>
      ) : null}

      <TabShell
        title="Onboarding & offboarding"
        description="Checklists, owners and sign-off for the employee lifecycle."
        isLoading={active && isLoading}
        isError={isError}
        isEmpty={checklists.length === 0}
        emptyTitle="No lifecycle checklist yet"
        emptyHint={
          canEdit
            ? 'Start onboarding or offboarding to copy the standard item set onto this record.'
            : 'HR will start a checklist when the process begins.'
        }
      >
        <div className="space-y-4">
          {checklists.map((checklist: EmployeeChecklist) => (
            <div key={checklist.id} className="rounded-lg border border-border">
              <div className="border-b border-border px-3 py-2.5">
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <div className="flex items-center gap-2">
                    <ListChecks className="size-4 text-text-soft" />
                    <p className="text-xs font-semibold text-text-strong">
                      {labelize(checklist.kind)}
                    </p>
                    <Badge variant={checklist.status === 'Completed' ? 'success' : 'info'}>
                      {labelize(checklist.status)}
                    </Badge>
                  </div>
                  <p className="text-[11px] text-text-soft">
                    {checklist.completedTasks}/{checklist.totalTasks} done
                    {checklist.dueDate ? ` · due ${formatDate(checklist.dueDate)}` : ''}
                  </p>
                </div>

                <div className="mt-2 h-1.5 w-full overflow-hidden rounded-full bg-bg-card-hover">
                  <div
                    className="h-full rounded-full bg-primary transition-all"
                    style={{ width: `${checklist.progress}%` }}
                  />
                </div>
                <p className="mt-1 text-[10px] text-text-soft">
                  {checklist.templateName ?? 'Custom checklist'} · started{' '}
                  {formatDate(checklist.startDate)}
                </p>
              </div>

              <ul className="divide-y divide-border/60">
                {checklist.tasks.map((task) => {
                  const completed = task.status === 'Completed' || task.status === 'Skipped'

                  return (
                    <li key={task.id} className="flex items-start gap-2 px-3 py-2">
                      <button
                        type="button"
                        disabled={!canEdit || busyKey === task.id}
                        onClick={() => toggleTask(checklist.id, task.id, completed)}
                        title={completed ? 'Mark as pending' : 'Mark as completed'}
                        className="mt-0.5 shrink-0 text-text-soft disabled:opacity-60"
                      >
                        {busyKey === task.id ? (
                          <Loader2 className="size-4 animate-spin" />
                        ) : (
                          <CheckCircle2
                            className={completed ? 'size-4 text-emerald-500' : 'size-4'}
                          />
                        )}
                      </button>

                      <div className="min-w-0 flex-1">
                        <p
                          className={
                            completed
                              ? 'text-xs text-text-soft line-through'
                              : 'text-xs font-medium text-text-strong'
                          }
                        >
                          {task.title}
                          {task.isRequired ? (
                            <span className="ml-1 text-[10px] text-rose-500">required</span>
                          ) : null}
                        </p>
                        {task.description ? (
                          <p className="text-[11px] text-text-soft">{task.description}</p>
                        ) : null}
                        <p className="text-[10px] text-text-soft">
                          {task.category} · {labelize(task.owner)}
                          {task.dueDate ? ` · due ${formatDate(task.dueDate)}` : ''}
                          {task.completedBy ? ` · signed off by ${task.completedBy}` : ''}
                        </p>
                      </div>

                      {canEdit ? (
                        <Button
                          variant="ghost"
                          size="sm"
                          title="Remove item"
                          disabled={busyKey === task.id}
                          onClick={() => removeTask(checklist.id, task.id)}
                        >
                          <Trash2 className="size-3.5 text-rose-500" />
                        </Button>
                      ) : null}
                    </li>
                  )
                })}
              </ul>

              {canEdit ? (
                <div className="flex flex-wrap items-center gap-2 border-t border-border px-3 py-2">
                  <Input
                    className="h-8 flex-1"
                    placeholder="Add an item for this run…"
                    value={newTask?.checklistId === checklist.id ? newTask.title : ''}
                    onChange={(event) =>
                      setNewTask({
                        checklistId: checklist.id,
                        title: event.target.value,
                        owner: newTask?.checklistId === checklist.id ? newTask.owner : 'Hr',
                      })
                    }
                  />
                  <select
                    className="h-8 rounded-md border border-input bg-background px-2 text-[11px] text-foreground"
                    value={newTask?.checklistId === checklist.id ? newTask.owner : 'Hr'}
                    onChange={(event) =>
                      setNewTask({
                        checklistId: checklist.id,
                        title: newTask?.checklistId === checklist.id ? newTask.title : '',
                        owner: event.target.value,
                      })
                    }
                  >
                    {CHECKLIST_OWNERS.map((owner) => (
                      <option key={owner} value={owner}>
                        {owner}
                      </option>
                    ))}
                  </select>
                  <Button
                    variant="outline"
                    size="sm"
                    disabled={
                      busyKey === `add-${checklist.id}` ||
                      newTask?.checklistId !== checklist.id ||
                      !newTask.title.trim()
                    }
                    onClick={addTask}
                  >
                    Add
                  </Button>
                </div>
              ) : null}
            </div>
          ))}
        </div>
      </TabShell>
    </>
  )
}

export function ActivityTab({ employeeId, active }: { employeeId: string; active: boolean }) {
  const { data, isLoading, isError } = useHistoryTab(employeeId, active)

  return (
    <TabShell
      title="Activity"
      description="Immutable audit trail of profile, employment, document and status changes."
      isLoading={isLoading}
      isError={isError}
      isEmpty={!data || data.length === 0}
      emptyTitle="No recorded activity"
      emptyHint="Profile edits, status changes and document actions appear here."
    >
      <ol className="space-y-4">
        {(data ?? []).map((entry) => (
          <li key={entry.id} className="flex gap-3">
            <span className="mt-1 grid size-6 shrink-0 place-items-center rounded-full bg-primary/10 text-primary">
              <FileText className="size-3" />
            </span>
            <div className="min-w-0 flex-1 rounded-lg border border-border bg-bg-surface p-3">
              <div className="flex flex-wrap items-center gap-2">
                <p className="text-xs font-medium text-text-strong">
                  {entry.details || labelize(entry.action)}
                </p>
                <Badge variant="outline">{labelize(entry.action)}</Badge>
              </div>
              {entry.previousValue || entry.newValue ? (
                <p className="mt-1 text-[11px] text-text-sub">
                  {entry.previousValue ?? '—'} → {entry.newValue ?? '—'}
                </p>
              ) : null}
              <p className="mt-1 text-[11px] text-text-soft">
                {entry.entity} · {entry.performedBy} · {formatDateTime(entry.occurredAt)}
              </p>
            </div>
          </li>
        ))}
      </ol>
    </TabShell>
  )
}
