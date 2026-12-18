import { z } from 'zod'

const optionalEmail = z
  .string()
  .trim()
  .refine((value) => value === '' || z.string().email().safeParse(value).success, {
    message: 'Enter a valid email address',
  })

export const departmentFormSchema = z.object({
  name: z.string().trim().min(1, 'Department name is required').max(160),
  code: z.string().trim().max(40),
  description: z.string().trim().max(1000),
  category: z.string().trim().max(80),
  status: z.string(),
  managerEmployeeId: z.string(),
  assistantManagerEmployeeId: z.string(),
  administratorEmployeeId: z.string(),
  reportingManagerEmployeeId: z.string(),
  location: z.string().trim().max(160),
  officeLocation: z.string().trim().max(160),
  costCenterCode: z.string().trim().max(60),
  email: optionalEmail,
  contactNumber: z.string().trim().max(40),
  effectiveFrom: z.string(),
})

export type DepartmentFormValues = z.infer<typeof departmentFormSchema>

export const emptyDepartmentForm = (): DepartmentFormValues => ({
  name: '',
  code: '',
  description: '',
  category: '',
  status: 'Active',
  managerEmployeeId: '',
  assistantManagerEmployeeId: '',
  administratorEmployeeId: '',
  reportingManagerEmployeeId: '',
  location: '',
  officeLocation: '',
  costCenterCode: '',
  email: '',
  contactNumber: '',
  effectiveFrom: '',
})

export function toDepartmentPayload(values: DepartmentFormValues) {
  const clean = (value: string) => (value.trim() === '' ? null : value.trim())
  const id = (value: string) => (value === '' ? null : value)

  return {
    name: values.name.trim(),
    code: clean(values.code),
    description: clean(values.description),
    category: clean(values.category),
    status: values.status || null,
    managerEmployeeId: id(values.managerEmployeeId),
    assistantManagerEmployeeId: id(values.assistantManagerEmployeeId),
    administratorEmployeeId: id(values.administratorEmployeeId),
    reportingManagerEmployeeId: id(values.reportingManagerEmployeeId),
    location: clean(values.location),
    officeLocation: clean(values.officeLocation),
    costCenterCode: clean(values.costCenterCode),
    email: clean(values.email),
    contactNumber: clean(values.contactNumber),
    effectiveFrom: values.effectiveFrom === '' ? null : values.effectiveFrom,
  }
}
