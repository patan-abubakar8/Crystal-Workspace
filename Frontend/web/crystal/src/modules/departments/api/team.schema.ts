import { z } from 'zod'

export const teamFormSchema = z.object({
  name: z.string().trim().min(1, 'Team name is required').max(160),
  code: z.string().trim().max(40),
  description: z.string().trim().max(1000),
  category: z.string().trim().max(80),
  status: z.string(),
  leaderEmployeeId: z.string(),
  assistantLeaderEmployeeId: z.string(),
  location: z.string().trim().max(160),
  workMode: z.string(),
})

export type TeamFormValues = z.infer<typeof teamFormSchema>

export const emptyTeamForm = (): TeamFormValues => ({
  name: '',
  code: '',
  description: '',
  category: '',
  status: 'Active',
  leaderEmployeeId: '',
  assistantLeaderEmployeeId: '',
  location: '',
  workMode: '',
})

export const TEAM_ROLES = [
  'Team Leader',
  'Assistant Team Leader',
  'Senior Member',
  'Member',
  'Coordinator',
] as const

export const TEAM_WORK_MODES = ['', 'Office', 'Remote', 'Hybrid', 'Field'] as const

export function toTeamPayload(values: TeamFormValues, departmentId: string) {
  const clean = (value: string) => (value.trim() === '' ? null : value.trim())
  const id = (value: string) => (value === '' ? null : value)

  return {
    name: values.name.trim(),
    code: clean(values.code),
    description: clean(values.description),
    category: clean(values.category),
    departmentId,
    leaderEmployeeId: id(values.leaderEmployeeId),
    assistantLeaderEmployeeId: id(values.assistantLeaderEmployeeId),
    status: values.status || null,
    location: clean(values.location),
    workMode: clean(values.workMode),
  }
}
