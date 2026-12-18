import {
  ArrowLeft,
  Archive,
  ArchiveRestore,
  Briefcase,
  Building2,
  CalendarDays,
  Mail,
  MapPin,
  Pencil,
  UserRound,
} from 'lucide-react'
import { Avatar, AvatarFallback, AvatarImage, Badge, Button } from '@/components/ui'
import type { EmployeeDetail } from '../api/employee.types'
import { formatDate, initials, labelize } from '../utils/employee.helpers'
import { EmployeeStatusBadge } from './EmployeeStatusBadge'

function Meta({ icon: Icon, label, value }: { icon: typeof Mail; label: string; value: string }) {
  return (
    <div className="flex items-start gap-2">
      <Icon className="mt-0.5 size-3.5 shrink-0 text-text-soft" />
      <div className="min-w-0">
        <p className="text-[10px] uppercase tracking-wide text-text-soft">{label}</p>
        <p className="truncate text-xs text-text-strong">{value}</p>
      </div>
    </div>
  )
}

interface EmployeeProfileHeaderProps {
  employee: EmployeeDetail
  canEdit: boolean
  canArchive: boolean
  isBusy?: boolean
  onBack: () => void
  onEdit: () => void
  onArchive: () => void
  onRestore: () => void
  onChangeStatus: () => void
}

export function EmployeeProfileHeader({
  employee,
  canEdit,
  canArchive,
  isBusy,
  onBack,
  onEdit,
  onArchive,
  onRestore,
  onChangeStatus,
}: EmployeeProfileHeaderProps) {
  return (
    <div className="rounded-2xl border border-border bg-bg-card p-5">
      <div className="mb-4 flex items-center justify-between gap-3">
        <Button variant="ghost" size="sm" onClick={onBack} className="text-text-sub">
          <ArrowLeft className="mr-1.5 size-4" />
          Back to directory
        </Button>

        <div className="flex flex-wrap items-center gap-2">
          {canEdit ? (
            <>
              <Button variant="outline" size="sm" onClick={onChangeStatus} disabled={isBusy}>
                Change status
              </Button>
              <Button variant="outline" size="sm" onClick={onEdit} disabled={isBusy}>
                <Pencil className="mr-1.5 size-4" />
                Edit
              </Button>
            </>
          ) : null}

          {canArchive && !employee.isArchived ? (
            <Button variant="outline" size="sm" onClick={onArchive} disabled={isBusy}>
              <Archive className="mr-1.5 size-4" />
              Archive
            </Button>
          ) : null}

          {canArchive && employee.isArchived ? (
            <Button variant="outline" size="sm" onClick={onRestore} disabled={isBusy}>
              <ArchiveRestore className="mr-1.5 size-4" />
              Restore
            </Button>
          ) : null}
        </div>
      </div>

      <div className="flex flex-col gap-5 lg:flex-row lg:items-start lg:justify-between">
        <div className="flex min-w-0 items-start gap-4">
          <Avatar className="size-16 shrink-0 rounded-2xl">
            {employee.photoUrl ? <AvatarImage src={employee.photoUrl} alt="" /> : null}
            <AvatarFallback className="rounded-2xl bg-primary/15 text-lg font-semibold text-primary">
              {initials(employee.fullName)}
            </AvatarFallback>
          </Avatar>

          <div className="min-w-0">
            <div className="flex flex-wrap items-center gap-2">
              <h1 className="text-lg font-semibold tracking-tight text-text-strong">
                {employee.fullName}
              </h1>
              <EmployeeStatusBadge status={employee.status} />
              {employee.isArchived ? <Badge variant="muted">Archived</Badge> : null}
            </div>
            <p className="mt-0.5 text-xs text-text-sub">
              {employee.employeeCode}
              {employee.jobTitle ? ` · ${employee.jobTitle}` : ''}
            </p>

            <div className="mt-4 grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4">
              <Meta
                icon={Building2}
                label="Department"
                value={employee.departmentName ?? 'Not assigned'}
              />
              <Meta
                icon={Briefcase}
                label="Designation"
                value={employee.designationTitle ?? 'Not assigned'}
              />
              <Meta
                icon={UserRound}
                label="Reporting manager"
                value={employee.managerName ?? 'Not assigned'}
              />
              <Meta
                icon={CalendarDays}
                label="Joined"
                value={formatDate(employee.dateOfJoining)}
              />
              <Meta icon={Mail} label="Work email" value={employee.email} />
              <Meta
                icon={MapPin}
                label="Work mode"
                value={`${labelize(employee.workMode)} · ${
                  employee.workLocation ?? employee.officeLocation ?? 'No location'
                }`}
              />
            </div>
          </div>
        </div>

        <div className="w-full shrink-0 rounded-xl border border-border bg-bg-surface p-4 lg:w-64">
          <div className="flex items-center justify-between text-[11px] text-text-sub">
            <span>Profile completion</span>
            <span className="font-semibold text-text-strong">{employee.profileCompletion}%</span>
          </div>
          <div className="mt-2 h-2 overflow-hidden rounded-full bg-bg-card-hover">
            <div
              className="h-full rounded-full bg-gradient-to-r from-emerald-500 to-sky-500"
              style={{ width: `${employee.profileCompletion}%` }}
            />
          </div>
          <p className="mt-2 text-[11px] text-text-soft">
            {employee.profileCompletion === 100
              ? 'Every required profile field is complete.'
              : 'Add missing personal, banking or employment details to reach 100%.'}
          </p>
          <div className="mt-3 flex flex-wrap gap-1.5">
            <Badge variant="outline">{labelize(employee.employmentType)}</Badge>
            <Badge variant="outline">{labelize(employee.onboardingStatus)}</Badge>
          </div>
        </div>
      </div>
    </div>
  )
}
