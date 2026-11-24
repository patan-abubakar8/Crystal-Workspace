import { apiClient } from '../../../core/api/client';

export interface CreateOrgUnitPayload {
  name: string;
  code: string;
  unit_type: 'department' | 'team' | 'sub-team';
  parent_id?: number | null;
  description?: string;
}

export interface UpdateOrgUnitPayload {
  name?: string;
  code?: string;
  description?: string;
  status?: 'active' | 'archived';
}

export interface DepartmentHierarchy {
  id: number;
  department_id?: number;
  name: string;
  code: string;
  description?: string;
  unit_type: 'department' | 'team' | 'sub-team';
  parent_id?: number | null;
  parent_department_id?: number | null;
  status: 'active' | 'archived';
  manager_id?: number | null;
  created_at: string;
  updated_at: string;
  parent?: DepartmentHierarchy | null;
  children?: DepartmentHierarchy[];
  department_head?: {
    employee_id: number;
    name: string;
    email: string;
  } | null;
  leadership?: {
    leadership_type: 'department_head' | 'team_lead' | 'project_manager' | 'functional_lead';
    employee_id: number;
    effective_from: string;
    effective_to?: string | null;
  }[] | null;
  team_count?: number;
  employee_count?: number;
}

export interface ListDepartmentsResponse {
  departments: DepartmentHierarchy[];
  total: number;
}

export type DepartmentWithLeadership = DepartmentHierarchy;

export interface EmployeeOrganizationalAssignment {
  id: number;
  employee_id: number;
  employee_name: string;
  employee_email: string;
  employee_status: string;
  organizational_unit_id: number;
  unit_name: string;
  unit_type: 'department' | 'team' | 'sub-team';
  assignment_type: 'primary' | 'secondary';
  effective_from: string;
  effective_to?: string | null;
  notes?: string;
}

export const organizationalUnitsApi = {
  list: async (): Promise<DepartmentHierarchy[]> => {
    return apiClient.get<DepartmentHierarchy[]>('/organizational-units');
  },

  getByID: async (id: number): Promise<DepartmentWithLeadership> => {
    const response = await apiClient.getWithMeta<DepartmentWithLeadership>(
      `/organizational-units/${id}`
    );
    return response.data;
  },

  create: async (payload: CreateOrgUnitPayload): Promise<DepartmentHierarchy> => {
    return apiClient.post<DepartmentHierarchy>('/organizational-units', payload);
  },

  update: async (id: number, payload: UpdateOrgUnitPayload): Promise<DepartmentHierarchy> => {
    return apiClient.put<DepartmentHierarchy>(
      `/organizational-units/${id}`,
      payload
    );
  },

  archive: async (id: number): Promise<void> => {
    return apiClient.post<void>(`/organizational-units/${id}/archive`);
  },

  getChildren: async (parentId: number): Promise<DepartmentHierarchy[]> => {
    return apiClient.get<DepartmentHierarchy[]>(
      `/organizational-units/${parentId}/children`
    );
  },

  getEmployees: async (unitId: number): Promise<EmployeeOrganizationalAssignment[]> => {
    return apiClient.get<EmployeeOrganizationalAssignment[]>(
      `/organizational-units/${unitId}/employees`
    );
  },

  getHierarchy: async (): Promise<DepartmentHierarchy[]> => {
    return apiClient.get<DepartmentHierarchy[]>('/organizational-tree');
  },

  search: async (query: string): Promise<DepartmentHierarchy[]> => {
    return apiClient.get<DepartmentHierarchy[]>(
      `/organizational-units/search?query=${encodeURIComponent(query)}`
    );
  },
};

export const leadershipAssignmentsApi = {
  assignHead: async (
    organizationalUnitId: number,
    payload: { employee_id: number; notes?: string }
  ): Promise<void> => {
    return apiClient.post<void>(
      `/organizational-units/${organizationalUnitId}/leadership/head`,
      payload
    );
  },

  assignTeamLead: async (
    organizationalUnitId: number,
    payload: {
      employee_id: number;
      leadership_type: 'team_lead' | 'project_manager' | 'functional_lead';
      notes?: string;
    }
  ): Promise<void> => {
    return apiClient.post<void>(
      `/organizational-units/${organizationalUnitId}/leadership/team-lead`,
      payload
    );
  },

  getLeadership: async (
    organizationalUnitId: number
  ): Promise<Array<{
    leadership_type: string;
    employee_id: number;
    employee_name: string;
    employee_email: string;
    effective_from: string;
    notes?: string;
  }>> => {
    return apiClient.get(`/organizational-units/${organizationalUnitId}/leadership`);
  },

  removeLeadership: async (
    organizationalUnitId: number,
    leadershipType: string
  ): Promise<void> => {
    return apiClient.delete<void>(
      `/organizational-units/${organizationalUnitId}/leadership/${leadershipType}`
    );
  },
};

export const employeeAssignmentsApi = {
  assignEmployee: async (
    payload: {
      employee_id: number;
      organizational_unit_id: number;
      assignment_type: 'primary' | 'secondary';
      notes?: string;
    }
  ): Promise<void> => {
    return apiClient.post<void>('/employee-assignments', payload);
  },

  getAssignments: async (employeeId: number) => {
    return apiClient.get(`/employee-assignments?employee_id=${employeeId}`);
  },

  removeAssignment: async (assignmentId: number): Promise<void> => {
    return apiClient.delete<void>(`/employee-assignments/${assignmentId}`);
  },

  transferEmployee: async (
    employeeId: number,
    fromUnitId: number,
    toUnitId: number
  ): Promise<void> => {
    return apiClient.post<void>(
      `/employee-assignments/${employeeId}/transfer`,
      { from_organizational_unit_id: fromUnitId, to_organizational_unit_id: toUnitId }
    );
  },
};

export const reportingRelationshipsApi = {
  setReporting: async (payload: {
    employee_id: number;
    manager_id: number;
    reason?: string;
  }): Promise<void> => {
    return apiClient.post<void>('/reporting-relationships', payload);
  },

  getReporting: async (employeeId: number) => {
    return apiClient.get(
      `/reporting-relationships?employee_id=${employeeId}`
    );
  },

  getManagerReporting: async (managerId: number) => {
    return apiClient.get(
      `/reporting-relationships?manager_id=${managerId}`
    );
  },

  removeReporting: async (relationshipId: number): Promise<void> => {
    return apiClient.delete<void>(`/reporting-relationships/${relationshipId}`);
  },
};

export const organizationalHistoryApi = {
  getHistory: async (
    entityType: string,
    entityId: number
  ): Promise<any[]> => {
    return apiClient.get(
      `/organizational-history?entity_type=${entityType}&entity_id=${entityId}`
    );
  },

  getRecentHistory: async (limit = 50): Promise<any[]> => {
    const response = await apiClient.getWithMeta<any[]>(
      `/organizational-history/recent?limit=${limit}`
    );
    return response.data ?? [];
  },

  exportHistory: async (format: 'json' | 'csv' = 'json'): Promise<Blob> => {
    return apiClient.getBlob(
      `/organizational-history/export?format=${format}`
    );
  },
};