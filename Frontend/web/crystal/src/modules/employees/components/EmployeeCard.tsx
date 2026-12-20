import {
  Archive,
  ArchiveRestore,
  Building2,
  Mail,
  UserCheck,
  UserX,
} from 'lucide-react'
import { Avatar, AvatarFallback, AvatarImage, Badge, Button } from '@/components/ui'
import type { EmployeeDirectoryItem } from '../api/employee.types'
import { cn } from '@/lib/utils'
import { formatDate, initials } from '../utils/employee.helpers'
import { EmployeeStatusBadge } from './EmployeeStatusBadge'

const ACCENT_PALETTES = [
  ['bg-sky-500', 'bg-emerald-500'],
  ['bg-cyan-500', 'bg-lime-500'],
  ['bg-blue-500', 'bg-teal-500'],
] as const

interface EmployeeCardProps {
  employee: EmployeeDirectoryItem
  index: number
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
  index,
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
  const [leftAccent, rightAccent] = ACCENT_PALETTES[index % ACCENT_PALETTES.length]

  return (
    <div
      className="employee-card-entrance group relative isolate mx-auto w-full min-w-0 max-w-[300px] pt-11 pb-3"
      style={{ animationDelay: `${Math.min(index, 8) * 55}ms` }}
    >
      <span
        aria-hidden="true"
        className={cn(
          'employee-card-accent absolute left-[-1.25rem] right-10 top-16 bottom-10 z-0 -rotate-6 rounded-[1.4rem] transition-transform duration-500 group-hover:-rotate-12 group-hover:scale-105',
          leftAccent
        )}
      />
      <span
        aria-hidden="true"
        className={cn(
          'employee-card-accent absolute left-10 right-[-1.25rem] top-16 bottom-10 z-0 rotate-6 rounded-[1.4rem] transition-transform duration-500 group-hover:rotate-12 group-hover:scale-105',
          rightAccent
        )}
      />

      <article
        className={cn(
          'relative z-10 flex min-h-[350px] min-w-0 flex-col rounded-3xl border bg-bg-card px-5 pb-4 shadow-[0_8px_28px_-10px_rgba(15,23,42,0.2)] transition-all duration-300 hover:-translate-y-1 hover:shadow-[0_20px_44px_-14px_rgba(15,23,42,0.25)]',
          selected ? 'border-primary ring-1 ring-primary/40' : 'border-border'
        )}
      >
        <input
          type="checkbox"
          aria-label={`Select ${employee.fullName}`}
          className="absolute left-4 top-4 z-20 size-4 accent-[hsl(var(--primary))]"
          checked={selected}
          onChange={onToggle}
        />
        <div className="absolute right-4 top-4 z-20">
          <EmployeeStatusBadge status={employee.status} />
        </div>

        <button
          type="button"
          onClick={onOpen}
          aria-label={`Open ${employee.fullName}'s profile`}
          className="relative z-10 mx-auto -mt-10 rounded-full outline-none transition-transform duration-300 hover:scale-105 focus-visible:ring-2 focus-visible:ring-primary focus-visible:ring-offset-2"
        >
          <Avatar className="size-20 border-4 border-white shadow-[0_8px_24px_-8px_rgba(15,23,42,0.28)]">
            {employee.photoUrl ? <AvatarImage src={employee.photoUrl} alt="" /> : null}
            <AvatarFallback className="bg-black text-lg font-medium text-white">
              {initials(employee.fullName)}
            </AvatarFallback>
          </Avatar>
        </button>

        <button
          type="button"
          onClick={onOpen}
          className="mt-3 rounded-md text-left outline-none focus-visible:ring-2 focus-visible:ring-primary focus-visible:ring-offset-2"
        >
          <p className="truncate text-xl font-normal text-text-strong">{employee.fullName}</p>
          <p className="mt-0.5 truncate text-base text-text-sub">
            {employee.designationTitle ?? 'No designation'}
          </p>
          <p className="mt-1 text-[10px] tracking-wide text-text-soft">{employee.employeeCode}</p>
        </button>

        <div className="mt-4 flex min-w-0 flex-col items-start text-left">
          <div className="flex items-center gap-1.5 text-xs text-text-sub">
            <Building2 className="size-3.5 shrink-0 text-text-soft" />
            <span className="truncate">{employee.departmentName ?? 'No department'}</span>
          </div>
          <p className="mt-1.5 max-w-full truncate text-xs text-text-soft">
            {employee.workLocation ?? employee.officeLocation ?? 'Location not set'}
          </p>
          <div className="mt-1.5 flex max-w-full items-center gap-1.5 text-[11px] text-text-soft">
            <Mail className="size-3.5 shrink-0" />
            <span className="truncate">{employee.email}</span>
          </div>
        </div>

        <div className="mt-4 space-y-2">
          <div className="flex items-center justify-between text-[11px] text-text-soft">
            <span>Profile completion</span>
            <span>{employee.profileCompletion}%</span>
          </div>
          <div className="h-1 overflow-hidden rounded-full bg-bg-card-hover">
            <div
              className="h-full rounded-full bg-gradient-to-r from-emerald-500 to-sky-500"
              style={{ width: `${employee.profileCompletion}%` }}
            />
          </div>
        </div>

        <div className="mt-auto flex items-center justify-between border-t border-border pt-3">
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
      </article>
    </div>
  )
}
