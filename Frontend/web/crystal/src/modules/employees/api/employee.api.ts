import { apiClient } from '@/core/api/client'
import type {
  BulkEmployeeAction,
  BulkEmployeeResult,
  EmergencyContact,
  EmployeeAsset,
  EmployeeAttendanceTab,
  EmployeeChecklist,
  EmployeeCompensation,
  EmployeeDashboard,
  EmployeeDepartment,
  EmployeeDesignation,
  EmployeeDetail,
  EmployeeDetailsResponse,
  EmployeeDirectoryItem,
  EmployeeDocument,
  EmployeeDraft,
  EmployeeHistoryEntry,
  EmployeeLeaveTab,
  EmployeeListParams,
  EmployeeProject,
  EmployeeTask,
  EmployeeTimeLog,
  EmployeeWorkspace,
  ImportEmployeesResult,
  PagedResult,
  SalaryRevisionInput,
} from './employee.types'

function toQueryString(params: Record<string, unknown>): string {
  const query = new URLSearchParams()

  Object.entries(params).forEach(([key, value]) => {
    if (value === undefined || value === null || value === '') return
    query.set(key, String(value))
  })

  return query.toString()
}

export const employeeApi = {
  list: (params: EmployeeListParams) =>
    apiClient.get<PagedResult<EmployeeDirectoryItem>>(`/employees?${toQueryString(params)}`),

  dashboard: () => apiClient.get<EmployeeDashboard>('/employees/dashboard'),

  detail: (id: string) => apiClient.get<EmployeeDetailsResponse>(`/employees/${id}`),

  me: () => apiClient.get<EmployeeDetailsResponse>('/employees/me'),

  nextCode: () => apiClient.get<{ employeeCode: string }>('/employees/next-code'),

  checkDuplicate: (email: string, phoneNumber?: string, excludeId?: string) =>
    apiClient.get<{ hasDuplicate: boolean; employeeId?: string | null; fullName?: string | null; matchedField?: string | null }>(
      `/employees/check-duplicate?${toQueryString({ email, phoneNumber, excludeId })}`
    ),

  create: (payload: unknown) => apiClient.post<EmployeeDetail>('/employees', payload),

  update: (id: string, payload: unknown) => apiClient.put<EmployeeDetail>(`/employees/${id}`, payload),

  changeStatus: (id: string, body: { status: string; exitDate?: string | null; reason?: string | null }) =>
    apiClient.patch<EmployeeDetail>(`/employees/${id}/status`, body),

  archive: (id: string, reason?: string) =>
    apiClient.post<EmployeeDetail>(`/employees/${id}/archive`, { reason: reason ?? null }),

  restore: (id: string) => apiClient.post<EmployeeDetail>(`/employees/${id}/restore`),

  bulk: (employeeIds: string[], action: BulkEmployeeAction) =>
    apiClient.post<BulkEmployeeResult>('/employees/bulk', { employeeIds, action }),

  importEmployees: (employees: unknown[]) =>
    apiClient.post<ImportEmployeesResult>('/employees/import', { employees }),

  exportCsv: () => apiClient.getBlob('/employees/export'),

  departments: () => apiClient.get<EmployeeDepartment[]>('/organization/departments'),

  designations: () => apiClient.get<EmployeeDesignation[]>('/organization/designations'),

  workspace: (id: string) => apiClient.get<EmployeeWorkspace>(`/employees/${id}/workspace`),

  attendance: (id: string, from?: string, to?: string) =>
    apiClient.get<EmployeeAttendanceTab>(
      `/employees/${id}/attendance?${toQueryString({ from, to })}`
    ),

  leaves: (id: string, year?: number) =>
    apiClient.get<EmployeeLeaveTab>(`/employees/${id}/leaves?${toQueryString({ year })}`),

  projects: (id: string) => apiClient.get<EmployeeProject[]>(`/employees/${id}/projects`),

  tasks: (id: string) => apiClient.get<EmployeeTask[]>(`/employees/${id}/tasks`),

  timeLogs: (id: string, from?: string, to?: string) =>
    apiClient.get<EmployeeTimeLog[]>(
      `/employees/${id}/time-logs?${toQueryString({ from, to })}`
    ),

  assets: (id: string) => apiClient.get<EmployeeAsset[]>(`/employees/${id}/assets`),

  compensation: (id: string) =>
    apiClient.get<EmployeeCompensation>(`/employees/${id}/compensation`),

  history: (id: string) => apiClient.get<EmployeeHistoryEntry[]>(`/employees/${id}/history`),

  addDocument: (
    id: string,
    body: {
      type: string
      title: string
      fileName: string
      fileUrl: string
      issuedAt?: string | null
      expiresAt?: string | null
      notes?: string | null
    }
  ) => apiClient.post<EmployeeDocument>(`/employees/${id}/documents`, body),

  /** Uploads a real file; the API stores the binary and serves it again through an authorised endpoint. */
  uploadDocument: (id: string, formData: FormData) =>
    apiClient.postForm<EmployeeDocument>(`/employees/${id}/documents/upload`, formData),

  downloadDocument: (documentId: string) =>
    apiClient.getBlob(`/employees/documents/${documentId}/download`),

  checklists: (id: string) => apiClient.get<EmployeeChecklist[]>(`/employees/${id}/checklists`),

  startChecklist: (
    id: string,
    body: {
      kind: string
      startDate?: string | null
      dueDate?: string | null
      templateName?: string | null
      notes?: string | null
    }
  ) => apiClient.post<EmployeeChecklist>(`/employees/${id}/checklists`, body),

  updateChecklistTask: (
    checklistId: string,
    taskId: string,
    body: {
      title?: string | null
      description?: string | null
      category?: string | null
      owner?: string | null
      status?: string | null
      dueDate?: string | null
      isRequired?: boolean | null
      notes?: string | null
    }
  ) =>
    apiClient.patch<EmployeeChecklist>(
      `/employees/checklists/${checklistId}/tasks/${taskId}`,
      body
    ),

  addChecklistTask: (
    checklistId: string,
    body: {
      title: string
      description?: string | null
      category: string
      owner: string
      dueDate?: string | null
      isRequired: boolean
      notes?: string | null
    }
  ) => apiClient.post<EmployeeChecklist>(`/employees/checklists/${checklistId}/tasks`, body),

  removeChecklistTask: (checklistId: string, taskId: string) =>
    apiClient.delete<EmployeeChecklist>(`/employees/checklists/${checklistId}/tasks/${taskId}`),

  deleteChecklist: (checklistId: string) =>
    apiClient.delete<{ message: string }>(`/employees/checklists/${checklistId}`),

  createCompensationRevision: (id: string, body: SalaryRevisionInput) =>
    apiClient.post<unknown>(`/employees/${id}/compensation`, body),

  updateCompensationRevision: (id: string, revisionId: string, body: SalaryRevisionInput) =>
    apiClient.put<unknown>(`/employees/${id}/compensation/${revisionId}`, body),

  deleteCompensationRevision: (id: string, revisionId: string) =>
    apiClient.delete<{ message: string }>(`/employees/${id}/compensation/${revisionId}`),

  verifyDocument: (documentId: string, isVerified: boolean) =>
    apiClient.post<EmployeeDocument>(`/employees/documents/${documentId}/verify`, { isVerified }),

  deleteDocument: (documentId: string) =>
    apiClient.delete<{ message: string }>(`/employees/documents/${documentId}`),

  upsertEmergencyContact: (id: string, body: Omit<EmergencyContact, 'id'>) =>
    apiClient.put<EmergencyContact>(`/employees/${id}/emergency-contact`, body),

  drafts: () => apiClient.get<PagedResult<EmployeeDraft>>('/employees/drafts?page=1&pageSize=20'),

  createDraft: (currentStep: number, dataJson: string) =>
    apiClient.post<EmployeeDraft>('/employees/drafts', { currentStep, dataJson }),

  updateDraft: (id: string, currentStep: number, dataJson: string) =>
    apiClient.put<EmployeeDraft>(`/employees/drafts/${id}`, { currentStep, dataJson }),

  draft: (id: string) => apiClient.get<EmployeeDraft>(`/employees/drafts/${id}`),

  deleteDraft: (id: string) => apiClient.delete<{ message: string }>(`/employees/drafts/${id}`),
}
