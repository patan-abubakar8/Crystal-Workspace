import type { ReactNode } from 'react'
import { Input, Label } from '@/components/ui'
import { cn } from '@/lib/utils'
import type {
  EmployeeDepartment,
  EmployeeDesignation,
  EmployeeDirectoryItem,
  EmployeeFormValues,
} from '../api/employee.types'
import {
  EMPLOYEE_STATUSES,
  EMPLOYMENT_TYPES,
  GENDERS,
  MARITAL_STATUSES,
  WORK_MODES,
  labelize,
} from '../utils/employee.helpers'

const selectClass =
  'h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring'

interface FieldProps {
  label: string
  htmlFor?: string
  error?: string
  hint?: string
  required?: boolean
  children: ReactNode
  className?: string
}

function Field({ label, htmlFor, error, hint, required, children, className }: FieldProps) {
  return (
    <div className={cn('space-y-1.5', className)}>
      <Label htmlFor={htmlFor} className="text-[11px] font-medium text-text-sub">
        {label}
        {required ? <span className="ml-0.5 text-destructive">*</span> : null}
      </Label>
      {children}
      {error ? (
        <p className="text-[11px] text-destructive">{error}</p>
      ) : hint ? (
        <p className="text-[11px] text-text-soft">{hint}</p>
      ) : null}
    </div>
  )
}

function SectionHeading({ title, description }: { title: string; description: string }) {
  return (
    <div className="border-b border-border pb-2">
      <h3 className="text-xs font-semibold text-text-strong">{title}</h3>
      <p className="text-[11px] text-text-soft">{description}</p>
    </div>
  )
}

interface EmployeeFormProps {
  values: EmployeeFormValues
  errors: Record<string, string>
  onChange: (patch: Partial<EmployeeFormValues>) => void
  departments: EmployeeDepartment[]
  designations: EmployeeDesignation[]
  managers: EmployeeDirectoryItem[]
  section: 'personal' | 'employment' | 'all'
  mode: 'create' | 'edit'
  employeeId?: string
}

