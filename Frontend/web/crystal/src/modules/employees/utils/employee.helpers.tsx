import type { EmployeeDetail, EmployeeFormValues } from '../api/employee.types'

export const EMPLOYEE_STATUSES = [
  'Draft',
  'Invited',
  'Onboarding',
  'Active',
  'Probation',
  'OnLeave',
  'Suspended',
  'NoticePeriod',
  'Exited',
] as const

export const EMPLOYMENT_TYPES = ['FullTime', 'PartTime', 'Contract', 'Intern', 'Consultant'] as const

export const WORK_MODES = ['Office', 'Remote', 'Hybrid', 'Field'] as const

export const GENDERS = ['Male', 'Female', 'Non-binary', 'Prefer not to say'] as const

export const MARITAL_STATUSES = ['Single', 'Married', 'Divorced', 'Widowed'] as const

export const DOCUMENT_TYPES = [
  'Identity',
  'Education',
  'Employment',
  'Medical',
  'Other',
] as const

export const ARCHIVED_STATUSES = ['Resigned', 'Terminated'] as const

export type BadgeVariant = 'success' | 'warning' | 'info' | 'muted' | 'destructive' | 'default'

const STATUS_VARIANTS: Record<string, BadgeVariant> = {
  Active: 'success',
  Probation: 'warning',
  OnLeave: 'info',
  Onboarding: 'info',
  Invited: 'info',
  Draft: 'muted',
  Suspended: 'destructive',
  NoticePeriod: 'warning',
  Resigned: 'muted',
  Terminated: 'destructive',
  Exited: 'muted',
}

export function statusVariant(status?: string | null): BadgeVariant {
  return (status && STATUS_VARIANTS[status]) || 'muted'
}

export function labelize(value?: string | null): string {
  if (!value) return '—'
  return value
    .replace(/([a-z0-9])([A-Z])/g, '$1 $2')
    .replace(/_/g, ' ')
    .trim()
}

export function initials(name?: string | null): string {
  return (name ?? '')
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]?.toUpperCase())
    .join('') || 'NA'
}

export function formatDate(value?: string | null): string {
  if (!value) return '—'
  const parsed = new Date(value)
  return Number.isNaN(parsed.getTime()) ? '—' : parsed.toLocaleDateString()
}

export function formatDateTime(value?: string | null): string {
  if (!value) return '—'
  const parsed = new Date(value)
  if (Number.isNaN(parsed.getTime())) return '—'
  return parsed.toLocaleString(undefined, {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  })
}

export function formatHours(minutesOrHours: number, unit: 'minutes' | 'hours' = 'hours'): string {
  if (unit === 'minutes') {
    return `${(Number(minutesOrHours || 0) / 60).toFixed(1)}h`
  }
  return `${(Number(minutesOrHours) || 0).toFixed(1)}h`
}

export function formatCurrency(value?: number | null, currency?: string | null): string {
  if (value === null || value === undefined) return '—'
  try {
    return new Intl.NumberFormat(undefined, {
      style: 'currency',
      currency: currency || 'USD',
      maximumFractionDigits: 0,
    }).format(value)
  } catch {
    return `${currency ?? ''} ${value.toLocaleString()}`.trim()
  }
}

export function todayInputValue(): string {
  const now = new Date()
  const local = new Date(now.getTime() - now.getTimezoneOffset() * 60_000)
  return local.toISOString().slice(0, 10)
}

export function dateInputValue(value?: string | null): string {
  if (!value) return ''
  return value.slice(0, 10)
}

export function toUtcIso(date: string): string | null {
  if (!date) return null
  return `${date}T00:00:00Z`
}

