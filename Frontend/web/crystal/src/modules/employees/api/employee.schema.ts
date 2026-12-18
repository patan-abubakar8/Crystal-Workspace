import { z } from 'zod'

const optionalEmail = z
  .string()
  .trim()
  .refine((value) => value === '' || z.string().email().safeParse(value).success, {
    message: 'Enter a valid email address',
  })

export const personalStepSchema = z.object({
  firstName: z.string().trim().min(1, 'First name is required').max(80),
  middleName: z.string().trim().max(80),
  lastName: z.string().trim().min(1, 'Last name is required').max(80),
  email: z.string().trim().min(1, 'Work email is required').email('Enter a valid work email'),
  personalEmail: optionalEmail,
  phoneNumber: z.string().trim().min(1, 'Phone number is required').max(30),
  alternatePhone: z.string().trim().max(30),
  dateOfBirth: z.string(),
  gender: z.string(),
  maritalStatus: z.string(),
  photoUrl: z.string().trim().max(512),
  address: z.string().trim(),
  permanentAddress: z.string().trim(),
  city: z.string().trim(),
  country: z.string().trim(),
  emergencyContactName: z.string().trim(),
  emergencyContactRelationship: z.string().trim(),
  emergencyContactPhone: z.string().trim(),
  emergencyContactEmail: optionalEmail,
})

export const employmentStepSchema = z.object({
  employeeCode: z.string().trim().max(40),
  departmentId: z.string().min(1, 'Select a department'),
  designationId: z.string().min(1, 'Select a designation'),
  jobTitle: z.string().trim().max(160),
  employmentType: z.string().min(1),
  status: z.string().min(1),
  dateOfJoining: z.string().min(1, 'Joining date is required'),
  workMode: z.string().min(1),
  workLocation: z.string().trim(),
  officeLocation: z.string().trim(),
  managerId: z.string(),
  probationPeriodMonths: z
    .string()
    .refine((value) => value === '' || (Number(value) >= 0 && Number(value) <= 24), {
      message: 'Probation must be between 0 and 24 months',
    }),
  confirmationDate: z.string(),
  noticePeriodDays: z
    .string()
    .refine((value) => value === '' || (Number(value) >= 0 && Number(value) <= 365), {
      message: 'Notice period must be between 0 and 365 days',
    }),
  weeklyWorkingDays: z
    .string()
    .refine((value) => value === '' || (Number(value) >= 1 && Number(value) <= 7), {
      message: 'Working days must be between 1 and 7',
    }),
  attendancePolicyId: z.string(),
  leavePolicyId: z.string(),
  createLogin: z.boolean(),
  temporaryPassword: z.string(),
})

export const createEmployeeSchema = personalStepSchema.merge(employmentStepSchema).refine(
  (values) => !values.createLogin || values.temporaryPassword.trim().length >= 8,
  {
    message: 'Temporary password must be at least 8 characters',
    path: ['temporaryPassword'],
  }
)

export type ValidationErrors = Record<string, string>

export function validateStep<T extends z.ZodTypeAny>(
  schema: T,
  values: unknown
): { success: true; data: z.infer<T> } | { success: false; errors: ValidationErrors } {
  const result = schema.safeParse(values)

  if (result.success) {
    return { success: true, data: result.data }
  }

  const errors: ValidationErrors = {}
  for (const issue of result.error.issues) {
    const key = issue.path[0]
    if (typeof key === 'string' && !errors[key]) {
      errors[key] = issue.message
    }
  }

  return { success: false, errors }
}
