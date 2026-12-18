import { Archive, ArchiveRestore, Briefcase, Building2, Mail, MapPin, UserCheck, UserX } from 'lucide-react'
import { Avatar, AvatarFallback, AvatarImage, Badge, Button } from '@/components/ui'
import type { EmployeeDirectoryItem } from '../api/employee.types'
import { cn } from '@/lib/utils'
import { formatDate, initials } from '../utils/employee.helpers'
import { EmployeeStatusBadge } from './EmployeeStatusBadge'

interface EmployeeCardProps {
  employee: EmployeeDirectoryItem
  selected: boolean
  onToggle: () => void
  onOpen: () => void
  canUpdate: boolean
  canArchive: boolean
  onActivate: () => void
  onDeactivate: () => void
  onArchive: () => void
  onRestore: () => void
}

export function EmployeeCard({
  employee,
  selected,
  onToggle,
  onOpen,
  canUpdate,
  canArchive,
  onActivate,
  onDeactivate,
  onArchive,
  onRestore,
}: EmployeeCardProps) {
  return (
    <div
      className={cn(
        'group flex flex-col rounded-2xl border bg-bg-card p-5 shadow-[0_4px_20px_-2px_rgba(15,23,42,0.05)] transition-all duration-300 hover:-translate-y-0.5 hover:shadow-[0_24px_60px_-12px_rgba(15,23,42,0.12)]',
        selected ? 'border-primary ring-1 ring-primary/40' : 'border-border'
      )}
    >
      <div className="flex items-start gap-3">
        <input
          type="checkbox"
          aria-label={`Select ${employee.fullName}`}
          className="mt-1 size-4 shrink-0 accent-[hsl(var(--primary))]"
          checked={selected}
          onChange={onToggle}
        />

        <button type="button" onClick={onOpen} className="flex min-w-0 flex-1 items-start gap-3 text-left">
          <Avatar className="size-12 shrink-0">
            {employee.photoUrl ? <AvatarImage src={employee.photoUrl} alt="" /> : null}
            <AvatarFallback className="bg-primary/15 text-sm font-semibold text-primary">
              {initials(employee.fullName)}
            </AvatarFallback>
          </Avatar>

          <div className="min-w-0 flex-1">
            <div className="flex items-start justify-between gap-2">
              <div className="min-w-0">
                <p className="truncate text-sm font-semibold text-text-strong">
                  {employee.fullName}
                </p>
                <p className="mt-0.5 text-[11px] text-text-soft">{employee.employeeCode}</p>
              </div>
              <EmployeeStatusBadge status={employee.status} />
            </div>
          </div>
        </button>
      </div>

      <div className="mt-4 space-y-2">
        <div className="flex items-center gap-2 text-xs text-text-sub">
          <Building2 className="size-3.5 shrink-0 text-text-soft" />
          <span className="truncate">{employee.departmentName ?? 'No department'}</span>
        </div>
        <div className="flex items-center gap-2 text-xs text-text-sub">
          <Briefcase className="size-3.5 shrink-0 text-text-soft" />
          <span className="truncate">{employee.designationTitle ?? 'No designation'}</span>
        </div>
        <div className="flex items-center gap-2 text-xs text-text-sub">
          <Mail className="size-3.5 shrink-0 text-text-soft" />
          <span className="truncate">{employee.email}</span>
        </div>
        <div className="flex items-center gap-2 text-xs text-text-sub">
          <MapPin className="size-3.5 shrink-0 text-text-soft" />
          <span className="truncate">
            {employee.workLocation ?? employee.officeLocation ?? 'Location not set'}
          </span>
        </div>
      </div>

      <div className="mt-4 space-y-2">
        <div className="flex items-center justify-between text-[11px] text-text-soft">
          <span>Profile completion</span>
          <span>{employee.profileCompletion}%</span>
        </div>
        <div className="h-1.5 overflow-hidden rounded-full bg-bg-card-hover">
          <div
            className="h-full rounded-full bg-gradient-to-r from-emerald-500 to-sky-500"
            style={{ width: `${employee.profileCompletion}%` }}
          />
        </div>
      </div>

      <div className="mt-4 flex items-center justify-between border-t border-border pt-3">
        <span className="inline-flex items-center gap-1.5 text-[11px] text-text-soft">
          Joined {formatDate(employee.dateOfJoining)}
        </span>
        <div className="flex items-center gap-1">
          {employee.isArchived ? (
            canArchive ? (
              <Button variant="ghost" size="sm" title="Restore" onClick={onRestore}>
                <ArchiveRestore className="size-4" />
              </Button>
            ) : (
              <Badge variant="muted">Archived</Badge>
            )
          ) : (
            <>
              {canUpdate ? (
                <Button
                  variant="ghost"
                  size="sm"
                  title={employee.status === 'Suspended' ? 'Activate' : 'Deactivate'}
                  onClick={employee.status === 'Suspended' ? onActivate : onDeactivate}
                >
                  {employee.status === 'Suspended' ? (
                    <UserCheck className="size-4" />
                  ) : (
                    <UserX className="size-4" />
                  )}
                </Button>
              ) : null}
              {canArchive ? (
                <Button variant="ghost" size="sm" title="Archive" onClick={onArchive}>
                  <Archive className="size-4" />
                </Button>
              ) : null}
            </>
          )}
          <Button variant="ghost" size="sm" className="text-primary" onClick={onOpen}>
            View
          </Button>
        </div>
      </div>
    </div>
  )
}
