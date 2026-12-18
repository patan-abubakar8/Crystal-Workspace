import { Link } from '@tanstack/react-router'
import {
  AlertTriangle,
  Building2,
  GitBranch,
  Layers,
  Plus,
  UserRoundX,
  Users,
  UsersRound,
} from 'lucide-react'
import { Badge, Button, Card, CardContent } from '@/components/ui'
import { cn } from '@/lib/utils'
import { usePermissions } from '@/core/context/PermissionContext'
import { useDepartmentDashboard } from '../hooks/useDepartments'
import { DepartmentStatusBadge } from '../components/DepartmentStatusBadge'
import { formatDateTime, labelize } from '../utils/department.helpers'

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

export default function DepartmentDashboardPage() {
  const { can } = usePermissions()
  const { data, isLoading, isError, refetch } = useDepartmentDashboard()

  const canCreate = can('departments', 'create')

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
            Department dashboard unavailable
          </h1>
          <p className="mt-1 text-xs text-text-sub">
            We could not load organisation metrics. Check the API connection and try again.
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
      label: 'Departments',
      value: data.totalDepartments,
      hint: `${data.activeDepartments} active`,
      icon: Building2,
      accent: 'bg-sky-500/15 text-sky-500',
    },
    {
      label: 'Headcount',
      value: data.totalEmployees,
      hint: 'Across departments',
      icon: Users,
      accent: 'bg-emerald-500/15 text-emerald-500',
    },
    {
      label: 'Without a head',
      value: data.departmentsWithoutManager,
      hint: 'Needs leadership',
      icon: UserRoundX,
      accent: 'bg-amber-500/15 text-amber-500',
    },
    {
      label: 'Empty departments',
      value: data.departmentsWithoutEmployees,
      hint: 'No employees assigned',
      icon: Layers,
      accent: 'bg-violet-500/15 text-violet-500',
    },
    {
      label: 'Unassigned people',
      value: data.unassignedEmployees,
      hint: 'Not in any department',
      icon: UsersRound,
      accent: 'bg-rose-500/15 text-rose-500',
    },
    {
      label: 'New this month',
      value: data.newThisMonth,
      hint: 'Created since month start',
      icon: Plus,
      accent: 'bg-cyan-500/15 text-cyan-500',
    },
    {
      label: 'Inactive',
      value: data.inactiveDepartments,
      hint: 'Paused, not archived',
      icon: GitBranch,
      accent: 'bg-orange-500/15 text-orange-500',
    },
    {
      label: 'Archived',
      value: data.archivedDepartments,
      hint: 'Kept for history',
      icon: Layers,
      accent: 'bg-muted text-muted-foreground',
    },
  ]

  const categories = data.byCategory.slice(0, 6)
  const headcount = data.headcountByDepartment.slice(0, 8)
  const maxHeadcount = headcount.reduce((max, item) => Math.max(max, item.count), 1)

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-7xl space-y-4">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h1 className="text-lg font-semibold tracking-tight text-text-strong">
              Department overview
            </h1>
            <p className="mt-1 text-xs text-text-sub">
              Structure, staffing and the gaps that need an owner.
            </p>
          </div>
          <div className="flex flex-wrap items-center gap-2">
            <Button variant="outline" asChild>
              <Link to="/departments">Open directory</Link>
            </Button>
            {canCreate ? (
              <Button asChild>
                <Link to="/departments">
                  <Plus className="mr-2 size-4" />
                  New department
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

        <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
          <Card>
            <CardContent className="p-5">
              <h2 className="text-xs font-semibold text-text-strong">Largest departments</h2>
              <p className="mb-4 text-[11px] text-text-soft">Headcount by business unit.</p>

              {headcount.length === 0 ? (
                <p className="text-xs text-text-soft">No employees assigned yet.</p>
              ) : (
                <ul className="space-y-3">
                  {headcount.map((item) => (
                    <li key={item.label}>
                      <div className="mb-1 flex items-center justify-between text-[11px]">
                        <span className="truncate text-text-sub">{item.label}</span>
                        <span className="shrink-0 text-text-soft">{item.count}</span>
                      </div>
                      <div className="h-1.5 overflow-hidden rounded-full bg-bg-card-hover">
                        <div
                          className="h-full rounded-full bg-gradient-to-r from-sky-500 to-emerald-500"
                          style={{ width: `${Math.max((item.count / maxHeadcount) * 100, 3)}%` }}
                        />
                      </div>
                    </li>
                  ))}
                </ul>
              )}
            </CardContent>
          </Card>

          <Card>
            <CardContent className="p-5">
              <h2 className="text-xs font-semibold text-text-strong">Needs attention</h2>
              <p className="mb-4 text-[11px] text-text-soft">
                Leadership gaps, empty departments and unassigned people.
              </p>

              {data.needsAttention.length === 0 ? (
                <div className="rounded-lg border border-dashed border-border p-4 text-center">
                  <p className="text-xs text-text-sub">The structure is fully staffed and owned.</p>
                </div>
              ) : (
                <ul className="space-y-2">
                  {data.needsAttention.map((item) => (
                    <li key={`${item.departmentId}-${item.reason}`}>
                      <Link
                        to="/departments/$departmentId"
                        params={{ departmentId: item.departmentId }}
                        className="flex items-start justify-between gap-2 rounded-lg border border-border bg-bg-card-hover/30 p-2.5 transition-colors hover:border-primary/40"
                      >
                        <div className="min-w-0">
                          <p className="truncate text-xs font-medium text-text-strong">
                            {item.name}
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

              {data.byCategory.length > 0 ? (
                <>
                  <div className="my-4 h-px bg-border" />
                  <p className="mb-2 text-[11px] uppercase tracking-wide text-text-soft">
                    By category
                  </p>
                  <div className="flex flex-wrap gap-1.5">
                    {categories.map((category) => (
                      <Badge key={category.label} variant="muted">
                        {category.label} · {category.count}
                      </Badge>
                    ))}
                  </div>
                </>
              ) : null}
            </CardContent>
          </Card>
        </div>

        <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
          <Card>
            <CardContent className="p-5">
              <h2 className="text-xs font-semibold text-text-strong">Recently created</h2>
              <p className="mb-3 text-[11px] text-text-soft">Newest departments in the workspace.</p>

              {data.recentlyCreated.length === 0 ? (
                <p className="text-xs text-text-soft">No departments yet.</p>
              ) : (
                <ul className="space-y-1.5">
                  {data.recentlyCreated.map((department) => (
                    <li key={department.id}>
                      <Link
                        to="/departments/$departmentId"
                        params={{ departmentId: department.id }}
                        className="flex items-center justify-between gap-2 rounded-lg p-2 transition-colors hover:bg-bg-card-hover"
                      >
                        <div className="min-w-0">
                          <p className="truncate text-xs font-medium text-text-strong">
                            {department.name}
                          </p>
                          <p className="text-[11px] text-text-soft">
                            {department.code} · {department.employeeCount} employees
                          </p>
                        </div>
                        <DepartmentStatusBadge status={department.status} />
                      </Link>
                    </li>
                  ))}
                </ul>
              )}
            </CardContent>
          </Card>

          <Card>
            <CardContent className="p-5">
              <h2 className="text-xs font-semibold text-text-strong">Department activity</h2>
              <p className="mb-3 text-[11px] text-text-soft">
                Structure, leadership and status changes.
              </p>

              {data.recentActivity.length === 0 ? (
                <p className="text-xs text-text-soft">No recorded activity yet.</p>
              ) : (
                <ol className="space-y-3">
                  {data.recentActivity.slice(0, 8).map((entry) => (
                    <li key={entry.id} className="flex gap-3">
                      <span className="mt-1 size-2 shrink-0 rounded-full bg-primary" />
                      <div className="min-w-0">
                        <p className="text-xs text-text-strong">
                          {entry.details || labelize(entry.action)}
                        </p>
                        <p className="text-[11px] text-text-soft">
                          {entry.performedBy} · {formatDateTime(entry.occurredAt)}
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
    </div>
  )
}
