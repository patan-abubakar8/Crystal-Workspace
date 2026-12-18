import { useEffect, useMemo, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import {
  ArrowRight,
  CalendarCheck,
  CalendarDays,
  ChevronLeft,
  ChevronRight,
  Clock3,
  ListTodo,
  LogIn,
  LogOut,
  Timer,
} from 'lucide-react'
import { Link } from '@tanstack/react-router'
import { Badge, Button, Card, CardContent, Separator } from '@/components/ui'
import { cn } from '@/lib/utils'
import { apiClient, ApiError } from '@/core/api/client'
import { queryKeys } from '@/core/api/queryClient'
import { useNotification } from '@/core/context/NotificationContext'
import { useAuth } from '@/modules/auth/context/AuthContext'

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
  date: string
  clockIn?: string | null
  clockOut?: string | null
  totalMinutes: number
  status: string
  workMode: string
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
  year: number
  month: number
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
  leaveTypeName: string
  entitledDays: number
  availableDays: number
}

interface LeaveRequest {
  id: string
  leaveTypeName: string
  status: string
  startDate: string
  endDate: string
  totalDays: number
}

const WEEK_DAYS = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat']

const dateKey = (date: Date) =>
  `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`

const monthLabel = (date: Date) =>
  date.toLocaleDateString(undefined, { month: 'long', year: 'numeric' })

const formatTime = (iso?: string | null) => {
  if (!iso) return '--'
  const parsed = new Date(iso)
  return Number.isNaN(parsed.getTime())
    ? '--'
    : parsed.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}

const formatHours = (value: number) => `${(Number(value) || 0).toFixed(1)}h`

const formatWorkedTime = (seconds: number) => {
  const total = Math.max(0, Math.floor(seconds))
  const hours = Math.floor(total / 3600)
  const minutes = Math.floor((total % 3600) / 60)
  const secs = total % 60
  return `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}:${String(secs).padStart(2, '0')}`
}

