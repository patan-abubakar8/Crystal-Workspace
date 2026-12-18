import { useEffect, useMemo, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import {
  ArrowRight,
  Bell,
  CalendarCheck,
  CalendarDays,
  ChevronLeft,
  ChevronRight,
  Clock,
  ListTodo,
  LogIn,
  LogOut,
  Receipt,
  Timer,
} from 'lucide-react'
import { Link } from '@tanstack/react-router'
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
import { useAuth } from '@/modules/auth/context/AuthContext'

// The API uses ASP.NET Core's default camelCase JSON naming.
interface MyDashboard {
  pendingLeaveRequests: number
  availableLeaveDays: number
  pendingExpenses: number
  expenseAmount: number
  openTasks: number
  unreadNotifications: number
  todayStatus?: string | null
  clockIn?: string | null
  clockOut?: string | null
}

interface AttendanceRecord {
  id: string
  employeeId: string
  employeeName: string
  employeeCode?: string | null
  departmentName?: string | null
  date: string
  clockIn?: string | null
  clockOut?: string | null
  totalMinutes: number
  status: string
  workMode: string
  notes?: string | null
}

interface AttendanceToday {
  record: AttendanceRecord | null
  isClockedIn: boolean
  policyName?: string | null
  workStart?: string | null
  workEnd?: string | null
}

interface AttendanceDay {
  date: string
  hours: number
  status: string
  clockIn?: string | null
  clockOut?: string | null
  workMode: string
}

interface AttendanceSummary {
  employeeId: string
  year: number
  month: number
  totalDays: number
  presentDays: number
  lateDays: number
  absentDays: number
  leaveDays: number
  totalHours: number
  overtimeHours: number
  attendanceRate: number
  days: AttendanceDay[]
}

interface LeaveBalance {
  id: string
  leaveTypeId: string
  leaveTypeName: string
  year: number
  entitledDays: number
  usedDays: number
  availableDays: number
}

interface LeaveRequest {
  id: string
  leaveTypeName: string
  startDate: string
  endDate: string
  totalDays: number
  status: string
}

const WEEK_DAYS = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat']

const DAY_STYLES: Record<string, string> = {
  Present: 'border-emerald-500/40 bg-emerald-500/15 text-emerald-400',
  Remote: 'border-sky-500/40 bg-sky-500/15 text-sky-400',
  Late: 'border-amber-500/40 bg-amber-500/15 text-amber-400',
  HalfDay: 'border-orange-500/40 bg-orange-500/15 text-orange-400',
  Absent: 'border-rose-500/40 bg-rose-500/15 text-rose-400',
  OnLeave: 'border-violet-500/40 bg-violet-500/15 text-violet-400',
}

const STATUS_VARIANT: Record<string, 'success' | 'warning' | 'info' | 'muted' | 'destructive'> = {
  Present: 'success',
  Remote: 'info',
  Late: 'warning',
  HalfDay: 'warning',
  Absent: 'destructive',
  OnLeave: 'info',
  Weekend: 'muted',
  Holiday: 'muted',
  Pending: 'warning',
  Approved: 'success',
  Rejected: 'destructive',
}

const dateKey = (date: Date) =>
  `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(
    date.getDate()
  ).padStart(2, '0')}`

const monthLabel = (date: Date) =>
  date.toLocaleDateString(undefined, { month: 'long', year: 'numeric' })

const formatTime = (iso?: string | null) => {
  if (!iso) return 'â€”'
  const parsed = new Date(iso)
  if (Number.isNaN(parsed.getTime())) return 'â€”'
  return parsed.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}

const formatSeconds = (value: number) => {
  const total = Math.max(0, Math.floor(value))
  const hours = Math.floor(total / 3600)
  const minutes = Math.floor((total % 3600) / 60)
  const seconds = total % 60
  return `${hours}h ${minutes}m ${seconds}s`
}

const formatHours = (value: number) => `${(Number(value) || 0).toFixed(1)}h`

function MetricCard({
  icon: Icon,
  label,
  value,
  helper,
  accent,
}: {
  icon: typeof Clock
  label: string
  value: string | number
  helper: string
  accent: string
}) {
  return (
    <Card>
      <CardContent className="flex items-start justify-between p-5">
        <div>
          <p className="text-xs text-text-sub">{label}</p>
          <p className="mt-1 text-xs font-semibold text-text-strong">{value}</p>
          <p className="mt-0.5 text-[11px] text-text-soft">{helper}</p>
        </div>
        <span
          className={cn(
            'flex size-10 shrink-0 items-center justify-center rounded-lg',
            accent
          )}
        >
          <Icon className="size-5" />
        </span>
      </CardContent>
    </Card>
  )
}

function MiniCalendar({
  monthDate,
  selectedDate,
  daysByDate,
  onSelect,
  onChangeMonth,
}: {
  monthDate: Date
  selectedDate: string
  daysByDate: Record<string, AttendanceDay>
  onSelect: (key: string) => void
  onChangeMonth: (step: number) => void
}) {
  const year = monthDate.getFullYear()
  const month = monthDate.getMonth()
  const firstWeekday = new Date(year, month, 1).getDay()
  const daysInMonth = new Date(year, month + 1, 0).getDate()
  const todayKey = dateKey(new Date())

  const cells: (number | null)[] = [
    ...Array.from({ length: firstWeekday }, () => null),
    ...Array.from({ length: daysInMonth }, (_, index) => index + 1),
  ]

  return (
    <div>
      <div className="mb-4 flex items-center justify-between">
        <p className="text-xs font-semibold text-text-strong">{monthLabel(monthDate)}</p>
        <div className="flex gap-1">
          <Button
            variant="ghost"
            size="icon"
            className="size-8"
            aria-label="Previous month"
            onClick={() => onChangeMonth(-1)}
          >
            <ChevronLeft className="size-4" />
          </Button>
          <Button
            variant="ghost"
            size="icon"
            className="size-8"
            aria-label="Next month"
            onClick={() => onChangeMonth(1)}
          >
            <ChevronRight className="size-4" />
          </Button>
        </div>
      </div>

      <div className="mb-1 grid grid-cols-7 gap-1">
        {WEEK_DAYS.map((day) => (
          <span
            key={day}
            className="text-center text-[10px] font-semibold uppercase text-text-soft"
          >
            {day}
          </span>
        ))}
      </div>

      <div className="grid grid-cols-7 gap-1">
        {cells.map((day, index) => {
          if (!day) return <span key={`empty-${index}`} />

          const key = dateKey(new Date(year, month, day))
          const entry = daysByDate[key]
          const isSelected = key === selectedDate
          const isToday = key === todayKey

          return (
            <button
              key={key}
              type="button"
              onClick={() => onSelect(key)}
              title={entry ? `${entry.status} Â· ${formatHours(entry.hours)}` : 'No record'}
              className={cn(
                'mx-auto flex size-9 items-center justify-center rounded-md border text-xs transition-colors',
                entry
                  ? DAY_STYLES[entry.status] ?? 'border-border bg-muted text-muted-foreground'
                  : 'border-transparent bg-bg-card-hover/40 text-text-soft hover:bg-bg-card-hover',
                isToday && 'ring-1 ring-primary',
                isSelected && 'ring-2 ring-text-strong'
              )}
            >
              {day}
            </button>
          )
        })}
      </div>
    </div>
  )
}

export default function DashboardPage() {
  const { user } = useAuth()
  const { success, error } = useNotification()
  const queryClient = useQueryClient()

  const [monthDate, setMonthDate] = useState(
    () => new Date(new Date().getFullYear(), new Date().getMonth(), 1)
  )
  const [selectedDate, setSelectedDate] = useState(() => dateKey(new Date()))
  const [now, setNow] = useState(() => Date.now())

  const year = monthDate.getFullYear()
  const month = monthDate.getMonth() + 1

  const { data: mine } = useQuery({
    queryKey: queryKeys.dashboard.mine,
    queryFn: () => apiClient.get<MyDashboard>('/dashboard/me'),
    retry: false,
  })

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

  const { data: balances } = useQuery({
    queryKey: queryKeys.leaves.balances(),
    queryFn: () => apiClient.get<LeaveBalance[]>('/leaves/balances'),
    retry: false,
  })

  const { data: requests } = useQuery({
    queryKey: queryKeys.leaves.my,
    queryFn: () => apiClient.get<LeaveRequest[]>('/leaves/requests/mine'),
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
      success(action === 'in' ? 'Punched in' : 'Punched out', 'Attendance updated for today.')
      queryClient.invalidateQueries({ queryKey: queryKeys.attendance.today })
      queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.mine })
      queryClient.invalidateQueries({ queryKey: ['attendance', 'summary'] })
    },
    onError: (err) => {
      error('Attendance', err instanceof ApiError ? err.message : 'Unable to update attendance')
    },
  })

  const workedSeconds = useMemo(() => {
    const record = today?.record
    if (!record) return 0
    if (record.clockIn && !record.clockOut) {
      return Math.max(0, Math.floor((now - new Date(record.clockIn).getTime()) / 1000))
    }
    return (record.totalMinutes || 0) * 60
  }, [today?.record, now])

  const daysByDate = useMemo(() => {
    const map: Record<string, AttendanceDay> = {}
    summary?.days?.forEach((day) => {
      map[day.date.slice(0, 10)] = day
    })
    return map
  }, [summary?.days])

  const selected = daysByDate[selectedDate]

  const pendingLeaves = (requests ?? []).filter((item) => item.status === 'Pending').length
  const availableDays = mine?.availableLeaveDays ?? 0

  const notifications = useMemo(() => {
    const items: { tone: 'success' | 'warning' | 'info'; text: string; to?: string }[] = []

    if (isClockedIn) {
      items.push({
        tone: 'success',
        text: `You are clocked in since ${formatTime(today?.record?.clockIn)}.`,
      })
    } else if (today?.record?.clockOut) {
      items.push({
        tone: 'info',
        text: `You clocked out at ${formatTime(today?.record?.clockOut)}. Have a good evening.`,
      })
    } else {
      items.push({ tone: 'info', text: 'You have not clocked in yet today.' })
    }

    if (pendingLeaves > 0) {
      items.push({
        tone: 'warning',
        text: `${pendingLeaves} leave request${pendingLeaves > 1 ? 's are' : ' is'} pending approval.`,
        to: '/leaves',
      })
    }

    if ((mine?.pendingExpenses ?? 0) > 0) {
      items.push({
        tone: 'warning',
        text: `${mine?.pendingExpenses} expense claim${(mine?.pendingExpenses ?? 0) > 1 ? 's are' : ' is'} awaiting review.`,
      })
    }

    if ((mine?.openTasks ?? 0) > 0) {
      items.push({
        tone: 'info',
        text: `You have ${mine?.openTasks} open task${(mine?.openTasks ?? 0) > 1 ? 's' : ''}.`,
        to: '/tasks',
      })
    }

    return items
  }, [isClockedIn, today?.record, pendingLeaves, mine?.pendingExpenses, mine?.openTasks])

  const metrics = [
    {
      label: 'Present Days',
      value: summary?.presentDays ?? 0,
      helper: `${summary?.lateDays ?? 0} late arrivals`,
      icon: CalendarCheck,
      accent: 'bg-emerald-500/15 text-emerald-400',
    },
    {
      label: 'Leave Taken',
      value: summary?.leaveDays ?? 0,
      helper: 'Days this month',
      icon: CalendarDays,
      accent: 'bg-violet-500/15 text-violet-400',
    },
    {
      label: 'Leave Balance',
      value: availableDays,
      helper: 'Available leave days',
      icon: ListTodo,
      accent: 'bg-amber-500/15 text-amber-400',
    },
    {
      label: 'Worked Hours',
      value: formatHours(summary?.totalHours ?? 0),
      helper: `${(summary?.overtimeHours ?? 0).toFixed(1)}h overtime`,
      icon: Timer,
      accent: 'bg-sky-500/15 text-sky-400',
    },
  ]

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-7xl space-y-4">
        {/* Hero */}
        <div className="relative overflow-hidden rounded-2xl border border-sky-900/60 bg-gradient-to-br from-[#0f2d5c] via-[#1d4f91] to-[#3b82f6] p-5 md:p-7">
          <div className="pointer-events-none absolute inset-0 bg-[radial-gradient(circle_at_top_left,rgba(255,255,255,0.18),transparent_38%)]" />
          <div className="relative flex flex-col justify-between gap-6 lg:flex-row lg:items-center">
            <div>
              <p className="text-[11px] font-semibold uppercase tracking-[0.18em] text-white/70">
                {user?.roleName ?? 'Dashboard'}
              </p>
              <h1 className="mt-1 text-xs font-bold text-white md:text-xs">
                Welcome, {user?.firstName || user?.email?.split('@')[0] || 'there'}
              </h1>
              <p className="mt-2 max-w-xl text-xs text-white/80">
                Track attendance, leave balance, working hours and your next actions from
                one place.
              </p>
              {today?.policyName ? (
                <p className="mt-3 text-xs text-white/70">
                  {today.policyName}
                  {today.workStart && today.workEnd
                    ? ` Â· ${today.workStart} â€“ ${today.workEnd}`
                    : ''}
                </p>
              ) : null}
            </div>

            <div className="w-full rounded-xl border border-white/15 bg-white/10 p-4 backdrop-blur lg:w-80">
              <div className="flex items-start justify-between gap-4">
                <div>
                  <p className="text-xs text-white/80">Today's Working Time</p>
                  <p className="mt-1 text-xs font-bold text-white">{formatSeconds(workedSeconds)}</p>
                  <p className="mt-1 text-[11px] text-white/70">
                    Clock in {formatTime(today?.record?.clockIn)} Â· Clock out{' '}
                    {formatTime(today?.record?.clockOut)}
                  </p>
                </div>
                <span className="flex size-11 items-center justify-center rounded-full border border-white/20 bg-white/15 text-white">
                  <Bell className="size-5" />
                </span>
              </div>

              <Button
                className="mt-4 w-full font-semibold"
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
        </div>

        {/* Metrics */}
        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4">
          {metrics.map((metric) => (
            <MetricCard key={metric.label} {...metric} />
          ))}
        </div>

        <div className="grid grid-cols-1 gap-4 xl:grid-cols-3">
          {/* Attendance overview */}
          <Card className="xl:col-span-2">
            <CardContent className="p-5">
              <div className="mb-4">
                <h2 className="text-xs font-semibold text-text-strong">Attendance Overview</h2>
                <p className="text-xs text-text-sub">
                  Monthly presence snapshot and daily status
                </p>
              </div>

              <div className="grid gap-6 md:grid-cols-[minmax(0,1fr)_220px]">
                <MiniCalendar
                  monthDate={monthDate}
                  selectedDate={selectedDate}
                  daysByDate={daysByDate}
                  onSelect={setSelectedDate}
                  onChangeMonth={(step) => {
                    const next = new Date(year, monthDate.getMonth() + step, 1)
                    setMonthDate(next)
                    setSelectedDate(dateKey(next))
                  }}
                />

                <div className="space-y-3">
                  <div className="rounded-lg border border-border bg-bg-card-hover/40 p-3">
                    <p className="text-[11px] uppercase tracking-wide text-text-soft">
                      Selected day
                    </p>
                    <p className="mt-1 text-xs font-semibold text-text-strong">
                      {new Date(`${selectedDate}T00:00:00`).toLocaleDateString(undefined, {
                        day: '2-digit',
                        month: 'short',
                        year: 'numeric',
                      })}
                    </p>
                    <div className="mt-2 flex items-center gap-2">
                      <Badge variant={selected ? STATUS_VARIANT[selected.status] ?? 'muted' : 'muted'}>
                        {selected?.status ?? 'No record'}
                      </Badge>
                      {selected ? (
                        <span className="text-xs text-text-sub">{formatHours(selected.hours)}</span>
                      ) : null}
                    </div>
                    <Separator className="my-2" />
                    <p className="text-xs text-text-sub">
                      In {formatTime(selected?.clockIn)} Â· Out {formatTime(selected?.clockOut)}
                    </p>
                  </div>

                  <div className="grid grid-cols-2 gap-2 text-center">
                    {[
                      { label: 'Present', value: summary?.presentDays ?? 0, tone: 'text-emerald-400' },
                      { label: 'Late', value: summary?.lateDays ?? 0, tone: 'text-amber-400' },
                      { label: 'Absent', value: summary?.absentDays ?? 0, tone: 'text-rose-400' },
                      { label: 'On leave', value: summary?.leaveDays ?? 0, tone: 'text-violet-400' },
                    ].map((item) => (
                      <div
                        key={item.label}
                        className="rounded-lg border border-border bg-bg-card-hover/30 p-2"
                      >
                        <p className={cn('text-xs font-semibold', item.tone)}>{item.value}</p>
                        <p className="text-[10px] uppercase tracking-wide text-text-soft">
                          {item.label}
                        </p>
                      </div>
                    ))}
                  </div>

                  <div>
                    <div className="mb-1 flex items-center justify-between text-[11px] text-text-sub">
                      <span>Attendance rate</span>
                      <span>{(summary?.attendanceRate ?? 0).toFixed(1)}%</span>
                    </div>
                    <div className="h-2 overflow-hidden rounded-full bg-bg-card-hover">
                      <div
                        className="h-full rounded-full bg-gradient-to-r from-sky-500 to-emerald-500"
                        style={{ width: `${Math.min(100, summary?.attendanceRate ?? 0)}%` }}
                      />
                    </div>
                  </div>
                </div>
              </div>
            </CardContent>
          </Card>

          {/* Notifications + leave */}
          <div className="space-y-4">
            <Card>
              <CardContent className="p-5">
                <div className="mb-3 flex items-center justify-between">
                  <h2 className="text-xs font-semibold text-text-strong">Notifications</h2>
                  <Badge variant="muted">{notifications.length}</Badge>
                </div>
                <ul className="space-y-2">
                  {notifications.map((item) => (
                    <li
                      key={item.text}
                      className="rounded-lg border border-border bg-bg-card-hover/30 p-3 text-xs text-text-sub"
                    >
                      <Badge
                        variant={
                          item.tone === 'success'
                            ? 'success'
                            : item.tone === 'warning'
                              ? 'warning'
                              : 'info'
                        }
                        className="mb-1.5"
                      >
                        {item.tone.toUpperCase()}
                      </Badge>
                      <p className="leading-relaxed">{item.text}</p>
                      {item.to ? (
                        <Link
                          to={item.to}
                          className="mt-1.5 inline-flex items-center gap-1 text-[11px] font-semibold text-primary hover:underline"
                        >
                          Open <ArrowRight className="size-3" />
                        </Link>
                      ) : null}
                    </li>
                  ))}
                </ul>
              </CardContent>
            </Card>

            <Card>
              <CardContent className="p-5">
                <div className="mb-3 flex items-center justify-between">
                  <h2 className="text-xs font-semibold text-text-strong">Leave Balance</h2>
                  <Receipt className="size-4 text-text-soft" />
                </div>
                {balances && balances.length > 0 ? (
                  <ul className="space-y-2">
                    {balances.map((balance) => (
                      <li
                        key={balance.id}
                        className="rounded-lg border border-border bg-bg-card-hover/30 p-3"
                      >
                        <div className="flex items-center justify-between text-xs">
                          <span className="font-medium text-text-strong">
                            {balance.leaveTypeName}
                          </span>
                          <span className="text-text-sub">
                            {balance.availableDays} / {balance.entitledDays} days
                          </span>
                        </div>
                        <div className="mt-2 h-1.5 overflow-hidden rounded-full bg-border">
                          <div
                            className="h-full rounded-full bg-emerald-500"
                            style={{
                              width: `${
                                balance.entitledDays
                                  ? Math.min(100, (balance.availableDays / balance.entitledDays) * 100)
                                  : 0
                              }%`,
                            }}
                          />
                        </div>
                      </li>
                    ))}
                  </ul>
                ) : (
                  <p className="text-xs text-text-soft">No leave balance allocated yet.</p>
                )}
              </CardContent>
            </Card>
          </div>
        </div>
      </div>
    </div>
  )
}




