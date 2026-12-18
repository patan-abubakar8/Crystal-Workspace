import { useEffect, useMemo, useState } from 'react'
import {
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
import { useEmployeeDirectoryOptions } from '@/modules/employees'
import type { TeamListItem } from '../api/department.types'
import { emptyTeamForm, teamFormSchema, toTeamPayload, type TeamFormValues } from '../api/team.schema'
import { useCreateTeam, useTeamDetail, useUpdateTeam } from '../hooks/useDepartments'

const inputClass = 'h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground'

export function TeamFormDialog({
  open,
  onOpenChange,
  departmentId,
  team,
}: {
  open: boolean
  onOpenChange: (open: boolean) => void
  departmentId: string
  team?: TeamListItem | null
}) {
  const { success, error } = useNotification()
  const isEdit = Boolean(team)

  const [values, setValues] = useState<TeamFormValues>(emptyTeamForm)
  const [errors, setErrors] = useState<Record<string, string>>({})

  const { data: detail } = useTeamDetail(team?.id, open && isEdit)
  const { data: employees } = useEmployeeDirectoryOptions(open)
  const createTeam = useCreateTeam()
  const updateTeam = useUpdateTeam(team?.id ?? '')
  const isSaving = createTeam.isPending || updateTeam.isPending

  useEffect(() => {
    if (!open) return

    if (detail) {
      setValues({
        name: detail.name,
        code: detail.code,
        description: detail.description ?? '',
        category: detail.category ?? '',
        status: detail.status,
        leaderEmployeeId: detail.leaderEmployeeId ?? '',
        assistantLeaderEmployeeId: detail.assistantLeaderEmployeeId ?? '',
        location: detail.location ?? '',
        workMode: detail.workMode ?? '',
      })
    } else {
      setValues(emptyTeamForm())
    }

    setErrors({})
  }, [open, detail])

  const employeeOptions = useMemo(
    () => (employees?.items ?? []).filter((employee) => employee.departmentId === departmentId),
    [employees, departmentId]
  )

  const update = (key: keyof TeamFormValues, value: string) =>
    setValues((current) => ({ ...current, [key]: value }))

  const submit = async () => {
    const parsed = teamFormSchema.safeParse(values)

    if (!parsed.success) {
      const next: Record<string, string> = {}
      parsed.error.issues.forEach((issue) => {
        const key = String(issue.path[0] ?? 'name')
        if (!next[key]) next[key] = issue.message
      })
      setErrors(next)
      return
    }

    const payload = toTeamPayload(parsed.data, departmentId)

    try {
      if (team) {
        await updateTeam.mutateAsync(payload)
        success('Team updated', `${payload.name} was saved.`)
      } else {
        await createTeam.mutateAsync(payload)
        success('Team created', `${payload.name} now works inside the department.`)
      }
      onOpenChange(false)
    } catch (err) {
      error(
        team ? 'Could not update team' : 'Could not create team',
        err instanceof ApiError ? err.message : 'Review the form and try again.'
      )
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-h-[90vh] max-w-xl overflow-y-auto">
        <DialogHeader>
          <DialogTitle>{isEdit ? 'Edit team' : 'New team'}</DialogTitle>
          <DialogDescription>
            Teams are the working groups inside a department and carry their own leader and members.
            Leave the code blank to let the workspace assign the next one.
          </DialogDescription>
        </DialogHeader>

        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
          <div className="space-y-1.5 sm:col-span-2">
            <Label htmlFor="team-name">Name</Label>
            <Input
              id="team-name"
              value={values.name}
              onChange={(event) => update('name', event.target.value)}
              placeholder="Core Platform Squad"
            />
            {errors.name ? <p className="text-[11px] text-rose-400">{errors.name}</p> : null}
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="team-code">Code</Label>
            <Input
              id="team-code"
              value={values.code}
              onChange={(event) => update('code', event.target.value)}
              placeholder="TEAM-001"
            />
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="team-status">Status</Label>
            <select
              id="team-status"
              className={inputClass}
              value={values.status}
              onChange={(event) => update('status', event.target.value)}
            >
              <option value="Draft">Draft</option>
              <option value="Active">Active</option>
              <option value="Inactive">Inactive</option>
            </select>
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="team-leader">Team leader</Label>
            <select
              id="team-leader"
              className={inputClass}
              value={values.leaderEmployeeId}
              onChange={(event) => update('leaderEmployeeId', event.target.value)}
            >
              <option value="">Not assigned</option>
              {employeeOptions.map((employee) => (
                <option key={employee.id} value={employee.id}>
                  {employee.fullName} · {employee.employeeCode}
                </option>
              ))}
            </select>
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="team-assistant">Assistant leader</Label>
            <select
              id="team-assistant"
              className={inputClass}
              value={values.assistantLeaderEmployeeId}
              onChange={(event) => update('assistantLeaderEmployeeId', event.target.value)}
            >
              <option value="">Not assigned</option>
              {employeeOptions.map((employee) => (
                <option key={employee.id} value={employee.id}>
                  {employee.fullName} · {employee.employeeCode}
                </option>
              ))}
            </select>
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="team-category">Category</Label>
            <Input
              id="team-category"
              value={values.category}
              onChange={(event) => update('category', event.target.value)}
              placeholder="Engineering"
            />
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="team-location">Location</Label>
            <Input
              id="team-location"
              value={values.location}
              onChange={(event) => update('location', event.target.value)}
              placeholder="Tower B, 4th floor"
            />
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="team-work-mode">Work mode</Label>
            <select
              id="team-work-mode"
              className={inputClass}
              value={values.workMode}
              onChange={(event) => update('workMode', event.target.value)}
            >
              <option value="">Not set</option>
              <option value="Office">Office</option>
              <option value="Remote">Remote</option>
              <option value="Hybrid">Hybrid</option>
              <option value="Field">Field</option>
            </select>
          </div>

          <div className="space-y-1.5 sm:col-span-2">
            <Label htmlFor="team-description">Description</Label>
            <textarea
              id="team-description"
              className="min-h-20 w-full rounded-md border border-input bg-background px-3 py-2 text-xs text-foreground"
              value={values.description}
              onChange={(event) => update('description', event.target.value)}
              placeholder="What this team owns and how it works."
            />
          </div>
        </div>

        <DialogFooter>
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            Cancel
          </Button>
          <Button onClick={submit} disabled={isSaving}>
            {isSaving ? 'Saving…' : isEdit ? 'Save changes' : 'Create team'}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