export function EmployeeForm({
  values,
  errors,
  onChange,
  departments,
  designations,
  managers,
  section,
  mode,
  employeeId,
}: EmployeeFormProps) {
  const showPersonal = section === 'personal' || section === 'all'
  const showEmployment = section === 'employment' || section === 'all'

  return (
    <div className="space-y-6">
      {showPersonal ? (
        <div className="space-y-4">
          <SectionHeading
            title="Personal information"
            description="Identity, contact details and emergency contact."
          />

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-3">
            <Field label="First name" htmlFor="firstName" error={errors.firstName} required>
              <Input
                id="firstName"
                value={values.firstName}
                onChange={(event) => onChange({ firstName: event.target.value })}
                placeholder="Avery"
              />
            </Field>
            <Field label="Middle name" htmlFor="middleName" error={errors.middleName}>
              <Input
                id="middleName"
                value={values.middleName}
                onChange={(event) => onChange({ middleName: event.target.value })}
              />
            </Field>
            <Field label="Last name" htmlFor="lastName" error={errors.lastName} required>
              <Input
                id="lastName"
                value={values.lastName}
                onChange={(event) => onChange({ lastName: event.target.value })}
                placeholder="Stone"
              />
            </Field>
          </div>

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            <Field
              label="Profile photo URL"
              htmlFor="photoUrl"
              error={errors.photoUrl}
              hint="Link to an image hosted by your media library."
            >
              <Input
                id="photoUrl"
                value={values.photoUrl}
                onChange={(event) => onChange({ photoUrl: event.target.value })}
                placeholder="https://…"
              />
            </Field>
            <Field label="Date of birth" htmlFor="dateOfBirth" error={errors.dateOfBirth}>
              <Input
                id="dateOfBirth"
                type="date"
                value={values.dateOfBirth}
                onChange={(event) => onChange({ dateOfBirth: event.target.value })}
              />
            </Field>
            <Field label="Gender" htmlFor="gender" error={errors.gender}>
              <select
                id="gender"
                className={selectClass}
                value={values.gender}
                onChange={(event) => onChange({ gender: event.target.value })}
              >
                <option value="">Not specified</option>
                {GENDERS.map((option) => (
                  <option key={option} value={option}>
                    {option}
                  </option>
                ))}
              </select>
            </Field>
            <Field label="Marital status" htmlFor="maritalStatus" error={errors.maritalStatus}>
              <select
                id="maritalStatus"
                className={selectClass}
                value={values.maritalStatus}
                onChange={(event) => onChange({ maritalStatus: event.target.value })}
              >
                <option value="">Not specified</option>
                {MARITAL_STATUSES.map((option) => (
                  <option key={option} value={option}>
                    {option}
                  </option>
                ))}
              </select>
            </Field>
          </div>

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            <Field label="Work email" htmlFor="email" error={errors.email} required>
              <Input
                id="email"
                type="email"
                value={values.email}
                onChange={(event) => onChange({ email: event.target.value })}
                placeholder="name@company.com"
              />
            </Field>
            <Field label="Personal email" htmlFor="personalEmail" error={errors.personalEmail}>
              <Input
                id="personalEmail"
                type="email"
                value={values.personalEmail}
                onChange={(event) => onChange({ personalEmail: event.target.value })}
              />
            </Field>
            <Field label="Phone number" htmlFor="phoneNumber" error={errors.phoneNumber} required>
              <Input
                id="phoneNumber"
                value={values.phoneNumber}
                onChange={(event) => onChange({ phoneNumber: event.target.value })}
                placeholder="+1 555 0100"
              />
            </Field>
            <Field label="Alternate phone" htmlFor="alternatePhone" error={errors.alternatePhone}>
              <Input
                id="alternatePhone"
                value={values.alternatePhone}
                onChange={(event) => onChange({ alternatePhone: event.target.value })}
              />
            </Field>
          </div>

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            <Field label="Current address" htmlFor="address" error={errors.address}>
              <textarea
                id="address"
                rows={3}
                className="w-full rounded-md border border-input bg-background px-3 py-2 text-xs text-foreground placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring"
                value={values.address}
                onChange={(event) => onChange({ address: event.target.value })}
                placeholder="Street, building, area"
              />
            </Field>
            <Field label="Permanent address" htmlFor="permanentAddress" error={errors.permanentAddress}>
              <textarea
                id="permanentAddress"
                rows={3}
                className="w-full rounded-md border border-input bg-background px-3 py-2 text-xs text-foreground placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring"
                value={values.permanentAddress}
                onChange={(event) => onChange({ permanentAddress: event.target.value })}
              />
            </Field>
            <Field label="City" htmlFor="city" error={errors.city}>
              <Input
                id="city"
                value={values.city}
                onChange={(event) => onChange({ city: event.target.value })}
              />
            </Field>
            <Field label="Country" htmlFor="country" error={errors.country}>
              <Input
                id="country"
                value={values.country}
                onChange={(event) => onChange({ country: event.target.value })}
              />
            </Field>
          </div>

          <SectionHeading
            title="Emergency contact"
            description="Who we should reach in an emergency."
          />
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            <Field label="Contact name" htmlFor="emergencyContactName" error={errors.emergencyContactName}>
              <Input
                id="emergencyContactName"
                value={values.emergencyContactName}
                onChange={(event) => onChange({ emergencyContactName: event.target.value })}
              />
            </Field>
            <Field
              label="Relationship"
              htmlFor="emergencyContactRelationship"
              error={errors.emergencyContactRelationship}
            >
              <Input
                id="emergencyContactRelationship"
                value={values.emergencyContactRelationship}
                onChange={(event) => onChange({ emergencyContactRelationship: event.target.value })}
                placeholder="Spouse, parent, sibling"
              />
            </Field>
            <Field
              label="Contact phone"
              htmlFor="emergencyContactPhone"
              error={errors.emergencyContactPhone}
            >
              <Input
                id="emergencyContactPhone"
                value={values.emergencyContactPhone}
                onChange={(event) => onChange({ emergencyContactPhone: event.target.value })}
              />
            </Field>
            <Field
              label="Contact email"
              htmlFor="emergencyContactEmail"
              error={errors.emergencyContactEmail}
            >
              <Input
                id="emergencyContactEmail"
                type="email"
                value={values.emergencyContactEmail}
                onChange={(event) => onChange({ emergencyContactEmail: event.target.value })}
              />
            </Field>
          </div>
        </div>
      ) : null}

      {showEmployment ? (
        <div className="space-y-4">
          <SectionHeading
            title="Employment information"
            description="Role, reporting line and work configuration."
          />

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            <Field
              label="Employee ID"
              htmlFor="employeeCode"
              error={errors.employeeCode}
              hint={
                mode === 'create'
                  ? 'Leave blank to use the next generated ID.'
                  : 'Employee IDs are permanent once saved.'
              }
            >
              <Input
                id="employeeCode"
                value={values.employeeCode}
                onChange={(event) => onChange({ employeeCode: event.target.value })}
                placeholder="EMP-0001"
                disabled={mode === 'edit'}
              />
            </Field>
            <Field label="Job title" htmlFor="jobTitle" error={errors.jobTitle}>
              <Input
                id="jobTitle"
                value={values.jobTitle}
                onChange={(event) => onChange({ jobTitle: event.target.value })}
                placeholder="Senior Product Designer"
              />
            </Field>
            <Field label="Department" htmlFor="departmentId" error={errors.departmentId} required>
              <select
                id="departmentId"
                className={selectClass}
                value={values.departmentId}
                onChange={(event) => onChange({ departmentId: event.target.value })}
              >
                <option value="">Select department</option>
                {departments.map((department) => (
                  <option key={department.id} value={department.id}>
                    {department.name}
                  </option>
                ))}
              </select>
            </Field>
            <Field label="Designation" htmlFor="designationId" error={errors.designationId} required>
              <select
                id="designationId"
                className={selectClass}
                value={values.designationId}
                onChange={(event) => onChange({ designationId: event.target.value })}
              >
                <option value="">Select designation</option>
                {designations.map((designation) => (
                  <option key={designation.id} value={designation.id}>
                    {designation.title}
                  </option>
                ))}
              </select>
            </Field>
            <Field label="Employment type" htmlFor="employmentType" error={errors.employmentType}>
              <select
                id="employmentType"
                className={selectClass}
                value={values.employmentType}
                onChange={(event) => onChange({ employmentType: event.target.value })}
              >
                {EMPLOYMENT_TYPES.map((type) => (
                  <option key={type} value={type}>
                    {labelize(type)}
                  </option>
                ))}
              </select>
            </Field>
            <Field label="Employment status" htmlFor="status" error={errors.status}>
              <select
                id="status"
                className={selectClass}
                value={values.status}
                onChange={(event) => onChange({ status: event.target.value })}
              >
                {EMPLOYEE_STATUSES.map((status) => (
                  <option key={status} value={status}>
                    {labelize(status)}
                  </option>
                ))}
              </select>
            </Field>
            <Field label="Joining date" htmlFor="dateOfJoining" error={errors.dateOfJoining} required>
              <Input
                id="dateOfJoining"
                type="date"
                value={values.dateOfJoining}
                onChange={(event) => onChange({ dateOfJoining: event.target.value })}
              />
            </Field>
            <Field label="Reporting manager" htmlFor="managerId" error={errors.managerId}>
              <select
                id="managerId"
                className={selectClass}
                value={values.managerId}
                onChange={(event) => onChange({ managerId: event.target.value })}
              >
                <option value="">No manager</option>
                {managers
                  .filter((manager) => manager.id !== employeeId)
                  .map((manager) => (
                    <option key={manager.id} value={manager.id}>
                      {manager.fullName} · {manager.employeeCode}
                    </option>
                  ))}
              </select>
            </Field>
            <Field label="Work mode" htmlFor="workMode" error={errors.workMode}>
              <select
                id="workMode"
                className={selectClass}
                value={values.workMode}
                onChange={(event) => onChange({ workMode: event.target.value })}
              >
                {WORK_MODES.map((modeOption) => (
                  <option key={modeOption} value={modeOption}>
                    {labelize(modeOption)}
                  </option>
                ))}
              </select>
            </Field>
            <Field
              label="Weekly working days"
              htmlFor="weeklyWorkingDays"
              error={errors.weeklyWorkingDays}
            >
              <Input
                id="weeklyWorkingDays"
                type="number"
                min={1}
                max={7}
                value={values.weeklyWorkingDays}
                onChange={(event) => onChange({ weeklyWorkingDays: event.target.value })}
              />
            </Field>
            <Field label="Work location" htmlFor="workLocation" error={errors.workLocation}>
              <Input
                id="workLocation"
                value={values.workLocation}
                onChange={(event) => onChange({ workLocation: event.target.value })}
                placeholder="Bengaluru, India"
              />
            </Field>
            <Field label="Office location" htmlFor="officeLocation" error={errors.officeLocation}>
              <Input
                id="officeLocation"
                value={values.officeLocation}
                onChange={(event) => onChange({ officeLocation: event.target.value })}
                placeholder="HQ · Floor 4"
              />
            </Field>
            <Field
              label="Probation period (months)"
              htmlFor="probationPeriodMonths"
              error={errors.probationPeriodMonths}
            >
              <Input
                id="probationPeriodMonths"
                type="number"
                min={0}
                max={24}
                value={values.probationPeriodMonths}
                onChange={(event) => onChange({ probationPeriodMonths: event.target.value })}
              />
            </Field>
            <Field label="Confirmation date" htmlFor="confirmationDate" error={errors.confirmationDate}>
              <Input
                id="confirmationDate"
                type="date"
                value={values.confirmationDate}
                onChange={(event) => onChange({ confirmationDate: event.target.value })}
              />
            </Field>
            <Field label="Notice period (days)" htmlFor="noticePeriodDays" error={errors.noticePeriodDays}>
              <Input
                id="noticePeriodDays"
                type="number"
                min={0}
                max={365}
                value={values.noticePeriodDays}
                onChange={(event) => onChange({ noticePeriodDays: event.target.value })}
              />
            </Field>
          </div>

          {mode === 'create' ? (
            <div className="rounded-lg border border-border bg-bg-card-hover/30 p-3">
              <label className="flex items-center gap-2 text-xs text-text-strong">
                <input
                  type="checkbox"
                  className="size-4 accent-[hsl(var(--primary))]"
                  checked={values.createLogin}
                  onChange={(event) => onChange({ createLogin: event.target.checked })}
                />
                Create a workspace login and send the invitation details
              </label>
              {values.createLogin ? (
                <div className="mt-3 max-w-sm space-y-1.5">
                  <Field
                    label="Temporary password"
                    htmlFor="temporaryPassword"
                    error={errors.temporaryPassword}
                    required
                    hint="At least 8 characters. The employee can change it after signing in."
                  >
                    <Input
                      id="temporaryPassword"
                      type="password"
                      value={values.temporaryPassword}
                      onChange={(event) => onChange({ temporaryPassword: event.target.value })}
                    />
                  </Field>
                </div>
              ) : null}
            </div>
          ) : null}
        </div>
      ) : null}
    </div>
  )
}
