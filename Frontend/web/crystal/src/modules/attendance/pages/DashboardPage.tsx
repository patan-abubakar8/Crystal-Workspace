import { useEffect, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ChevronLeft, ChevronRight, Clock, LogIn, LogOut, Timer } from 'lucide-react'
import {
  Badge,
  Button,
  Card,
  CardContent,
  Separator,
} from '@/components/ui'
import { cn } from '@/lib/utils'
import { apiClient, ApiError } from '@/core/api/client'
import { queryKeys } from '@/core/api/queryClient'
import { useNotification } from '@/core/context/NotificationContext'

interface AttendanceRecord {
  id: string
  employeeName: string
  employeeCode?: string | null
  departmentName?: string | null
  date: string
  clockIn?: string | null
  clockOut?: string | null
  totalMinutes: number
  status: string
  workMode: string
  isRegularized: boolean
}

interface AttendanceToday {
  record: AttendanceRecord | null
  isClockedIn: boolean
  policyName?: string | null
  workStart?: string | null
  workEnd?: string | null
}

interface AttendanceSummary {
  totalDays: number
  presentDays: number
  lateDays: number
  absentDays: number
  leaveDays: number
  totalHours: number
  overtimeHours: number
  attendanceRate: number
}

interface AttendancePolicy {
  id: string
  name: string
  workStartTime: string
  workEndTime: string
  graceMinutes: number
  minimumHours: number
  halfDayHours: number
  weekendDays: string
  isDefault: boolean
  isActive: boolean
}

interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

const STATUSES = [
  'Present',
  'Late',
  'Absent',
  'HalfDay',
  'OnLeave',
  'Remote',
  'Holiday',
  'Weekend',
]

const PAGE_SIZE = 10

const STATUS_VARIANT: Record<
  string,
  'success' | 'warning' | 'info' | 'muted' | 'destructive'
> = {
  Present: 'success',
  Late: 'warning',
  Absent: 'destructive',
  HalfDay: 'warning',
  OnLeave: 'info',
  Remote: 'info',
  Holiday: 'muted',
  Weekend: 'muted',
}

const labelize = (value: string) => value.replace(/([a-z])([A-Z])/g, '$1 $2')

const formatTime = (iso?: string | null) => {
  if (!iso) return 'â€”'
  const parsed = new Date(iso)
  return Number.isNaN(parsed.getTime())
    ? 'â€”'
    : parsed.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}

const formatDate = (value?: string | null) => {
  if (!value) return 'â€”'
  const parsed = new Date(value)
  return Number.isNaN(parsed.getTime()) ? 'â€”' : parsed.toLocaleDateString()
}

const formatDuration = (minutes: number) => {
  const total = Math.max(0, Math.round(minutes))
  return `${Math.floor(total / 60)}h ${total % 60}m`
}

const pad = (value: number) => String(value).padStart(2, '0')