export function emptyEmployeeForm(): EmployeeFormValues {
  return {
    employeeCode: '',
    firstName: '',
    middleName: '',
    lastName: '',
    email: '',
    personalEmail: '',
    phoneNumber: '',
    alternatePhone: '',
    dateOfBirth: '',
    gender: '',
    maritalStatus: '',
    photoUrl: '',
    address: '',
    permanentAddress: '',
    city: '',
    country: '',
    emergencyContactName: '',
    emergencyContactRelationship: '',
    emergencyContactPhone: '',
    emergencyContactEmail: '',
    departmentId: '',
    designationId: '',
    jobTitle: '',
    employmentType: 'FullTime',
    status: 'Active',
    dateOfJoining: todayInputValue(),
    workMode: 'Office',
    workLocation: '',
    officeLocation: '',
    managerId: '',
    probationPeriodMonths: '',
    confirmationDate: '',
    noticePeriodDays: '',
    weeklyWorkingDays: '5',
    attendancePolicyId: '',
    leavePolicyId: '',
    createLogin: false,
    temporaryPassword: '',
  }
}

export function employeeToFormValues(employee: EmployeeDetail): EmployeeFormValues {
  return {
    ...emptyEmployeeForm(),
    employeeCode: employee.employeeCode,
    firstName: employee.firstName,
    middleName: employee.middleName ?? '',
    lastName: employee.lastName,
    email: employee.email,
    personalEmail: employee.personalEmail ?? '',
    phoneNumber: employee.phoneNumber,
    alternatePhone: employee.alternatePhone ?? '',
    dateOfBirth: dateInputValue(employee.dateOfBirth),
    gender: employee.gender ?? '',
    maritalStatus: employee.maritalStatus ?? '',
    photoUrl: employee.photoUrl ?? '',
    address: employee.address ?? '',
    permanentAddress: employee.permanentAddress ?? '',
    city: employee.city ?? '',
    country: employee.country ?? '',
    departmentId: employee.departmentId,
    designationId: employee.designationId,
    jobTitle: employee.jobTitle ?? '',
    employmentType: employee.employmentType,
    status: employee.status,
    dateOfJoining: dateInputValue(employee.dateOfJoining),
    workMode: employee.workMode,
    workLocation: employee.workLocation ?? '',
    officeLocation: employee.officeLocation ?? '',
    managerId: employee.managerId ?? '',
    probationPeriodMonths: employee.probationEndsAt
      ? String(
          Math.max(
            1,
            Math.round(
              (new Date(employee.probationEndsAt).getTime() -
                new Date(employee.dateOfJoining).getTime()) /
                (1000 * 60 * 60 * 24 * 30)
            )
          )
        )
      : '',
    confirmationDate: dateInputValue(employee.confirmationDate),
    noticePeriodDays: employee.noticePeriodDays ? String(employee.noticePeriodDays) : '',
    weeklyWorkingDays: String(employee.weeklyWorkingDays || 5),
    createLogin: false,
    temporaryPassword: '',
  }
}

const optionalText = (value: string) => (value.trim() === '' ? null : value.trim())
const optionalNumber = (value: string) => (value.trim() === '' ? null : Number(value))

export function toCreateEmployeePayload(values: EmployeeFormValues) {
  return {
    employeeCode: optionalText(values.employeeCode),
    firstName: values.firstName.trim(),
    middleName: optionalText(values.middleName),
    lastName: values.lastName.trim(),
    email: values.email.trim(),
    personalEmail: optionalText(values.personalEmail),
    phoneNumber: values.phoneNumber.trim(),
    alternatePhone: optionalText(values.alternatePhone),
    dateOfBirth: toUtcIso(values.dateOfBirth),
    gender: optionalText(values.gender),
    maritalStatus: optionalText(values.maritalStatus),
    dateOfJoining: toUtcIso(values.dateOfJoining) ?? new Date().toISOString(),
    employmentType: values.employmentType,
    status: values.status || null,
    departmentId: values.departmentId,
    designationId: values.designationId,
    jobTitle: optionalText(values.jobTitle),
    managerId: optionalText(values.managerId),
    workLocation: optionalText(values.workLocation),
    officeLocation: optionalText(values.officeLocation),
    workMode: values.workMode,
    address: optionalText(values.address),
    permanentAddress: optionalText(values.permanentAddress),
    city: optionalText(values.city),
    country: optionalText(values.country),
    photoUrl: optionalText(values.photoUrl),
    probationPeriodMonths: optionalNumber(values.probationPeriodMonths),
    confirmationDate: toUtcIso(values.confirmationDate),
    noticePeriodDays: optionalNumber(values.noticePeriodDays),
    weeklyWorkingDays: optionalNumber(values.weeklyWorkingDays),
    attendancePolicyId: optionalText(values.attendancePolicyId),
    leavePolicyId: optionalText(values.leavePolicyId),
    bankName: null,
    bankAccountNumber: null,
    taxId: null,
    createLogin: values.createLogin,
    temporaryPassword: values.createLogin ? values.temporaryPassword : undefined,
  }
}

