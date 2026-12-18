import { useEffect, useMemo, useState } from 'react'
import {
  Avatar,
  AvatarFallback,
  AvatarImage,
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
  Separator,
} from '@/components/ui'
import { ApiError } from '@/core/api/client'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'
import { useEmployeeDirectoryOptions } from '@/modules/employees'
import type { TeamListItem } from '../api/department.types'
import { TEAM_ROLES } from '../api/team.schema'
import {
  useAddTeamMembers,
  useRemoveTeamMember,
  useTeamDetail,
} from '../hooks/useDepartments'
import { initials } from '../utils/department.helpers'

export function TeamMembersDialog({
  open,
  onOpenChange,
  team,
  departmentId,
}: {
  open: boolean
  onOpenChange: (open: boolean) => void
  team?: TeamListItem | null
  departmentId: string
}) {
  const { can } = usePermissions()
  const { success, error } = useNotification()

  const [search, setSearch] = useState('')
  const [selected, setSelected] = useState<Set<string>>(new Set())
  const [role, setRole] = useState<string>('Member')
  const [isPrimary, setIsPrimary] = useState(false)

  const { data: detail, isLoading } = useTeamDetail(team?.id, open)
  const { data: employees } = useEmployeeDirectoryOptions(open)
  const addMembers = useAddTeamMembers()
  const removeMember = useRemoveTeamMember()

  const canManage = can('departments', 'update')

  useEffect(() => {
    if (!open) {
      setSelected(new Set())
      setSearch('')
      setRole('Member')
      setIsPrimary(false)
    }
  }, [open])

  const members = detail?.members ?? []
  const activeIds = useMemo(
    () => new Set(members.filter((member) => member.isActive).map((member) => member.employeeId)),
    [members]
  )

  const candidates = useMemo(() => {
    const term = search.trim().toLowerCase()

    return (employees?.items ?? []).filter((employee) => {
      if (employee.departmentId !== departmentId) return false
      if (activeIds.has(employee.id)) return false
      if (!term) return true
      return (
        employee.fullName.toLowerCase().includes(term) ||
        employee.employeeCode.toLowerCase().includes(term) ||
        employee.email.toLowerCase().includes(term)
      )
    })
  }, [employees, departmentId, activeIds, search])

  const toggle = (id: string) =>
    setSelected((current) => {
      const next = new Set(current)
      if (next.has(id)) next.delete(id)
      else next.add(id)
      return next
    })

  const submit = async () => {
    if (!team || selected.size === 0) return

    try {
      const result = await addMembers.mutateAsync({
        id: team.id,
        employeeIds: Array.from(selected),
        role,
        isPrimary,
      })

      success(
        'Membership updated',
        `${result.added} member${result.added === 1 ? '' : 's'} added${
          result.skipped > 0 ? `, ${result.skipped} skipped` : ''
        }.`
      )
      setSelected(new Set())
    } catch (err) {
      error('Could not add members', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const remove = async (employeeId: string, fullName: string) => {
    if (!team) return

    try {
      await removeMember.mutateAsync({ id: team.id, employeeId })
      success('Member removed', `${fullName} is no longer on the team; the history is kept.`)
    } catch (err) {
      error('Could not remove member', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-h-[90vh] max-w-2xl overflow-y-auto">
        <DialogHeader>
          <DialogTitle>{team ? `${team.name} members` : 'Team members'}</DialogTitle>
          <DialogDescription>
            Membership keeps roles and dates, so removing someone never deletes their employee
            record and former members stay visible in history.
          </DialogDescription>
        </DialogHeader>

        {isLoading || !detail ? (
          <div className="space-y-2 py-2">
            {Array.from({ length: 3 }).map((_, index) => (
              <div key={index} className="h-10 animate-pulse rounded-lg bg-bg-card-hover" />
            ))}
          </div>
        ) : (
          <div className="space-y-4">
            <div>
              <p className="mb-2 text-[11px] uppercase tracking-wide text-text-soft">
                Active members ({detail.memberCount})
              </p>

              {members.filter((member) => member.isActive).length === 0 ? (
                <p className="text-xs text-text-soft">No active members yet.</p>
              ) : (
                <ul className="space-y-1">
                  {members
                    .filter((member) => member.isActive)
                    .map((member) => (
                      <li
                        key={member.assignmentId}
                        className="flex items-center gap-3 rounded-lg border border-border px-2 py-2"
                      >
                        <Avatar className="size-8">
                          <AvatarFallback className="bg-primary/15 text-[10px] font-semibold text-primary">
                            {initials(member.fullName)}
                          </AvatarFallback>
                        </Avatar>
                        <div className="min-w-0 flex-1">
                          <p className="truncate text-xs font-medium text-text-strong">
                            {member.fullName}
                          </p>
                          <p className="truncate text-[11px] text-text-soft">
                            {member.employeeCode}
                            {member.designationTitle ? ` · ${member.designationTitle}` : ''}
                          </p>
                        </div>
                        <Badge variant="muted">{member.role}</Badge>
                        {member.isPrimary ? <Badge variant="info">Primary</Badge> : null}
                        {canManage ? (
                          <Button
                            size="sm"
                            variant="ghost"
                            onClick={() => remove(member.employeeId, member.fullName)}
                            disabled={removeMember.isPending}
                          >
                            Remove
                          </Button>
                        ) : null}
                      </li>
                    ))}
                </ul>
              )}
            </div>

            {detail.formerMemberCount > 0 ? (
              <div>
                <Separator className="mb-3" />
                <p className="mb-2 text-[11px] uppercase tracking-wide text-text-soft">
                  Former members ({detail.formerMemberCount})
                </p>
                <ul className="space-y-1">
                  {members
                    .filter((member) => !member.isActive)
                    .map((member) => (
                      <li
                        key={member.assignmentId}
                        className="flex items-center justify-between rounded-lg px-2 py-1.5 text-[11px] text-text-soft"
                      >
                        <span className="truncate">
                          {member.fullName} · {member.employeeCode}
                        </span>
                        <span>left {new Date(member.endedAt ?? '').toLocaleDateString()}</span>
                      </li>
                    ))}
                </ul>
              </div>
            ) : null}

            {canManage ? (
              <>
                <Separator />
                <div className="space-y-2">
                  <p className="text-[11px] uppercase tracking-wide text-text-soft">
                    Add employees from this department
                  </p>

                  <Input
                    placeholder="Search by name, code or email…"
                    value={search}
                    onChange={(event) => setSearch(event.target.value)}
                  />

                  <div className="max-h-40 space-y-1 overflow-y-auto rounded-lg border border-border p-2">
                    {candidates.length === 0 ? (
                      <p className="px-1 py-2 text-[11px] text-text-soft">
                        Everyone in this department is already on the team.
                      </p>
                    ) : (
                      candidates.map((employee) => (
                        <label
                          key={employee.id}
                          className="flex cursor-pointer items-center gap-2 rounded-md px-1 py-1 text-xs text-text-sub hover:bg-bg-card-hover"
                        >
                          <input
                            type="checkbox"
                            className="size-3.5 accent-primary"
                            checked={selected.has(employee.id)}
                            onChange={() => toggle(employee.id)}
                          />
                          <span className="truncate">
                            {employee.fullName} · {employee.employeeCode}
                          </span>
                          <span className="ml-auto shrink-0 text-[11px] text-text-soft">
                            {employee.designationTitle ?? employee.email}
                          </span>
                        </label>
                      ))
                    )}
                  </div>

                  <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
                    <div className="space-y-1.5">
                      <Label htmlFor="membership-role">Membership role</Label>
                      <select
                        id="membership-role"
                        className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                        value={role}
                        onChange={(event) => setRole(event.target.value)}
                      >
                        {TEAM_ROLES.map((option) => (
                          <option key={option} value={option}>
                            {option}
                          </option>
                        ))}
                      </select>
                    </div>

                    <label className="mt-6 inline-flex items-center gap-2 text-[11px] text-text-sub">
                      <input
                        type="checkbox"
                        className="size-3.5 accent-primary"
                        checked={isPrimary}
                        onChange={(event) => setIsPrimary(event.target.checked)}
                      />
                      Make this their primary team
                    </label>
                  </div>
                </div>
              </>
            ) : null}
          </div>
        )}

        <DialogFooter>
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            Close
          </Button>
          {canManage ? (
            <Button onClick={submit} disabled={addMembers.isPending || selected.size === 0}>
              {addMembers.isPending
                ? 'Adding…'
                : `Add ${selected.size > 0 ? selected.size : ''} member${selected.size === 1 ? '' : 's'}`}
            </Button>
          ) : null}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
