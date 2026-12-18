import {
  AlertTriangle,
  Cake,
  CalendarCheck,
  CalendarDays,
  FileWarning,
  Hourglass,
  PartyPopper,
  Plus,
  UserMinus,
  UserPlus,
  Users,
  UserCheck,
} from 'lucide-react'
import { Link } from '@tanstack/react-router'
import { Avatar, AvatarFallback, AvatarImage, Badge, Button, Card, CardContent, Separator } from '@/components/ui'
import { cn } from '@/lib/utils'
import { usePermissions } from '@/core/context/PermissionContext'
import { useEmployeeDashboard } from '../hooks/useEmployees'
import { formatDate, formatDateTime, initials, labelize } from '../utils/employee.helpers'
import { EmployeeStatusBadge } from '../components/EmployeeStatusBadge'

function KpiCard({
  label,
  value,
  hint,
  icon: Icon,
  accent,
}: {
  label: string
  value: number
  hint: string
  icon: typeof Users
  accent: string
}) {
  return (
    <Card>
      <CardContent className="flex items-start justify-between p-4">
        <div>
          <p className="text-[11px] uppercase tracking-wide text-text-soft">{label}</p>
          <p className="mt-1 text-lg font-semibold text-text-strong">{value}</p>
          <p className="mt-0.5 text-[11px] text-text-soft">{hint}</p>
        </div>
        <span className={cn('flex size-9 shrink-0 items-center justify-center rounded-lg', accent)}>
          <Icon className="size-4" />
        </span>
      </CardContent>
    </Card>
  )
}

function DistributionList({
  title,
  description,
  items,
  total,
}: {
  title: string
  description: string
  items: { label: string; count: number }[]
  total: number
}) {
  return (
    <Card>
      <CardContent className="p-5">
        <h2 className="text-xs font-semibold text-text-strong">{title}</h2>
        <p className="mb-4 text-[11px] text-text-soft">{description}</p>

        {items.length === 0 ? (
          <p className="text-xs text-text-soft">No data yet.</p>
        ) : (
          <ul className="space-y-3">
            {items.slice(0, 7).map((item) => {
              const percent = total > 0 ? Math.round((item.count / total) * 100) : 0
              return (
                <li key={item.label}>
                  <div className="mb-1 flex items-center justify-between text-[11px]">
                    <span className="truncate text-text-sub">{item.label}</span>
                    <span className="shrink-0 text-text-soft">
                      {item.count} · {percent}%
                    </span>
                  </div>
                  <div className="h-1.5 overflow-hidden rounded-full bg-bg-card-hover">
                    <div
                      className="h-full rounded-full bg-gradient-to-r from-sky-500 to-emerald-500"
                      style={{ width: `${Math.max(percent, 3)}%` }}
                    />
                  </div>
                </li>
              )
            })}
          </ul>
        )}
      </CardContent>
    </Card>
  )
}

function PeopleList({
  title,
  description,
  icon: Icon,
  children,
  empty,
}: {
  title: string
  description: string
  icon: typeof Users
  children: React.ReactNode
  empty: boolean
}) {
  return (
    <Card>
      <CardContent className="p-5">
        <div className="mb-3 flex items-start justify-between gap-2">
          <div>
            <h2 className="text-xs font-semibold text-text-strong">{title}</h2>
            <p className="text-[11px] text-text-soft">{description}</p>
          </div>
          <Icon className="size-4 text-text-soft" />
        </div>
        {empty ? <p className="text-xs text-text-soft">Nothing scheduled.</p> : children}
      </CardContent>
    </Card>
  )
}