export function toUpdateEmployeePayload(values: EmployeeFormValues) {
  return {
    firstName: values.firstName.trim(),
    middleName: optionalText(values.middleName),
    lastName: values.lastName.trim(),
    email: values.email.trim(),
    personalEmail: optionalText(values.personalEmail),
    phoneNumber: values.phoneNumber.trim(),
    alternatePhone: optionalText(values.alternatePhone),
    dateOfBirth: toUtcIso(values.dateOfBirth),
    gender: optionalText(values.gender),
    maritalStatus: optionalText(values.maritalStatus),
    dateOfJoining: toUtcIso(values.dateOfJoining) ?? new Date().toISOString(),
    employmentType: values.employmentType,
    status: values.status,
    departmentId: values.departmentId,
    designationId: values.designationId,
    jobTitle: optionalText(values.jobTitle),
    managerId: optionalText(values.managerId),
    workLocation: optionalText(values.workLocation),
    officeLocation: optionalText(values.officeLocation),
    workMode: values.workMode,
    address: optionalText(values.address),
    permanentAddress: optionalText(values.permanentAddress),
    city: optionalText(values.city),
    country: optionalText(values.country),
    photoUrl: optionalText(values.photoUrl),
    probationPeriodMonths: optionalNumber(values.probationPeriodMonths),
    confirmationDate: toUtcIso(values.confirmationDate),
    noticePeriodDays: optionalNumber(values.noticePeriodDays),
    weeklyWorkingDays: optionalNumber(values.weeklyWorkingDays),
    attendancePolicyId: optionalText(values.attendancePolicyId),
    leavePolicyId: optionalText(values.leavePolicyId),
  }
}

// ---------------------------------------------------------------- CSV import

const CSV_HEADERS: Record<string, keyof EmployeeFormValues> = {
  'first name': 'firstName',
  firstname: 'firstName',
  'middle name': 'middleName',
  'last name': 'lastName',
  lastname: 'lastName',
  email: 'email',
  'work email': 'email',
  phone: 'phoneNumber',
  'phone number': 'phoneNumber',
  'personal email': 'personalEmail',
  'employee code': 'employeeCode',
  'job title': 'jobTitle',
  'work location': 'workLocation',
  'office location': 'officeLocation',
}

function splitCsvLine(line: string): string[] {
  const cells: string[] = []
  let value = ''
  let quoted = false

  for (let index = 0; index < line.length; index++) {
    const character = line[index]

    if (quoted) {
      if (character === '"' && line[index + 1] === '"') {
        value += '"'
        index++
      } else if (character === '"') {
        quoted = false
      } else {
        value += character
      }
      continue
    }

    if (character === '"') {
      quoted = true
    } else if (character === ',') {
      cells.push(value.trim())
      value = ''
    } else {
      value += character
    }
  }

  cells.push(value.trim())
  return cells
}

export interface ParsedCsvRow {
  row: number
  values: Partial<EmployeeFormValues>
}

export function parseEmployeeCsv(text: string): ParsedCsvRow[] {
  const lines = text
    .replace(/^\uFEFF/, '')
    .split(/\r?\n/)
    .filter((line) => line.trim().length > 0)

  if (lines.length < 2) return []

  const headers = splitCsvLine(lines[0]).map((header) => header.toLowerCase().trim())

  return lines.slice(1).map((line, index) => {
    const cells = splitCsvLine(line)
    const values: Partial<EmployeeFormValues> = {}

    headers.forEach((header, cellIndex) => {
      const key = CSV_HEADERS[header]
      if (!key) return
      const cell = cells[cellIndex]
      if (cell === undefined || cell === '') return
      ;(values as Record<string, string>)[key] = cell
    })

    return { row: index + 2, values }
  })
}
