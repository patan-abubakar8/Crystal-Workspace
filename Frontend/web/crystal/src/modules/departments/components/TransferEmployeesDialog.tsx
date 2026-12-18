import { useEffect, useState } from 'react'
import {
  Badge,
  Button,
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  Input,
  Label,
} from '@/components/ui'
import { ApiError } from '@/core/api/client'
import { useNotification } from '@/core/context/NotificationContext'
import { useAssignDepartmentEmployees, useDepartmentList } from '../hooks/useDepartments'

export function TransferEmployeesDialog({
  open,
  onOpenChange,
  departmentId,
  departmentName,
  employeeIds,
  onDone,
}: {
  open: boolean
  onOpenChange: (open: boolean) => void
  departmentId: string
  departmentName: string
  employeeIds: string[]
  onDone?: () => void
}) {
  const { success, error } = useNotification()
  const [targetId, setTargetId] = useState('')
  const [effectiveDate, setEffectiveDate] = useState('')
  const [reason, setReason] = useState('')

  const { data: departments } = useDepartmentList({ page: 1, pageSize: 200, sortBy: 'name' })
  const assign = useAssignDepartmentEmployees()

  useEffect(() => {
    if (!open) return
    setTargetId('')
    setEffectiveDate('')
    setReason('')
  }, [open])

  const targets = (departments?.items ?? []).filter(
    (item) => item.id !== departmentId && item.status !== 'Archived'
  )

  const submit = async () => {
    if (!targetId) {
      error('Choose a destination', 'Select the department these employees should move to.')
      return
    }

    try {
      const result = await assign.mutateAsync({
        id: targetId,
        employeeIds,
        effectiveDate: effectiveDate || null,
        reason: reason || null,
      })

      success(
        'Employees transferred',
        `${result.moved} moved, ${result.unchanged} already in the destination${
          result.skipped.length > 0 ? `, ${result.skipped.length} skipped` : ''
        }.`
      )
      onOpenChange(false)
      onDone?.()
    } catch (err) {
      error('Transfer failed', err instanceof ApiError ? err.message : 'Please try again.')
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Transfer employees</DialogTitle>
          <DialogDescription>
            Move {employeeIds.length} employee{employeeIds.length === 1 ? '' : 's'} out of{' '}
            {departmentName}. Their employee record, documents and history stay intact; the move is
            written to the transfer history.
          </DialogDescription>
        </DialogHeader>

        <div className="space-y-3">
          <div className="space-y-1.5">
            <Label htmlFor="transfer-target">Destination department</Label>
            <select
              id="transfer-target"
              className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
              value={targetId}
              onChange={(event) => setTargetId(event.target.value)}
            >
              <option value="">Select department</option>
              {targets.map((target) => (
                <option key={target.id} value={target.id}>
                  {target.name} · {target.employeeCount} people
                </option>
              ))}
            </select>
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="transfer-date">Effective date</Label>
            <Input
              id="transfer-date"
              type="date"
              value={effectiveDate}
              onChange={(event) => setEffectiveDate(event.target.value)}
            />
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="transfer-reason">Reason</Label>
            <Input
              id="transfer-reason"
              value={reason}
              onChange={(event) => setReason(event.target.value)}
              placeholder="Restructure, promotion, project need…"
            />
          </div>

          <Badge variant="info">History is preserved for both departments</Badge>
        </div>

        <DialogFooter>
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            Cancel
          </Button>
          <Button onClick={submit} disabled={assign.isPending || employeeIds.length === 0}>
            {assign.isPending ? 'Transferring…' : 'Transfer'}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
