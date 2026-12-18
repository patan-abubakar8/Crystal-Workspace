import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { queryKeys } from '@/core/api/queryClient'
import { employeeApi } from '../api/employee.api'
import type { BulkEmployeeAction, EmployeeListParams } from '../api/employee.types'

export function useEmployeeList(params: EmployeeListParams) {
  return useQuery({
    queryKey: queryKeys.employees.list(params),
    queryFn: () => employeeApi.list(params),
    placeholderData: (previous) => previous,
  })
}

export function useEmployeeDetail(id?: string | null) {
  return useQuery({
    queryKey: queryKeys.employees.detail(id ?? ''),
    queryFn: () => employeeApi.detail(id!),
    enabled: Boolean(id),
  })
}

export function useEmployeeDashboard() {
  return useQuery({
    queryKey: queryKeys.employees.dashboard,
    queryFn: employeeApi.dashboard,
  })
}

export function useEmployeeDirectoryOptions(enabled = true) {
  return useQuery({
    queryKey: queryKeys.employees.options,
    queryFn: () => employeeApi.list({ page: 1, pageSize: 200, sortBy: 'name' }),
    enabled,
    staleTime: 1000 * 60 * 10,
  })
}

export function useDepartments(enabled = true) {
  return useQuery({
    queryKey: queryKeys.departments.all,
    queryFn: employeeApi.departments,
    enabled,
    staleTime: 1000 * 60 * 10,
  })
}

export function useDesignations(enabled = true) {
  return useQuery({
    queryKey: queryKeys.employees.designations,
    queryFn: employeeApi.designations,
    enabled,
    staleTime: 1000 * 60 * 10,
  })
}

export function useEmployeeWorkspace(id?: string | null) {
  return useQuery({
    queryKey: queryKeys.employees.workspace(id ?? ''),
    queryFn: () => employeeApi.workspace(id!),
    enabled: Boolean(id),
    retry: false,
  })
}

export function useAttendanceTab(id: string, enabled: boolean) {
  return useQuery({
    queryKey: queryKeys.employees.tab(id, 'attendance'),
    queryFn: () => employeeApi.attendance(id),
    enabled,
  })
}

export function useLeavesTab(id: string, enabled: boolean) {
  return useQuery({
    queryKey: queryKeys.employees.tab(id, 'leaves'),
    queryFn: () => employeeApi.leaves(id),
    enabled,
  })
}

export function useProjectsTab(id: string, enabled: boolean) {
  return useQuery({
    queryKey: queryKeys.employees.tab(id, 'projects'),
    queryFn: () => employeeApi.projects(id),
    enabled,
  })
}

export function useTasksTab(id: string, enabled: boolean) {
  return useQuery({
    queryKey: queryKeys.employees.tab(id, 'tasks'),
    queryFn: () => employeeApi.tasks(id),
    enabled,
  })
}

export function useTimeLogsTab(id: string, enabled: boolean) {
  return useQuery({
    queryKey: queryKeys.employees.tab(id, 'time-logs'),
    queryFn: () => employeeApi.timeLogs(id),
    enabled,
  })
}

export function useAssetsTab(id: string, enabled: boolean) {
  return useQuery({
    queryKey: queryKeys.employees.tab(id, 'assets'),
    queryFn: () => employeeApi.assets(id),
    enabled,
  })
}

export function useCompensationTab(id: string, enabled: boolean) {
  return useQuery({
    queryKey: queryKeys.employees.tab(id, 'compensation'),
    queryFn: () => employeeApi.compensation(id),
    enabled,
  })
}

export function useChecklistsTab(id: string, enabled: boolean) {
  return useQuery({
    queryKey: queryKeys.employees.tab(id, 'checklists'),
    queryFn: () => employeeApi.checklists(id),
    enabled,
  })
}

export function useHistoryTab(id: string, enabled: boolean) {
  return useQuery({
    queryKey: queryKeys.employees.history(id),
    queryFn: () => employeeApi.history(id),
    enabled,
  })
}

export function useEmployeeDrafts(enabled = true) {
  return useQuery({
    queryKey: queryKeys.employees.drafts,
    queryFn: employeeApi.drafts,
    enabled,
  })
}

export function useEmployeeDraft(id?: string | null) {
  return useQuery({
    queryKey: queryKeys.employees.draft(id ?? ''),
    queryFn: () => employeeApi.draft(id!),
    enabled: Boolean(id),
    retry: false,
  })
}

function useInvalidateEmployees() {
  const queryClient = useQueryClient()
  return () => {
    queryClient.invalidateQueries({ queryKey: queryKeys.employees.all })
    queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.stats })
  }
}

export function useNextEmployeeCode(enabled = true) {
  return useQuery({
    queryKey: queryKeys.employees.nextCode,
    queryFn: employeeApi.nextCode,
    enabled,
    staleTime: 0,
  })
}

export function useCreateEmployee() {
  const invalidate = useInvalidateEmployees()
  return useMutation({
    mutationFn: (payload: unknown) => employeeApi.create(payload),
    onSuccess: invalidate,
  })
}

export function useUpdateEmployee(id: string) {
  const invalidate = useInvalidateEmployees()
  return useMutation({
    mutationFn: (payload: unknown) => employeeApi.update(id, payload),
    onSuccess: invalidate,
  })
}

export function useChangeEmployeeStatus() {
  const invalidate = useInvalidateEmployees()
  return useMutation({
    mutationFn: ({
      id,
      status,
      exitDate,
      reason,
    }: {
      id: string
      status: string
      exitDate?: string | null
      reason?: string | null
    }) => employeeApi.changeStatus(id, { status, exitDate, reason }),
    onSuccess: invalidate,
  })
}

export function useArchiveEmployee() {
  const invalidate = useInvalidateEmployees()
  return useMutation({
    mutationFn: ({ id, reason }: { id: string; reason?: string }) =>
      employeeApi.archive(id, reason),
    onSuccess: invalidate,
  })
}

export function useRestoreEmployee() {
  const invalidate = useInvalidateEmployees()
  return useMutation({
    mutationFn: (id: string) => employeeApi.restore(id),
    onSuccess: invalidate,
  })
}

export function useBulkEmployeeAction() {
  const invalidate = useInvalidateEmployees()
  return useMutation({
    mutationFn: ({ ids, action }: { ids: string[]; action: BulkEmployeeAction }) =>
      employeeApi.bulk(ids, action),
    onSuccess: invalidate,
  })
}

export function useImportEmployees() {
  const invalidate = useInvalidateEmployees()
  return useMutation({
    mutationFn: (employees: unknown[]) => employeeApi.importEmployees(employees),
    onSuccess: invalidate,
  })
}

export function useSaveDraft() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ draftId, step, dataJson }: { draftId?: string; step: number; dataJson: string }) =>
      draftId
        ? employeeApi.updateDraft(draftId, step, dataJson)
        : employeeApi.createDraft(step, dataJson),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: queryKeys.employees.drafts })
    },
  })
}

export function useDeleteDraft() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (id: string) => employeeApi.deleteDraft(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: queryKeys.employees.drafts })
    },
  })
}