export default function AttendanceDashboardPage() {
  const { success, error } = useNotification()
  const queryClient = useQueryClient()

  const [monthDate, setMonthDate] = useState(
    () => new Date(new Date().getFullYear(), new Date().getMonth(), 1)
  )
  const [status, setStatus] = useState('')
  const [page, setPage] = useState(1)
  const [now, setNow] = useState(() => Date.now())

  const year = monthDate.getFullYear()
  const month = monthDate.getMonth() + 1
  const fromDate = `${year}-${pad(month)}-01`
  const toDate = `${year}-${pad(month)}-${new Date(year, month, 0).getDate()}`

  useEffect(() => {
    setPage(1)
  }, [year, month, status])

  const { data: today } = useQuery({
    queryKey: queryKeys.attendance.today,
    queryFn: () => apiClient.get<AttendanceToday>('/attendance/today'),
    retry: false,
  })

  const { data: summary } = useQuery({
    queryKey: queryKeys.attendance.summary(undefined, undefined, year, month),
    queryFn: () =>
      apiClient.get<AttendanceSummary>(`/attendance/summary?year=${year}&month=${month}`),
    retry: false,
  })

  const { data: records, isLoading } = useQuery({
    queryKey: queryKeys.attendance.list({ fromDate, toDate, status, page }),
    queryFn: () => {
      const query = new URLSearchParams({
        fromDate,
        toDate,
        page: String(page),
        pageSize: String(PAGE_SIZE),
      })
      if (status) query.set('status', status)
      return apiClient.get<PagedResult<AttendanceRecord>>(`/attendance/records?${query}`)
    },
  })

  const { data: policies } = useQuery({
    queryKey: ['attendance', 'policies'],
    queryFn: () => apiClient.get<AttendancePolicy[]>('/attendance/policies'),
    retry: false,
  })

  const isClockedIn = Boolean(today?.isClockedIn)

  useEffect(() => {
    if (!isClockedIn) return
    const timer = setInterval(() => setNow(Date.now()), 1000)
    return () => clearInterval(timer)
  }, [isClockedIn])

  const punch = useMutation({
    mutationFn: (action: 'in' | 'out') =>
      apiClient.post<AttendanceRecord>('/attendance/punch', { action }),
    onSuccess: (_record, action) => {
      success(action === 'in' ? 'Clocked in' : 'Clocked out', 'Attendance updated for today.')
      queryClient.invalidateQueries({ queryKey: queryKeys.attendance.today })
      queryClient.invalidateQueries({ queryKey: ['attendance', 'summary'] })
      queryClient.invalidateQueries({ queryKey: ['attendance', 'list'] })
      queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.mine })
    },
    onError: (err) =>
      error('Attendance', err instanceof ApiError ? err.message : 'Unable to update attendance'),
  })

  const workedSeconds =
    today?.record?.clockIn && !today.record.clockOut
      ? Math.max(0, Math.floor((now - new Date(today.record.clockIn).getTime()) / 1000))
      : (today?.record?.totalMinutes ?? 0) * 60

  const totalPages = Math.max(1, records?.totalPages ?? 1)

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-7xl space-y-4">
        <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
          <div>
            <h1 className="text-xs font-bold text-text-strong">Attendance</h1>
            <p className="mt-1 text-xs text-text-sub">
              Clock in, review monthly presence and check the applied attendance policies.
            </p>
          </div>

          <div className="flex flex-wrap items-center gap-2">
            <div className="flex items-center gap-1 rounded-md border border-border bg-card px-2 py-1">
              <Button
                variant="ghost"
                size="icon"
                className="size-7"
                aria-label="Previous month"
                onClick={() =>
                  setMonthDate(new Date(year, monthDate.getMonth() - 1, 1))
                }
              >
                <ChevronLeft className="size-4" />
              </Button>
              <span className="px-1 text-xs font-medium text-text-strong">
                {monthDate.toLocaleDateString(undefined, { month: 'long', year: 'numeric' })}
              </span>
              <Button
                variant="ghost"
                size="icon"
                className="size-7"
                aria-label="Next month"
                onClick={() =>
                  setMonthDate(new Date(year, monthDate.getMonth() + 1, 1))
                }
              >
                <ChevronRight className="size-4" />
              </Button>
            </div>

            <Button
              onClick={() => punch.mutate(isClockedIn ? 'out' : 'in')}
              disabled={punch.isPending}
            >
              {isClockedIn ? (
                <>
                  <LogOut className="mr-2 size-4" />
                  {punch.isPending ? 'Please waitâ€¦' : 'Clock Out'}
                </>
              ) : (
                <>
                  <LogIn className="mr-2 size-4" />
                  {punch.isPending ? 'Please waitâ€¦' : 'Clock In'}
                </>
              )}
            </Button>
          </div>
        </div>

        {/* Today */}
        <Card>
          <CardContent className="flex flex-col gap-4 p-5 sm:flex-row sm:items-center sm:justify-between">
            <div className="flex items-center gap-4">
              <span
                className={cn(
                  'flex size-11 items-center justify-center rounded-full',
                  isClockedIn
                    ? 'bg-emerald-500/15 text-emerald-400'
                    : 'bg-bg-card-hover text-text-soft'
                )}
              >
                <Clock className="size-5" />
              </span>
              <div>
                <p className="text-xs text-text-sub">Today</p>
                <p className="text-xs font-semibold text-text-strong">
                  {isClockedIn ? formatSecondsLabel(workedSeconds) : 'Not clocked in'}
                </p>
                <p className="text-[11px] text-text-soft">
                  In {formatTime(today?.record?.clockIn)} Â· Out{' '}
                  {formatTime(today?.record?.clockOut)}
                  {today?.policyName ? ` Â· ${today.policyName}` : ''}
                </p>
              </div>
            </div>

            <div className="flex flex-wrap gap-2">
              <Badge variant={today?.record ? STATUS_VARIANT[today.record.status] ?? 'muted' : 'muted'}>
                {today?.record ? labelize(today.record.status) : 'No record'}
              </Badge>
              {today?.workStart && today?.workEnd ? (
                <Badge variant="outline">
                  Policy hours {today.workStart}â€“{today.workEnd}
                </Badge>
              ) : null}
            </div>
          </CardContent>
        </Card>

        {/* Month summary */}
        <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
          {[
            { label: 'Present', value: summary?.presentDays ?? 0, helper: 'Days marked present' },
            { label: 'Late', value: summary?.lateDays ?? 0, helper: 'Late arrivals' },
            { label: 'Absent', value: summary?.absentDays ?? 0, helper: 'Unexcused days' },
            { label: 'On leave', value: summary?.leaveDays ?? 0, helper: 'Approved leave days' },
          ].map((item) => (
            <Card key={item.label}>
              <CardContent className="p-4">
                <p className="text-xs text-text-sub">{item.label}</p>
                <p className="mt-1 text-xs font-semibold text-text-strong">{item.value}</p>
                <p className="text-[11px] text-text-soft">{item.helper}</p>
              </CardContent>
            </Card>
          ))}
        </div>

        <div className="grid grid-cols-1 gap-4 xl:grid-cols-[minmax(0,1fr)_320px]">
          {/* Records */}
          <Card>
            <div className="flex flex-col gap-3 border-b border-border p-4 sm:flex-row sm:items-center sm:justify-between">
              <div>
                <h2 className="text-xs font-semibold text-text-strong">Attendance records</h2>
                <p className="text-xs text-text-sub">
                  {records?.totalCount ?? 0} entries for the selected month
                </p>
              </div>
              <select
                className="h-9 rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={status}
                onChange={(event) => setStatus(event.target.value)}
              >
                <option value="">All statuses</option>
                {STATUSES.map((option) => (
                  <option key={option} value={option}>
                    {labelize(option)}
                  </option>
                ))}
              </select>
            </div>

            <div className="overflow-x-auto">
              <table className="w-full min-w-[720px] text-left text-xs">
                <thead>
                  <tr className="border-b border-border text-[11px] uppercase tracking-wide text-text-soft">
                    <th className="px-4 py-3 font-semibold">Employee</th>
                    <th className="px-4 py-3 font-semibold">Date</th>
                    <th className="px-4 py-3 font-semibold">In</th>
                    <th className="px-4 py-3 font-semibold">Out</th>
                    <th className="px-4 py-3 font-semibold">Total</th>
                    <th className="px-4 py-3 font-semibold">Mode</th>
                    <th className="px-4 py-3 font-semibold">Status</th>
                  </tr>
                </thead>
                <tbody>
                  {(records?.items ?? []).map((record) => (
                    <tr
                      key={record.id}
                      className="border-b border-border/60 last:border-0 hover:bg-bg-card-hover/50"
                    >
                      <td className="px-4 py-3">
                        <p className="font-medium text-text-strong">{record.employeeName}</p>
                        <p className="text-[11px] text-text-soft">
                          {record.employeeCode ?? 'â€”'}
                          {record.departmentName ? ` Â· ${record.departmentName}` : ''}
                        </p>
                      </td>
                      <td className="px-4 py-3 text-text-sub">{formatDate(record.date)}</td>
                      <td className="px-4 py-3 text-text-sub">{formatTime(record.clockIn)}</td>
                      <td className="px-4 py-3 text-text-sub">{formatTime(record.clockOut)}</td>
                      <td className="px-4 py-3 text-text-sub">{formatDuration(record.totalMinutes)}</td>
                      <td className="px-4 py-3 text-text-sub">{labelize(record.workMode)}</td>
                      <td className="px-4 py-3">
                        <Badge variant={STATUS_VARIANT[record.status] ?? 'muted'}>
                          {labelize(record.status)}
                        </Badge>
                      </td>
                    </tr>
                  ))}

                  {!isLoading && (records?.items?.length ?? 0) === 0 ? (
                    <tr>
                      <td colSpan={7} className="px-4 py-10 text-center text-xs text-text-soft">
                        No attendance records for this month and filter.
                      </td>
                    </tr>
                  ) : null}
                </tbody>
              </table>
            </div>

            <div className="flex items-center justify-between border-t border-border px-4 py-3">
              <p className="text-xs text-text-sub">
                Page {records?.page ?? page} of {totalPages}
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

          {/* Policies + month totals */}
          <div className="space-y-4">
            <Card>
              <CardContent className="p-5">
                <div className="mb-3 flex items-center justify-between">
                  <h2 className="text-xs font-semibold text-text-strong">This month</h2>
                  <Timer className="size-4 text-text-soft" />
                </div>
                <div className="space-y-2 text-xs">
                  <div className="flex items-center justify-between text-text-sub">
                    <span>Total hours</span>
                    <span className="font-medium text-text-strong">
                      {(summary?.totalHours ?? 0).toFixed(1)}h
                    </span>
                  </div>
                  <div className="flex items-center justify-between text-text-sub">
                    <span>Overtime</span>
                    <span className="font-medium text-text-strong">
                      {(summary?.overtimeHours ?? 0).toFixed(1)}h
                    </span>
                  </div>
                  <div className="flex items-center justify-between text-text-sub">
                    <span>Attendance rate</span>
                    <span className="font-medium text-text-strong">
                      {(summary?.attendanceRate ?? 0).toFixed(1)}%
                    </span>
                  </div>
                </div>
                <div className="mt-3 h-2 overflow-hidden rounded-full bg-bg-card-hover">
                  <div
                    className="h-full rounded-full bg-gradient-to-r from-sky-500 to-emerald-500"
                    style={{ width: `${Math.min(100, summary?.attendanceRate ?? 0)}%` }}
                  />
                </div>
              </CardContent>
            </Card>

            <Card>
              <CardContent className="p-5">
                <h2 className="mb-3 text-xs font-semibold text-text-strong">
                  Attendance policies
                </h2>
                {(policies ?? []).length === 0 ? (
                  <p className="text-xs text-text-soft">No policies configured.</p>
                ) : (
                  <ul className="space-y-3">
                    {(policies ?? []).map((policy, index) => (
                      <li key={policy.id}>
                        {index > 0 ? <Separator className="mb-3" /> : null}
                        <div className="flex items-start justify-between gap-2">
                          <div>
                            <p className="text-xs font-medium text-text-strong">{policy.name}</p>
                            <p className="text-[11px] text-text-soft">
                              {policy.workStartTime}â€“{policy.workEndTime} Â· grace{' '}
                              {policy.graceMinutes}m Â· min {policy.minimumHours}h
                            </p>
                          </div>
                          <div className="flex flex-col items-end gap-1">
                            {policy.isDefault ? <Badge variant="info">Default</Badge> : null}
                            <Badge variant={policy.isActive ? 'success' : 'muted'}>
                              {policy.isActive ? 'Active' : 'Inactive'}
                            </Badge>
                          </div>
                        </div>
                      </li>
                    ))}
                  </ul>
                )}
              </CardContent>
            </Card>
          </div>
        </div>
      </div>
    </div>
  )
}

function formatSecondsLabel(value: number) {
  const total = Math.max(0, Math.floor(value))
  const hours = Math.floor(total / 3600)
  const minutes = Math.floor((total % 3600) / 60)
  const seconds = total % 60
  return `${hours}h ${minutes}m ${seconds}s`
}




