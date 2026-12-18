import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { queryKeys } from '@/core/api/queryClient'
import { departmentApi } from '../api/department.api'
import type { DepartmentListParams } from '../api/department.types'

function useInvalidateDepartments() {
  const queryClient = useQueryClient()

  return () => {
    queryClient.invalidateQueries({ queryKey: queryKeys.departments.all })
    queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.stats })
  }
}

export function useDepartmentList(params: DepartmentListParams) {
  return useQuery({
    queryKey: queryKeys.departments.list(params),
    queryFn: () => departmentApi.list(params),
    placeholderData: (previous) => previous,
  })
}

export function useDepartmentDashboard() {
  return useQuery({
    queryKey: queryKeys.departments.dashboard,
    queryFn: departmentApi.dashboard,
  })
}

export function useDepartmentTeams(departmentId?: string | null, includeArchived = true) {
  return useQuery({
    queryKey: queryKeys.departments.teams(departmentId ?? ''),
    queryFn: () =>
      departmentApi.teams({
        page: 1,
        pageSize: 100,
        departmentId: departmentId!,
        includeArchived,
        sortBy: 'name',
      }),
    enabled: Boolean(departmentId),
  })
}

export function useTeamDetail(id?: string | null, enabled = true) {
  return useQuery({
    queryKey: queryKeys.teams.detail(id ?? ''),
    queryFn: () => departmentApi.team(id!),
    enabled: Boolean(id) && enabled,
  })
}

function useInvalidateTeams() {
  const queryClient = useQueryClient()

  return () => {
    queryClient.invalidateQueries({ queryKey: queryKeys.teams.all })
    queryClient.invalidateQueries({ queryKey: queryKeys.departments.all })
  }
}

export function useCreateTeam() {
  const invalidate = useInvalidateTeams()
  return useMutation({
    mutationFn: (payload: unknown) => departmentApi.createTeam(payload),
    onSuccess: invalidate,
  })
}

export function useUpdateTeam(id: string) {
  const invalidate = useInvalidateTeams()
  return useMutation({
    mutationFn: (payload: unknown) => departmentApi.updateTeam(id, payload),
    onSuccess: invalidate,
  })
}

export function useArchiveTeam() {
  const invalidate = useInvalidateTeams()
  return useMutation({
    mutationFn: ({ id, reason }: { id: string; reason?: string }) =>
      departmentApi.archiveTeam(id, reason),
    onSuccess: invalidate,
  })
}

export function useRestoreTeam() {
  const invalidate = useInvalidateTeams()
  return useMutation({
    mutationFn: (id: string) => departmentApi.restoreTeam(id),
    onSuccess: invalidate,
  })
}

export function useAddTeamMembers() {
  const invalidate = useInvalidateTeams()
  return useMutation({
    mutationFn: ({
      id,
      employeeIds,
      role,
      isPrimary,
      startDate,
    }: {
      id: string
      employeeIds: string[]
      role?: string
      isPrimary?: boolean
      startDate?: string | null
    }) =>
      departmentApi.addTeamMembers(id, {
        employeeIds,
        role: role ?? null,
        isPrimary: isPrimary ?? null,
        startDate: startDate ?? null,
      }),
    onSuccess: invalidate,
  })
}

export function useRemoveTeamMember() {
  const invalidate = useInvalidateTeams()
  return useMutation({
    mutationFn: ({ id, employeeId }: { id: string; employeeId: string }) =>
      departmentApi.removeTeamMember(id, employeeId),
    onSuccess: invalidate,
  })
}

export function useDepartmentDetail(id?: string | null) {
  return useQuery({
    queryKey: queryKeys.departments.detail(id ?? ''),
    queryFn: () => departmentApi.detail(id!),
    enabled: Boolean(id),
  })
}

export function useDepartmentChildren(id?: string | null) {
  return useQuery({
    queryKey: queryKeys.departments.children(id ?? ''),
    queryFn: () => departmentApi.children(id!),
    enabled: Boolean(id),
  })
}

export function useDepartmentEmployees(
  id: string | undefined,
  params: { page: number; pageSize: number; search?: string; sortBy?: string; descending?: boolean },
  enabled = true
) {
  return useQuery({
    queryKey: queryKeys.departments.employees(id ?? '', params),
    queryFn: () => departmentApi.employees(id!, params),
    enabled: Boolean(id) && enabled,
    placeholderData: (previous) => previous,
  })
}

export function useDepartmentActivity(id?: string | null, enabled = true) {
  return useQuery({
    queryKey: queryKeys.departments.activity(id ?? ''),
    queryFn: () => departmentApi.activity(id!),
    enabled: Boolean(id) && enabled,
  })
}

export function useDepartmentTransfers(departmentId?: string) {
  return useQuery({
    queryKey: queryKeys.departments.transfers(departmentId),
    queryFn: () => departmentApi.transfers(departmentId),
  })
}

export function useNextDepartmentCode(enabled = true) {
  return useQuery({
    queryKey: queryKeys.departments.nextCode,
    queryFn: departmentApi.nextCode,
    enabled,
    staleTime: 0,
  })
}

export function useCreateDepartment() {
  const invalidate = useInvalidateDepartments()
  return useMutation({
    mutationFn: (payload: unknown) => departmentApi.create(payload),
    onSuccess: invalidate,
  })
}

export function useUpdateDepartment(id: string) {
  const invalidate = useInvalidateDepartments()
  return useMutation({
    mutationFn: (payload: unknown) => departmentApi.update(id, payload),
    onSuccess: invalidate,
  })
}

export function useChangeDepartmentStatus() {
  const invalidate = useInvalidateDepartments()
  return useMutation({
    mutationFn: ({ id, status, reason }: { id: string; status: string; reason?: string | null }) =>
      departmentApi.changeStatus(id, { status, reason }),
    onSuccess: invalidate,
  })
}

export function useArchiveDepartment() {
  const invalidate = useInvalidateDepartments()
  return useMutation({
    mutationFn: ({ id, reason }: { id: string; reason?: string }) =>
      departmentApi.archive(id, reason),
    onSuccess: invalidate,
  })
}

export function useRestoreDepartment() {
  const invalidate = useInvalidateDepartments()
  return useMutation({
    mutationFn: (id: string) => departmentApi.restore(id),
    onSuccess: invalidate,
  })
}

export function useDeleteDepartment() {
  const invalidate = useInvalidateDepartments()
  return useMutation({
    mutationFn: (id: string) => departmentApi.remove(id),
    onSuccess: invalidate,
  })
}

export function useAssignDepartmentEmployees() {
  const invalidate = useInvalidateDepartments()
  return useMutation({
    mutationFn: ({
      id,
      employeeIds,
      managerEmployeeId,
      effectiveDate,
      reason,
    }: {
      id: string
      employeeIds: string[]
      managerEmployeeId?: string | null
      effectiveDate?: string | null
      reason?: string | null
    }) =>
      departmentApi.assignEmployees(id, {
        employeeIds,
        managerEmployeeId,
        effectiveDate,
        reason,
      }),
    onSuccess: invalidate,
  })
}
