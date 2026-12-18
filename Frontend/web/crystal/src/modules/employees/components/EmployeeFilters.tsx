import { ArrowDownUp } from 'lucide-react'
import { Button, Input, Label } from '@/components/ui'
import type { EmployeeDirectoryItem } from '../api/employee.types'
import {
  EMPLOYEE_STATUSES,
  EMPLOYMENT_TYPES,
  labelize,
} from '../utils/employee.helpers'

export interface DirectoryFilterValues {
  departmentId: string
  designationId: string
  status: string
  employmentType: string
  managerId: string
  workLocation: string
  joiningFrom: string
  joiningTo: string
  includeArchived: boolean
}

export const emptyFilters: DirectoryFilterValues = {
  departmentId: '',
  designationId: '',
  status: '',
  employmentType: '',
  managerId: '',
  workLocation: '',
  joiningFrom: '',
  joiningTo: '',
  includeArchived: false,
}

const selectClass =
  'h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring'

export const EMPLOYEE_SORT_OPTIONS = [
  { value: 'name', label: 'Name' },
  { value: 'code', label: 'Employee ID' },
  { value: 'joining', label: 'Joining date' },
  { value: 'department', label: 'Department' },
  { value: 'status', label: 'Status' },
  { value: 'created', label: 'Recently added' },
] as const

export function EmployeeFilters({
  values,
  onChange,
  onReset,
  departments,
  designations,
  managers,
  sortBy,
  descending,
  onSortByChange,
  onDescendingChange,
}: {
  values: DirectoryFilterValues
  onChange: (patch: Partial<DirectoryFilterValues>) => void
  onReset: () => void
  departments: { id: string; name: string }[]
  designations: { id: string; title: string }[]
  managers: EmployeeDirectoryItem[]
  sortBy: string
  descending: boolean
  onSortByChange: (value: string) => void
  onDescendingChange: () => void
}) {
  return (
    <div id="employee-directory-filters" className="rounded-2xl border border-border bg-bg-surface p-4">
      <div className="mb-3 flex items-center justify-between">
        <div>
          <h3 className="text-xs font-semibold text-text-strong">Advanced filters</h3>
          <p className="text-[11px] text-text-soft">
            Narrow the directory by organisation, employment and start date.
          </p>
        </div>
        <Button variant="ghost" size="sm" onClick={onReset}>
          Clear all
        </Button>
      </div>

      <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-4">
        <div className="space-y-1.5">
          <Label className="text-[11px] uppercase tracking-wide text-text-soft">Department</Label>
          <select
            className={selectClass}
            value={values.departmentId}
            onChange={(event) => onChange({ departmentId: event.target.value })}
          >
            <option value="">All departments</option>
            {departments.map((department) => (
              <option key={department.id} value={department.id}>
                {department.name}
              </option>
            ))}
          </select>
        </div>

        <div className="space-y-1.5">
          <Label className="text-[11px] uppercase tracking-wide text-text-soft">Designation</Label>
          <select
            className={selectClass}
            value={values.designationId}
            onChange={(event) => onChange({ designationId: event.target.value })}
          >
            <option value="">All designations</option>
            {designations.map((designation) => (
              <option key={designation.id} value={designation.id}>
                {designation.title}
              </option>
            ))}
          </select>
        </div>

        <div className="space-y-1.5">
          <Label className="text-[11px] uppercase tracking-wide text-text-soft">Status</Label>
          <select
            className={selectClass}
            value={values.status}
            onChange={(event) => onChange({ status: event.target.value })}
          >
            <option value="">All statuses</option>
            {EMPLOYEE_STATUSES.map((status) => (
              <option key={status} value={status}>
                {labelize(status)}
              </option>
            ))}
          </select>
        </div>

        <div className="space-y-1.5">
          <Label className="text-[11px] uppercase tracking-wide text-text-soft">
            Employment type
          </Label>
          <select
            className={selectClass}
            value={values.employmentType}
            onChange={(event) => onChange({ employmentType: event.target.value })}
          >
            <option value="">All types</option>
            {EMPLOYMENT_TYPES.map((type) => (
              <option key={type} value={type}>
                {labelize(type)}
              </option>
            ))}
          </select>
        </div>

        <div className="space-y-1.5">
          <Label className="text-[11px] uppercase tracking-wide text-text-soft">
            Reporting manager
          </Label>
          <select
            className={selectClass}
            value={values.managerId}
            onChange={(event) => onChange({ managerId: event.target.value })}
          >
            <option value="">All managers</option>
            {managers.map((manager) => (
              <option key={manager.id} value={manager.id}>
                {manager.fullName}
              </option>
            ))}
          </select>
        </div>

        <div className="space-y-1.5">
          <Label className="text-[11px] uppercase tracking-wide text-text-soft">
            Work location
          </Label>
          <Input
            value={values.workLocation}
            onChange={(event) => onChange({ workLocation: event.target.value })}
            placeholder="City or office"
          />
        </div>

        <div className="space-y-1.5">
          <Label className="text-[11px] uppercase tracking-wide text-text-soft">Joined from</Label>
          <Input
            type="date"
            value={values.joiningFrom}
            onChange={(event) => onChange({ joiningFrom: event.target.value })}
          />
        </div>

        <div className="space-y-1.5">
          <Label className="text-[11px] uppercase tracking-wide text-text-soft">Joined until</Label>
          <Input
            type="date"
            value={values.joiningTo}
            onChange={(event) => onChange({ joiningTo: event.target.value })}
          />
        </div>

        <div className="space-y-1.5">
          <Label className="text-[11px] uppercase tracking-wide text-text-soft">Sort by</Label>
          <div className="flex gap-2">
            <select
              aria-label="Sort employees"
              className={selectClass}
              value={sortBy}
              onChange={(event) => onSortByChange(event.target.value)}
            >
              {EMPLOYEE_SORT_OPTIONS.map((option) => (
                <option key={option.value} value={option.value}>
                  {option.label}
                </option>
              ))}
            </select>
            <Button
              type="button"
              variant="outline"
              size="icon"
              title={descending ? 'Descending' : 'Ascending'}
              aria-label={descending ? 'Sort ascending' : 'Sort descending'}
              onClick={onDescendingChange}
            >
              <ArrowDownUp className="size-4" />
            </Button>
          </div>
        </div>
      </div>

      <label className="mt-3 flex items-center gap-2 text-xs text-text-sub">
        <input
          type="checkbox"
          className="size-4 accent-[hsl(var(--primary))]"
          checked={values.includeArchived}
          onChange={(event) => onChange({ includeArchived: event.target.checked })}
        />
        Include archived employees
      </label>
    </div>
  )
}
