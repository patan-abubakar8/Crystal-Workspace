import { apiClient } from '@/core/api/client'
import type { EmployeeDirectoryItem } from '@/modules/employees'
import type {
  DepartmentActivity,
  DepartmentDashboard,
  DepartmentAssignmentResult,
  DepartmentDetail,
  DepartmentListItem,
  DepartmentListParams,
  DepartmentTransfer,
  PagedResult,
  TeamDetail,
  TeamListItem,
  TeamListParams,
  TeamMemberResult,
} from './department.types'

function toQueryString(params: Record<string, unknown>): string {
  const query = new URLSearchParams()

  Object.entries(params).forEach(([key, value]) => {
    if (value === undefined || value === null || value === '') return
    query.set(key, String(value))
  })

  return query.toString()
}

export const departmentApi = {
  list: (params: DepartmentListParams) =>
    apiClient.get<PagedResult<DepartmentListItem>>(`/departments?${toQueryString(params)}`),

  dashboard: () => apiClient.get<DepartmentDashboard>('/departments/dashboard'),

  detail: (id: string) => apiClient.get<DepartmentDetail>(`/departments/${id}`),

  children: (id: string) => apiClient.get<DepartmentListItem[]>(`/departments/${id}/children`),

  employees: (id: string, params: { page?: number; pageSize?: number; search?: string; sortBy?: string; descending?: boolean }) =>
    apiClient.get<PagedResult<EmployeeDirectoryItem>>(
      `/departments/${id}/employees?${toQueryString(params)}`
    ),

  activity: (id: string) => apiClient.get<DepartmentActivity[]>(`/departments/${id}/activity`),

  transfers: (departmentId?: string) =>
    apiClient.get<DepartmentTransfer[]>(
      `/departments/transfers?${toQueryString({ departmentId })}`
    ),

  nextCode: () => apiClient.get<{ code: string }>('/departments/next-code'),

  exportCsv: (params: DepartmentListParams) =>
    apiClient.getBlob(`/departments/export?${toQueryString(params)}`),

  create: (payload: unknown) => apiClient.post<DepartmentDetail>('/departments', payload),

  update: (id: string, payload: unknown) =>
    apiClient.put<DepartmentDetail>(`/departments/${id}`, payload),

  changeStatus: (id: string, body: { status: string; reason?: string | null }) =>
    apiClient.patch<DepartmentDetail>(`/departments/${id}/status`, body),

  assignLeadership: (
    id: string,
    body: {
      managerEmployeeId?: string | null
      assistantManagerEmployeeId?: string | null
      administratorEmployeeId?: string | null
      reportingManagerEmployeeId?: string | null
    }
  ) => apiClient.patch<DepartmentDetail>(`/departments/${id}/leadership`, body),

  archive: (id: string, reason?: string) =>
    apiClient.post<DepartmentDetail>(`/departments/${id}/archive`, { reason: reason ?? null }),

  restore: (id: string) => apiClient.post<DepartmentDetail>(`/departments/${id}/restore`),

  assignEmployees: (
    id: string,
    body: {
      employeeIds: string[]
      teamId?: string | null
      managerEmployeeId?: string | null
      effectiveDate?: string | null
      reason?: string | null
    }
  ) => apiClient.post<DepartmentAssignmentResult>(`/departments/${id}/employees`, body),

  remove: (id: string) => apiClient.delete<{ message: string }>(`/departments/${id}`),

  // ---------------------------------------------------------------- teams

  teams: (params: TeamListParams) =>
    apiClient.get<PagedResult<TeamListItem>>(`/teams?${toQueryString(params)}`),

  team: (id: string) => apiClient.get<TeamDetail>(`/teams/${id}`),

  createTeam: (payload: unknown) => apiClient.post<TeamDetail>('/teams', payload),

  updateTeam: (id: string, payload: unknown) => apiClient.put<TeamDetail>(`/teams/${id}`, payload),

  changeTeamStatus: (id: string, body: { status: string; reason?: string | null }) =>
    apiClient.patch<TeamDetail>(`/teams/${id}/status`, body),

  assignTeamLeadership: (
    id: string,
    body: { leaderEmployeeId?: string | null; assistantLeaderEmployeeId?: string | null }
  ) => apiClient.patch<TeamDetail>(`/teams/${id}/leadership`, body),

  archiveTeam: (id: string, reason?: string) =>
    apiClient.post<TeamDetail>(`/teams/${id}/archive`, { reason: reason ?? null }),

  restoreTeam: (id: string) => apiClient.post<TeamDetail>(`/teams/${id}/restore`),

  addTeamMembers: (
    id: string,
    body: {
      employeeIds: string[]
      role?: string | null
      isPrimary?: boolean | null
      startDate?: string | null
    }
  ) => apiClient.post<TeamMemberResult>(`/teams/${id}/members`, body),

  removeTeamMember: (id: string, employeeId: string) =>
    apiClient.delete<TeamMemberResult>(`/teams/${id}/members/${employeeId}`),
}