export default function EmployeeDashboardPage() {
  const { can } = usePermissions()
  const { data, isLoading, isError, refetch } = useEmployeeDashboard()

  const canCreate = can('employees', 'create')

  if (isLoading) {
    return (
      <div className="p-4 md:p-6">
        <div className="mx-auto max-w-7xl space-y-4">
          <div className="h-16 animate-pulse rounded-2xl bg-bg-card" />
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4">
            {Array.from({ length: 8 }).map((_, index) => (
              <div key={index} className="h-24 animate-pulse rounded-xl bg-bg-card" />
            ))}
          </div>
        </div>
      </div>
    )
  }

  if (isError || !data) {
    return (
      <div className="p-4 md:p-6">
        <div className="mx-auto max-w-xl rounded-2xl border border-border bg-bg-card p-8 text-center">
          <AlertTriangle className="mx-auto size-6 text-amber-500" />
          <h1 className="mt-3 text-sm font-semibold text-text-strong">
            Employee dashboard unavailable
          </h1>
          <p className="mt-1 text-xs text-text-sub">
            We could not load workforce metrics. Check that the API is running and try again.
          </p>
          <Button className="mt-4" variant="outline" onClick={() => refetch()}>
            Retry
          </Button>
        </div>
      </div>
    )
  }

  const kpis = [
    {
      label: 'Total employees',
      value: data.totalEmployees,
      hint: 'All active records',
      icon: Users,
      accent: 'bg-sky-500/15 text-sky-500',
    },
    {
      label: 'Active',
      value: data.activeEmployees,
      hint: 'Currently working',
      icon: UserCheck,
      accent: 'bg-emerald-500/15 text-emerald-500',
    },
    {
      label: 'On leave',
      value: data.onLeave,
      hint: 'Approved absence today',
      icon: CalendarDays,
      accent: 'bg-violet-500/15 text-violet-500',
    },
    {
      label: 'New this month',
      value: data.newThisMonth,
      hint: 'Joined since month start',
      icon: UserPlus,
      accent: 'bg-cyan-500/15 text-cyan-500',
    },
    {
      label: 'Pending onboarding',
      value: data.pendingOnboarding,
      hint: 'Checklists in progress',
      icon: Hourglass,
      accent: 'bg-amber-500/15 text-amber-500',
    },
    {
      label: 'On probation',
      value: data.onProbation,
      hint: 'Awaiting confirmation',
      icon: CalendarCheck,
      accent: 'bg-orange-500/15 text-orange-500',
    },
    {
      label: 'Serving notice',
      value: data.servingNotice,
      hint: 'Exit in progress',
      icon: UserMinus,
      accent: 'bg-rose-500/15 text-rose-500',
    },
    {
      label: 'Exited',
      value: data.exited,
      hint: 'Historical records kept',
      icon: FileWarning,
      accent: 'bg-muted text-muted-foreground',
    },
  ]

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-7xl space-y-4">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h1 className="text-lg font-semibold tracking-tight text-text-strong">
              Workforce overview
            </h1>
            <p className="mt-1 text-xs text-text-sub">
              Employee lifecycle health, distribution and the actions that need HR attention.
            </p>
          </div>
          <div className="flex flex-wrap items-center gap-2">
            <Button variant="outline" asChild>
              <Link to="/employees">Open directory</Link>
            </Button>
            {canCreate ? (
              <Button asChild>
                <Link to="/employees/new">
                  <Plus className="mr-2 size-4" />
                  Add employee
                </Link>
              </Button>
            ) : null}
          </div>
        </div>

        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4">
          {kpis.map((kpi) => (
            <KpiCard key={kpi.label} {...kpi} />
          ))}
        </div>

        <div className="grid grid-cols-1 gap-4 lg:grid-cols-2 xl:grid-cols-3">
          <DistributionList
            title="Department distribution"
            description="Headcount by business unit."
            items={data.byDepartment}
            total={data.totalEmployees}
          />
          <DistributionList
            title="Employment type"
            description="Workforce composition by contract type."
            items={data.byEmploymentType}
            total={data.totalEmployees}
          />

          <Card>
            <CardContent className="p-5">
              <div className="mb-3 flex items-start justify-between gap-2">
                <div>
                  <h2 className="text-xs font-semibold text-text-strong">Needs attention</h2>
                  <p className="text-[11px] text-text-soft">
                    Probation, onboarding and record gaps.
                  </p>
                </div>
                <AlertTriangle className="size-4 text-amber-500" />
              </div>

              {data.needsAttention.length === 0 ? (
                <div className="rounded-lg border border-dashed border-border p-4 text-center">
                  <p className="text-xs text-text-sub">No outstanding employee actions.</p>
                </div>
              ) : (
                <ul className="space-y-2">
                  {data.needsAttention.map((item) => (
                    <li key={`${item.employeeId}-${item.reason}`}>
                      <Link
                        to="/employees/$employeeId"
                        params={{ employeeId: item.employeeId }}
                        className="flex items-start justify-between gap-2 rounded-lg border border-border bg-bg-card-hover/30 p-2.5 transition-colors hover:border-primary/40"
                      >
                        <div className="min-w-0">
                          <p className="truncate text-xs font-medium text-text-strong">
                            {item.fullName}
                          </p>
                          <p className="text-[11px] text-text-sub">{item.reason}</p>
                        </div>
                        <Badge variant={item.severity === 'warning' ? 'warning' : 'info'}>
                          {item.severity === 'warning' ? 'Action' : 'Review'}
                        </Badge>
                      </Link>
                    </li>
                  ))}
                </ul>
              )}

              <Separator className="my-4" />
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-[11px] uppercase tracking-wide text-text-soft">
                    Pending documents
                  </p>
                  <p className="text-xs text-text-strong">
                    {data.pendingDocuments} awaiting verification
                  </p>
                </div>
                <Badge variant={data.pendingDocuments > 0 ? 'warning' : 'success'}>
                  {data.pendingDocuments > 0 ? 'Review' : 'Clear'}
                </Badge>
              </div>
            </CardContent>
          </Card>
        </div>

        <div className="grid grid-cols-1 gap-4 lg:grid-cols-3">
          <Card className="lg:col-span-1">
            <CardContent className="p-5">
              <div className="mb-3 flex items-start justify-between gap-2">
                <div>
                  <h2 className="text-xs font-semibold text-text-strong">Recent additions</h2>
                  <p className="text-[11px] text-text-soft">Latest employees to join.</p>
                </div>
                <UserPlus className="size-4 text-text-soft" />
              </div>

              {data.recentJoiners.length === 0 ? (
                <p className="text-xs text-text-soft">No employees added yet.</p>
              ) : (
                <ul className="space-y-2">
                  {data.recentJoiners.map((employee) => (
                    <li key={employee.id}>
                      <Link
                        to="/employees/$employeeId"
                        params={{ employeeId: employee.id }}
                        className="flex items-center gap-3 rounded-lg p-2 transition-colors hover:bg-bg-card-hover"
                      >
                        <Avatar className="size-8">
                          {employee.photoUrl ? <AvatarImage src={employee.photoUrl} alt="" /> : null}
                          <AvatarFallback className="bg-primary/15 text-[10px] font-semibold text-primary">
                            {initials(employee.fullName)}
                          </AvatarFallback>
                        </Avatar>
                        <div className="min-w-0 flex-1">
                          <p className="truncate text-xs font-medium text-text-strong">
                            {employee.fullName}
                          </p>
                          <p className="truncate text-[11px] text-text-soft">
                            {employee.designationTitle ?? employee.departmentName ?? 'Employee'}
                          </p>
                        </div>
                        <span className="shrink-0 text-[11px] text-text-soft">
                          {formatDate(employee.dateOfJoining)}
                        </span>
                      </Link>
                    </li>
                  ))}
                </ul>
              )}
            </CardContent>
          </Card>

          <PeopleList
            title="Upcoming birthdays"
            description="Next 30 days."
            icon={Cake}
            empty={data.upcomingBirthdays.length === 0}
          >
            <ul className="space-y-2">
              {data.upcomingBirthdays.map((item) => (
                <li key={item.employeeId} className="flex items-center justify-between gap-2">
                  <Link
                    to="/employees/$employeeId"
                    params={{ employeeId: item.employeeId }}
                    className="min-w-0 flex-1 text-xs text-text-strong hover:underline"
                  >
                    {item.fullName}
                  </Link>
                  <span className="shrink-0 text-[11px] text-text-soft">
                    {item.daysUntil === 0 ? 'Today' : `in ${item.daysUntil}d`}
                  </span>
                </li>
              ))}
            </ul>
          </PeopleList>

          <PeopleList
            title="Work anniversaries"
            description="Next 45 days."
            icon={PartyPopper}
            empty={data.upcomingAnniversaries.length === 0}
          >
            <ul className="space-y-2">
              {data.upcomingAnniversaries.map((item) => (
                <li key={item.employeeId} className="flex items-center justify-between gap-2">
                  <Link
                    to="/employees/$employeeId"
                    params={{ employeeId: item.employeeId }}
                    className="min-w-0 flex-1 truncate text-xs text-text-strong hover:underline"
                  >
                    {item.fullName}
                  </Link>
                  <span className="shrink-0 text-[11px] text-text-soft">
                    {item.years} {item.years === 1 ? 'year' : 'years'}
                    {item.daysUntil === 0 ? ' · today' : ` · in ${item.daysUntil}d`}
                  </span>
                </li>
              ))}
            </ul>
          </PeopleList>
        </div>

        <Card>
          <CardContent className="p-5">
            <h2 className="text-xs font-semibold text-text-strong">Recent employee activity</h2>
            <p className="mb-4 text-[11px] text-text-soft">
              Profile, employment and document changes across the workspace.
            </p>

            {data.recentActivities.length === 0 ? (
              <p className="text-xs text-text-soft">No recorded activity yet.</p>
            ) : (
              <ol className="space-y-3">
                {data.recentActivities.map((entry) => (
                  <li key={entry.id} className="flex gap-3">
                    <span className="mt-1 size-2 shrink-0 rounded-full bg-primary" />
                    <div className="min-w-0">
                      <p className="text-xs text-text-strong">
                        {entry.details || labelize(entry.action)}
                      </p>
                      <p className="text-[11px] text-text-soft">
                        {entry.entity} · {entry.performedBy} · {formatDateTime(entry.occurredAt)}
                      </p>
                    </div>
                  </li>
                ))}
              </ol>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