function MetricCard({
  icon: Icon,
  label,
  value,
  helper,
  tone,
}: {
  icon: typeof Clock3
  label: string
  value: string | number
  helper: string
  tone: 'green' | 'blue' | 'amber' | 'violet'
}) {
  const tones = {
    green: 'bg-primary-light text-primary',
    blue: 'bg-[#EEF5FD] text-[#4789DC]',
    amber: 'bg-[#FFF7E8] text-[#D99020]',
    violet: 'bg-[#F4F0FB] text-[#7C63A6]',
  }

  return (
    <Card className="rounded-xl border-border-default shadow-[var(--shadow-card)]">
      <CardContent className="flex items-start justify-between p-5">
        <div className="min-w-0">
          <p className="text-[13px] text-text-secondary">{label}</p>
          <p className="mt-2 text-[26px] font-medium leading-none tabular-nums text-text-primary">{value}</p>
          <p className="mt-2 text-[12px] text-text-muted">{helper}</p>
        </div>
        <span className={cn('grid size-10 shrink-0 place-items-center rounded-lg', tones[tone])}>
          <Icon className="size-[18px]" />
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
  const statusClasses: Record<string, string> = {
    Present: 'border-[#BDE8CB] bg-[#EAFBF0] text-[#12823D]',
    Remote: 'border-[#C9DCF7] bg-[#EEF5FD] text-[#4789DC]',
    Late: 'border-[#F2D39F] bg-[#FFF7E8] text-[#B66C00]',
    HalfDay: 'border-[#F2D39F] bg-[#FFF7E8] text-[#B66C00]',
    Absent: 'border-[#F0C7C7] bg-[#FFF0F0] text-[#B53F3F]',
    OnLeave: 'border-[#D9CEE9] bg-[#F4F0FB] text-[#7C63A6]',
  }

  return (
    <div>
      <div className="mb-4 flex items-center justify-between">
        <p className="text-[16px] font-medium text-text-primary">{monthLabel(monthDate)}</p>
        <div className="flex gap-1">
          <Button variant="ghost" size="icon" className="size-8" aria-label="Previous month" onClick={() => onChangeMonth(-1)}>
            <ChevronLeft className="size-4" />
          </Button>
          <Button variant="ghost" size="icon" className="size-8" aria-label="Next month" onClick={() => onChangeMonth(1)}>
            <ChevronRight className="size-4" />
          </Button>
        </div>
      </div>
      <div className="mb-1 grid grid-cols-7">
        {WEEK_DAYS.map((day) => (
          <span key={day} className="py-1 text-center text-[11px] font-medium uppercase text-text-muted">{day}</span>
        ))}
      </div>
      <div className="grid grid-cols-7 gap-1">
        {cells.map((day, index) => {
          if (!day) return <span key={`empty-${index}`} />
          const key = dateKey(new Date(year, month, day))
          const entry = daysByDate[key]
          return (
            <button
              key={key}
              type="button"
              onClick={() => onSelect(key)}
              title={entry ? `${entry.status}, ${formatHours(entry.hours)}` : 'No record'}
              className={cn(
                'mx-auto flex size-9 items-center justify-center rounded-md border text-[13px] transition-colors',
                entry ? statusClasses[entry.status] ?? 'border-border-default bg-bg-subtle text-text-secondary' : 'border-transparent text-text-secondary hover:bg-bg-subtle',
                key === todayKey && 'ring-1 ring-primary',
                key === selectedDate && 'outline outline-2 outline-offset-1 outline-primary'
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
  const [monthDate, setMonthDate] = useState(() => new Date(new Date().getFullYear(), new Date().getMonth(), 1))
  const [selectedDate, setSelectedDate] = useState(() => dateKey(new Date()))
  const [now, setNow] = useState(() => Date.now())
  const year = monthDate.getFullYear()
  const month = monthDate.getMonth() + 1

  const { data: mine } = useQuery({
    queryKey: queryKeys.dashboard.mine,
    queryFn: () => apiClient.get<MyDashboard>('/dashboard/me'),
  })
  const { data: today } = useQuery({
    queryKey: queryKeys.attendance.today,
    queryFn: () => apiClient.get<AttendanceToday>('/attendance/today'),
  })
  const { data: summary } = useQuery({
    queryKey: queryKeys.attendance.summary(undefined, undefined, year, month),
    queryFn: () => apiClient.get<AttendanceSummary>(`/attendance/summary?year=${year}&month=${month}`),
  })
  const { data: balances } = useQuery({
    queryKey: queryKeys.leaves.balances(),
    queryFn: () => apiClient.get<LeaveBalance[]>('/leaves/balances'),
  })
  const { data: requests } = useQuery({
    queryKey: queryKeys.leaves.my,
    queryFn: () => apiClient.get<LeaveRequest[]>('/leaves/requests/mine'),
  })

  const isClockedIn = Boolean(today?.isClockedIn)

  useEffect(() => {
    if (!isClockedIn) return
    const timer = setInterval(() => setNow(Date.now()), 1000)
    return () => clearInterval(timer)
  }, [isClockedIn])

  const punch = useMutation({
    mutationFn: (action: 'in' | 'out') => apiClient.post<AttendanceRecord>('/attendance/punch', { action }),
    onSuccess: (_record, action) => {
      success(action === 'in' ? 'Clocked in' : 'Clocked out', 'Attendance has been updated.')
      queryClient.invalidateQueries({ queryKey: queryKeys.attendance.today })
      queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.mine })
      queryClient.invalidateQueries({ queryKey: ['attendance', 'summary'] })
    },
    onError: (err) => error('Attendance', err instanceof ApiError ? err.message : 'Unable to update attendance'),
  })

  const workedSeconds = useMemo(() => {
    if (!today?.record) return 0
    if (today.record.clockIn && !today.record.clockOut) {
      return Math.max(0, Math.floor((now - new Date(today.record.clockIn).getTime()) / 1000))
    }
    return (today.record.totalMinutes || 0) * 60
  }, [today?.record, now])

  const daysByDate = useMemo(() => {
    const map: Record<string, AttendanceDay> = {}
    summary?.days?.forEach((day) => { map[day.date.slice(0, 10)] = day })
    return map
  }, [summary?.days])

  const selected = daysByDate[selectedDate]
  const pendingLeaves = (requests ?? []).filter((item) => item.status === 'Pending').length
  const availableDays = mine?.availableLeaveDays ?? 0

  const notifications = useMemo(() => {
    const items: { tone: 'success' | 'warning' | 'info'; text: string; to?: string }[] = []
    if (isClockedIn) items.push({ tone: 'success', text: `Clocked in since ${formatTime(today?.record?.clockIn)}.` })
    else if (today?.record?.clockOut) items.push({ tone: 'info', text: `Clocked out at ${formatTime(today?.record?.clockOut)}.` })
    else items.push({ tone: 'info', text: 'You have not clocked in yet today.' })
    if (pendingLeaves > 0) items.push({ tone: 'warning', text: `${pendingLeaves} leave request${pendingLeaves > 1 ? 's' : ''} pending approval.`, to: '/leaves' })
    if ((mine?.pendingExpenses ?? 0) > 0) items.push({ tone: 'warning', text: `${mine?.pendingExpenses} expense claim${mine?.pendingExpenses === 1 ? '' : 's'} awaiting review.` })
    if ((mine?.openTasks ?? 0) > 0) items.push({ tone: 'info', text: `${mine?.openTasks} open task${mine?.openTasks === 1 ? '' : 's'} assigned to you.`, to: '/tasks' })
    return items
  }, [isClockedIn, today?.record, pendingLeaves, mine?.pendingExpenses, mine?.openTasks])

  return (
    <div className="min-h-full px-4 py-6 md:px-8 md:py-7">
      <div className="mx-auto max-w-[1440px] space-y-5">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
          <div>
            <h1 className="text-xl font-medium leading-tight tracking-tight text-text-primary">
              {user?.fullName ? `${user.fullName}'s Dashboard` : 'Dashboard'}
            </h1>
            <p className="mt-1 text-[13px] text-text-secondary">
              {new Date().toLocaleDateString(undefined, { weekday: 'long', month: 'long', day: 'numeric', year: 'numeric' })}
              {today?.policyName ? ` · ${today.policyName}` : ''}
            </p>
          </div>
          <div className="flex items-center gap-3">
            <div className="hidden text-right sm:block">
              <p className="text-[11px] uppercase tracking-wide text-text-muted">Today's time</p>
              <p className="mt-0.5 text-[15px] font-medium tabular-nums text-text-primary">{formatWorkedTime(workedSeconds)}</p>
            </div>
            <Button
              className="h-10 min-w-32 rounded-lg bg-primary px-4 text-primary-foreground hover:bg-primary/90"
              onClick={() => punch.mutate(isClockedIn ? 'out' : 'in')}
              disabled={punch.isPending}
            >
              {isClockedIn ? <LogOut className="mr-2 size-4" /> : <LogIn className="mr-2 size-4" />}
              {punch.isPending ? 'Please wait...' : isClockedIn ? 'Clock Out' : 'Clock In'}
            </Button>
          </div>
        </div>

        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4">
          <MetricCard icon={CalendarCheck} label="Present days" value={summary?.presentDays ?? 0} helper={`${summary?.lateDays ?? 0} late arrivals`} tone="green" />
          <MetricCard icon={CalendarDays} label="Leave taken" value={summary?.leaveDays ?? 0} helper="Days this month" tone="violet" />
          <MetricCard icon={ListTodo} label="Leave balance" value={availableDays} helper="Available leave days" tone="amber" />
          <MetricCard icon={Timer} label="Worked hours" value={formatHours(summary?.totalHours ?? 0)} helper={`${(summary?.overtimeHours ?? 0).toFixed(1)}h overtime`} tone="blue" />
        </div>

        <div className="grid grid-cols-1 gap-4 xl:grid-cols-[minmax(0,2fr)_minmax(320px,1fr)]">
          <Card className="rounded-xl border-border-default shadow-[var(--shadow-card)]">
            <CardContent className="p-5">
              <div className="mb-5">
                <h2 className="text-[20px] font-medium text-text-primary">Attendance overview</h2>
                <p className="mt-1 text-[13px] text-text-secondary">Monthly presence snapshot and daily status</p>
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
                  <div className="rounded-lg border border-border-default p-3">
                    <p className="text-[11px] uppercase tracking-wide text-text-muted">Selected day</p>
                    <p className="mt-1 text-[13px] font-medium text-text-primary">
                      {new Date(`${selectedDate}T00:00:00`).toLocaleDateString(undefined, { day: '2-digit', month: 'short', year: 'numeric' })}
                    </p>
                    <div className="mt-2 flex items-center gap-2">
                      <Badge variant={selected?.status === 'Absent' ? 'destructive' : selected ? 'success' : 'muted'}>
                        {selected?.status ?? 'No record'}
                      </Badge>
                      {selected ? <span className="text-[12px] text-text-secondary">{formatHours(selected.hours)}</span> : null}
                    </div>
                    <Separator className="my-3" />
                    <p className="text-[12px] text-text-secondary">In {formatTime(selected?.clockIn)} · Out {formatTime(selected?.clockOut)}</p>
                  </div>
                  <div className="grid grid-cols-2 gap-2">
                    {[
                      ['Present', summary?.presentDays ?? 0, 'text-[#16A34A]'],
                      ['Late', summary?.lateDays ?? 0, 'text-[#E9A23B]'],
                      ['Absent', summary?.absentDays ?? 0, 'text-[#DC5555]'],
                      ['On leave', summary?.leaveDays ?? 0, 'text-[#4789DC]'],
                    ].map(([label, value, tone]) => (
                      <div key={String(label)} className="rounded-lg border border-border-default px-3 py-2 text-center">
                        <p className={cn('text-[16px] font-medium', tone)}>{String(value)}</p>
                        <p className="text-[11px] text-text-muted">{String(label)}</p>
                      </div>
                    ))}
                  </div>
                  <div>
                    <div className="mb-1.5 flex items-center justify-between text-[12px] text-text-secondary">
                      <span>Attendance rate</span>
                      <span className="tabular-nums">{(summary?.attendanceRate ?? 0).toFixed(1)}%</span>
                    </div>
                    <div className="h-2 overflow-hidden rounded-full bg-bg-subtle">
                      <div className="h-full rounded-full bg-primary" style={{ width: `${Math.min(100, summary?.attendanceRate ?? 0)}%` }} />
                    </div>
                  </div>
                </div>
              </div>
            </CardContent>
          </Card>

          <div className="space-y-4">
            <Card className="rounded-xl border-border-default shadow-[var(--shadow-card)]">
              <CardContent className="p-5">
                <div className="mb-4 flex items-center justify-between">
                  <h2 className="text-[16px] font-medium text-text-primary">Notifications</h2>
                  <Badge variant="muted">{notifications.length}</Badge>
                </div>
                <ul className="space-y-2">
                  {notifications.map((item) => (
                    <li key={item.text} className="rounded-lg border border-border-default p-3">
                      <p className="text-[13px] leading-5 text-text-secondary">{item.text}</p>
                      {item.to ? (
                        <Link to={item.to} className="mt-2 inline-flex items-center gap-1 text-[12px] font-medium text-primary hover:underline">
                          Open <ArrowRight className="size-3" />
                        </Link>
                      ) : null}
                    </li>
                  ))}
                </ul>
              </CardContent>
            </Card>

            <Card className="rounded-xl border-border-default shadow-[var(--shadow-card)]">
              <CardContent className="p-5">
                <div className="mb-4 flex items-center justify-between">
                  <h2 className="text-[16px] font-medium text-text-primary">Leave balance</h2>
                  <CalendarDays className="size-[18px] text-text-muted" />
                </div>
                {balances && balances.length > 0 ? (
                  <ul className="space-y-3">
                    {balances.map((balance) => (
                      <li key={balance.id}>
                        <div className="flex items-center justify-between text-[13px]">
                          <span className="font-medium text-text-primary">{balance.leaveTypeName}</span>
                          <span className="tabular-nums text-text-secondary">{balance.availableDays} / {balance.entitledDays} days</span>
                        </div>
                        <div className="mt-2 h-1.5 overflow-hidden rounded-full bg-bg-subtle">
                          <div className="h-full rounded-full bg-primary" style={{ width: `${balance.entitledDays ? Math.min(100, (balance.availableDays / balance.entitledDays) * 100) : 0}%` }} />
                        </div>
                      </li>
                    ))}
                  </ul>
                ) : (
                  <p className="text-[13px] text-text-muted">No leave balance allocated yet.</p>
                )}
              </CardContent>
            </Card>
          </div>
        </div>
      </div>
    </div>
  )
}
