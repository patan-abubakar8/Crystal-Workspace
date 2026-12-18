import { useMemo, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { CalendarPlus, Check, X } from 'lucide-react'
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
import { cn } from '@/lib/utils'
import { apiClient, ApiError } from '@/core/api/client'
import { queryKeys } from '@/core/api/queryClient'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'

interface LeaveBalance {
  id: string
  leaveTypeId: string
  leaveTypeName: string
  year: number
  entitledDays: number
  usedDays: number
  availableDays: number
}

interface LeaveType {
  id: string
  name: string
  code: string
  isActive: boolean
}

interface LeaveRequest {
  id: string
  employeeId: string
  employeeName: string
  leaveTypeName: string
  startDate: string
  endDate: string
  totalDays: number
  reason: string
  status: string
  appliedAt: string
}

interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

const STATUS_VARIANT: Record<
  string,
  'success' | 'warning' | 'destructive' | 'muted'
> = {
  Approved: 'success',
  Pending: 'warning',
  Rejected: 'destructive',
  Cancelled: 'muted',
}

const formatDate = (value?: string | null) => {
  if (!value) return 'â€”'
  const parsed = new Date(value)
  return Number.isNaN(parsed.getTime()) ? 'â€”' : parsed.toLocaleDateString()
}

const todayIso = () => new Date().toISOString().slice(0, 10)

const daysBetween = (start: string, end: string) => {
  if (!start || !end) return 0
  const from = new Date(`${start}T00:00:00`)
  const to = new Date(`${end}T00:00:00`)
  if (Number.isNaN(from.getTime()) || Number.isNaN(to.getTime()) || to < from) return 0
  return Math.round((to.getTime() - from.getTime()) / 86_400_000) + 1
}

export default function LeavesListPage() {
  const { can } = usePermissions()
  const { success, error } = useNotification()
  const queryClient = useQueryClient()

  const [tab, setTab] = useState<'mine' | 'team'>('mine')
  const [applyOpen, setApplyOpen] = useState(false)
  const [form, setForm] = useState({
    leaveTypeId: '',
    startDate: todayIso(),
    endDate: todayIso(),
    reason: '',
  })

  const canApprove = can('leave', 'update')
  const canApply = can('leave', 'create')

  const { data: balances } = useQuery({
    queryKey: queryKeys.leaves.balances(),
    queryFn: () => apiClient.get<LeaveBalance[]>('/leaves/balances'),
  })

  const { data: leaveTypes } = useQuery({
    queryKey: queryKeys.leaves.types,
    queryFn: () => apiClient.get<LeaveType[]>('/leaves/types'),
    enabled: applyOpen,
  })

  const { data: mine } = useQuery({
    queryKey: queryKeys.leaves.my,
    queryFn: () => apiClient.get<LeaveRequest[]>('/leaves/requests/mine'),
  })

  const { data: pending, isLoading: isPendingLoading } = useQuery({
    queryKey: [...queryKeys.leaves.pending, 'list'],
    queryFn: () =>
      apiClient.get<PagedResult<LeaveRequest>>(
        '/leaves/requests?page=1&pageSize=50&status=Pending'
      ),
    enabled: canApprove,
  })

  const apply = useMutation({
    mutationFn: () =>
      apiClient.post<LeaveRequest>('/leaves/requests', {
        leaveTypeId: form.leaveTypeId,
        startDate: form.startDate,
        endDate: form.endDate,
        reason: form.reason.trim(),
        contactNumber: null,
        handoverToEmployeeId: null,
      }),
    onSuccess: () => {
      success('Leave requested', 'Your request was submitted for approval.')
      setApplyOpen(false)
      setForm({ leaveTypeId: '', startDate: todayIso(), endDate: todayIso(), reason: '' })
      queryClient.invalidateQueries({ queryKey: queryKeys.leaves.my })
      queryClient.invalidateQueries({ queryKey: queryKeys.leaves.balances() })
      queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.mine })
    },
    onError: (err) =>
      error('Could not apply', err instanceof ApiError ? err.message : 'Check the dates and try again.'),
  })

  const review = useMutation({
    mutationFn: ({ id, status }: { id: string; status: 'Approved' | 'Rejected' }) =>
      apiClient.put<LeaveRequest>(`/leaves/requests/${id}/review`, {
        status,
        rejectionReason: status === 'Rejected' ? 'Rejected from the leaves workspace' : null,
      }),
    onSuccess: (request) => {
      success('Request reviewed', `${request.employeeName}'s request is now ${request.status}.`)
      queryClient.invalidateQueries({ queryKey: queryKeys.leaves.pending })
      queryClient.invalidateQueries({ queryKey: queryKeys.leaves.my })
      queryClient.invalidateQueries({ queryKey: queryKeys.leaves.balances() })
    },
    onError: (err) =>
      error('Could not review', err instanceof ApiError ? err.message : 'Try again in a moment.'),
  })

  const requestedDays = useMemo(
    () => daysBetween(form.startDate, form.endDate),
    [form.startDate, form.endDate]
  )

  const totalAvailable = (balances ?? []).reduce(
    (sum, balance) => sum + balance.availableDays,
    0
  )

  const canSubmit = Boolean(form.leaveTypeId && form.reason.trim() && requestedDays > 0)

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-7xl space-y-4">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h1 className="text-xs font-bold text-text-strong">Leaves</h1>
            <p className="mt-1 text-xs text-text-sub">
              Balances, requests and approvals for your workspace.
            </p>
          </div>
          {canApply ? (
            <Button onClick={() => setApplyOpen(true)}>
              <CalendarPlus className="mr-2 size-4" />
              Apply for Leave
            </Button>
          ) : null}
        </div>

        {/* Balances */}
        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4">
          {(balances ?? []).map((balance) => {
            const used =
              balance.entitledDays > 0
                ? Math.min(100, (balance.usedDays / balance.entitledDays) * 100)
                : 0
            return (
              <Card key={balance.id}>
                <CardContent className="p-4">
                  <div className="flex items-center justify-between">
                    <p className="text-xs text-text-sub">{balance.leaveTypeName}</p>
                    <Badge variant="outline">{balance.year}</Badge>
                  </div>
                  <p className="mt-1 text-xs font-semibold text-text-strong">
                    {balance.availableDays}
                    <span className="ml-1 text-xs font-normal text-text-soft">days left</span>
                  </p>
                  <div className="mt-2 h-1.5 overflow-hidden rounded-full bg-bg-card-hover">
                    <div
                      className={cn(
                        'h-full rounded-full',
                        used > 80 ? 'bg-rose-500' : 'bg-emerald-500'
                      )}
                      style={{ width: `${used}%` }}
                    />
                  </div>
                  <p className="mt-1 text-[11px] text-text-soft">
                    {balance.usedDays} used of {balance.entitledDays}
                  </p>
                </CardContent>
              </Card>
            )
          })}

          {(balances ?? []).length === 0 ? (
            <Card className="sm:col-span-2 xl:col-span-4">
              <CardContent className="p-5 text-xs text-text-soft">
                No leave balances allocated for this year.
              </CardContent>
            </Card>
          ) : null}
        </div>

        {totalAvailable > 0 ? (
          <p className="text-xs text-text-sub">
            {totalAvailable} leave days available across all types.
          </p>
        ) : null}

        {/* Tabs */}
        {canApprove ? (
          <div className="flex gap-2">
            <Button
              variant={tab === 'mine' ? 'default' : 'outline'}
              size="sm"
              onClick={() => setTab('mine')}
            >
              My requests ({(mine ?? []).length})
            </Button>
            <Button
              variant={tab === 'team' ? 'default' : 'outline'}
              size="sm"
              onClick={() => setTab('team')}
            >
              Pending approvals ({pending?.totalCount ?? 0})
            </Button>
          </div>
        ) : null}

        {tab === 'mine' || !canApprove ? (
          <Card>
            <div className="border-b border-border px-5 py-3">
              <h2 className="text-xs font-semibold text-text-strong">My leave requests</h2>
            </div>
            <ul className="divide-y divide-border">
              {(mine ?? []).map((request) => (
                <li key={request.id} className="flex flex-wrap items-center justify-between gap-3 p-4">
                  <div>
                    <p className="text-xs font-medium text-text-strong">
                      {request.leaveTypeName}
                    </p>
                    <p className="text-[11px] text-text-sub">
                      {formatDate(request.startDate)} â†’ {formatDate(request.endDate)} Â·{' '}
                      {request.totalDays} day{request.totalDays === 1 ? '' : 's'}
                    </p>
                    <p className="mt-1 max-w-xl text-xs text-text-sub">{request.reason}</p>
                  </div>
                  <div className="flex items-center gap-3">
                    <span className="text-[11px] text-text-soft">
                      Applied {formatDate(request.appliedAt)}
                    </span>
                    <Badge variant={STATUS_VARIANT[request.status] ?? 'muted'}>
                      {request.status}
                    </Badge>
                  </div>
                </li>
              ))}

              {(mine ?? []).length === 0 ? (
                <li className="p-8 text-center text-xs text-text-soft">
                  You have not requested any leave yet.
                </li>
              ) : null}
            </ul>
          </Card>
        ) : (
          <Card>
            <div className="border-b border-border px-5 py-3">
              <h2 className="text-xs font-semibold text-text-strong">Pending approvals</h2>
            </div>
            <ul className="divide-y divide-border">
              {(pending?.items ?? []).map((request) => (
                <li key={request.id} className="flex flex-wrap items-center justify-between gap-3 p-4">
                  <div>
                    <p className="text-xs font-medium text-text-strong">
                      {request.employeeName} Â· {request.leaveTypeName}
                    </p>
                    <p className="text-[11px] text-text-sub">
                      {formatDate(request.startDate)} â†’ {formatDate(request.endDate)} Â·{' '}
                      {request.totalDays} day{request.totalDays === 1 ? '' : 's'}
                    </p>
                    <p className="mt-1 max-w-xl text-xs text-text-sub">{request.reason}</p>
                  </div>
                  <div className="flex gap-2">
                    <Button
                      size="sm"
                      disabled={review.isPending}
                      onClick={() => review.mutate({ id: request.id, status: 'Approved' })}
                    >
                      <Check className="mr-1.5 size-4" />
                      Approve
                    </Button>
                    <Button
                      size="sm"
                      variant="outline"
                      disabled={review.isPending}
                      onClick={() => review.mutate({ id: request.id, status: 'Rejected' })}
                    >
                      <X className="mr-1.5 size-4" />
                      Reject
                    </Button>
                  </div>
                </li>
              ))}

              {!isPendingLoading && (pending?.items?.length ?? 0) === 0 ? (
                <li className="p-8 text-center text-xs text-text-soft">
                  No leave requests are waiting for approval.
                </li>
              ) : null}
            </ul>
          </Card>
        )}
      </div>

      <Dialog
        open={applyOpen}
        onOpenChange={(open) => {
          setApplyOpen(open)
          if (!open)
            setForm({ leaveTypeId: '', startDate: todayIso(), endDate: todayIso(), reason: '' })
        }}
      >
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Apply for Leave</DialogTitle>
            <DialogDescription>
              Requests are sent to your approver and deducted once approved.
            </DialogDescription>
          </DialogHeader>

          <form
            className="space-y-3"
            onSubmit={(event) => {
              event.preventDefault()
              if (canSubmit) apply.mutate()
            }}
          >
            <div className="space-y-1.5">
              <Label htmlFor="leaveType">Leave type *</Label>
              <select
                id="leaveType"
                className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                value={form.leaveTypeId}
                onChange={(event) => setForm({ ...form, leaveTypeId: event.target.value })}
              >
                <option value="">Select leave type</option>
                {(leaveTypes ?? [])
                  .filter((type) => type.isActive)
                  .map((type) => (
                    <option key={type.id} value={type.id}>
                      {type.name}
                    </option>
                  ))}
              </select>
            </div>

            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
              <div className="space-y-1.5">
                <Label htmlFor="startDate">Start date *</Label>
                <Input
                  id="startDate"
                  type="date"
                  value={form.startDate}
                  onChange={(event) => setForm({ ...form, startDate: event.target.value })}
                />
              </div>
              <div className="space-y-1.5">
                <Label htmlFor="endDate">End date *</Label>
                <Input
                  id="endDate"
                  type="date"
                  value={form.endDate}
                  onChange={(event) => setForm({ ...form, endDate: event.target.value })}
                />
              </div>
            </div>

            <p className="text-xs text-text-sub">
              Selected duration: <span className="font-medium text-text-strong">{requestedDays}</span>{' '}
              day{requestedDays === 1 ? '' : 's'}
            </p>

            <div className="space-y-1.5">
              <Label htmlFor="reason">Reason *</Label>
              <textarea
                id="reason"
                rows={3}
                className="w-full rounded-md border border-input bg-background px-3 py-2 text-xs text-foreground placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring"
                value={form.reason}
                onChange={(event) => setForm({ ...form, reason: event.target.value })}
              />
            </div>

            <DialogFooter>
              <Button
                type="button"
                variant="outline"
                onClick={() => setApplyOpen(false)}
                disabled={apply.isPending}
              >
                Cancel
              </Button>
              <Button type="submit" disabled={!canSubmit || apply.isPending}>
                {apply.isPending ? 'Submittingâ€¦' : 'Submit request'}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    </div>
  )
}




