import { Archive, ArchiveRestore, Eye, Pencil, UserCheck, UserX } from 'lucide-react'
import { Avatar, AvatarFallback, AvatarImage, Badge, Button, Card } from '@/components/ui'
import type { EmployeeDirectoryItem } from '../api/employee.types'
import { formatDate, initials } from '../utils/employee.helpers'
import { EmployeeStatusBadge } from './EmployeeStatusBadge'

interface EmployeeTableProps {
  employees: EmployeeDirectoryItem[]
  isLoading: boolean
  selected: Set<string>
  onToggle: (id: string) => void
  onToggleAll: () => void
  onOpen: (employee: EmployeeDirectoryItem) => void
  onQuickView: (employee: EmployeeDirectoryItem) => void
  canUpdate: boolean
  canArchive: boolean
  onActivate: (employee: EmployeeDirectoryItem) => void
  onDeactivate: (employee: EmployeeDirectoryItem) => void
  onArchive: (employee: EmployeeDirectoryItem) => void
  onRestore: (employee: EmployeeDirectoryItem) => void
}

export function EmployeeTable({
  employees,
  isLoading,
  selected,
  onToggle,
  onToggleAll,
  onOpen,
  onQuickView,
  canUpdate,
  canArchive,
  onActivate,
  onDeactivate,
  onArchive,
  onRestore,
}: EmployeeTableProps) {
  const allSelected = employees.length > 0 && employees.every((employee) => selected.has(employee.id))

  return (
    <Card className="overflow-hidden">
      <div className="overflow-x-auto">
        <table className="w-full min-w-[980px] text-left text-xs">
          <thead>
            <tr className="border-b border-border text-[11px] uppercase tracking-wide text-text-soft">
              <th className="w-10 px-4 py-3">
                <input
                  type="checkbox"
                  aria-label="Select all employees"
                  className="size-4 accent-[hsl(var(--primary))]"
                  checked={allSelected}
                  onChange={onToggleAll}
                />
              </th>
              <th className="px-4 py-3 font-semibold">Employee</th>
              <th className="px-4 py-3 font-semibold">Department</th>
              <th className="px-4 py-3 font-semibold">Designation</th>
              <th className="px-4 py-3 font-semibold">Manager</th>
              <th className="px-4 py-3 font-semibold">Joined</th>
              <th className="px-4 py-3 font-semibold">Status</th>
              <th className="px-4 py-3 text-right font-semibold">Actions</th>
            </tr>
          </thead>
          <tbody>
            {isLoading
              ? Array.from({ length: 6 }).map((_, index) => (
                  <tr key={`skeleton-${index}`} className="border-b border-border/60">
                    <td colSpan={8} className="px-4 py-3">
                      <div className="h-9 animate-pulse rounded-lg bg-bg-card-hover" />
                    </td>
                  </tr>
                ))
              : employees.map((employee) => (
                  <tr
                    key={employee.id}
                    className="border-b border-border/60 transition-colors last:border-0 hover:bg-bg-card-hover/40"
                  >
                    <td className="px-4 py-3">
                      <input
                        type="checkbox"
                        aria-label={`Select ${employee.fullName}`}
                        className="size-4 accent-[hsl(var(--primary))]"
                        checked={selected.has(employee.id)}
                        onChange={() => onToggle(employee.id)}
                      />
                    </td>
                    <td className="px-4 py-3">
                      <button
                        type="button"
                        onClick={() => onOpen(employee)}
                        className="flex items-center gap-3 text-left"
                      >
                        <Avatar className="size-9 border border-border">
                          {employee.photoUrl ? <AvatarImage src={employee.photoUrl} alt="" /> : null}
                          <AvatarFallback className="bg-primary/15 text-[11px] font-semibold text-primary">
                            {initials(employee.fullName)}
                          </AvatarFallback>
                        </Avatar>
                        <span className="min-w-0">
                          <span className="flex items-center gap-2">
                            <span className="truncate font-medium text-text-strong">
                              {employee.fullName}
                            </span>
                            {employee.isArchived ? <Badge variant="muted">Archived</Badge> : null}
                          </span>
                          <span className="block truncate text-[11px] text-text-soft">
                            {employee.employeeCode} · {employee.email}
                          </span>
                        </span>
                      </button>
                    </td>
                    <td className="px-4 py-3 text-text-sub">
                      {employee.departmentName ?? '—'}
                    </td>
                    <td className="px-4 py-3 text-text-sub">
                      {employee.designationTitle ?? '—'}
                    </td>
                    <td className="px-4 py-3 text-text-sub">{employee.managerName ?? '—'}</td>
                    <td className="px-4 py-3 text-text-sub">{formatDate(employee.dateOfJoining)}</td>
                    <td className="px-4 py-3">
                      <EmployeeStatusBadge status={employee.status} />
                    </td>
                    <td className="px-4 py-3">
                      <div className="flex items-center justify-end gap-1">
                        <Button
                          variant="ghost"
                          size="sm"
                          title="Quick preview"
                          aria-label={`Quick preview of ${employee.fullName}`}
                          onClick={() => onQuickView(employee)}
                        >
                          <Eye className="size-4" />
                        </Button>
                        <Button
                          variant="ghost"
                          size="sm"
                          title="Open full profile"
                          aria-label={`Open profile of ${employee.fullName}`}
                          onClick={() => onOpen(employee)}
                        >
                          <Pencil className="size-4" />
                        </Button>
                        {employee.isArchived
                          ? canArchive && (
                              <Button
                                variant="ghost"
                                size="sm"
                                title="Restore employee"
                                aria-label={`Restore ${employee.fullName}`}
                                onClick={() => onRestore(employee)}
                              >
                                <ArchiveRestore className="size-4" />
                              </Button>
                            )
                          : null}
                        {!employee.isArchived && canUpdate ? (
                          <Button
                            variant="ghost"
                            size="sm"
                            title={
                              employee.status === 'Suspended'
                                ? 'Activate employee'
                                : 'Deactivate employee'
                            }
                            aria-label={`${
                              employee.status === 'Suspended' ? 'Activate' : 'Deactivate'
                            } ${employee.fullName}`}
                            onClick={() =>
                              employee.status === 'Suspended'
                                ? onActivate(employee)
                                : onDeactivate(employee)
                            }
                          >
                            {employee.status === 'Suspended' ? (
                              <UserCheck className="size-4" />
                            ) : (
                              <UserX className="size-4" />
                            )}
                          </Button>
                        ) : null}
                        {!employee.isArchived && canArchive ? (
                          <Button
                            variant="ghost"
                            size="sm"
                            title="Archive employee"
                            aria-label={`Archive ${employee.fullName}`}
                            onClick={() => onArchive(employee)}
                          >
                            <Archive className="size-4" />
                          </Button>
                        ) : null}
                      </div>
                    </td>
                  </tr>
                ))}

            {!isLoading && employees.length === 0 ? (
              <tr>
                <td colSpan={8} className="px-4 py-12 text-center text-xs text-text-soft">
                  No employees match the current filters.
                </td>
              </tr>
            ) : null}
          </tbody>
        </table>
      </div>
    </Card>
  )
}
