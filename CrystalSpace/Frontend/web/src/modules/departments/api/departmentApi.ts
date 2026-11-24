import { apiClient } from '../../../core/api/client';

export interface CreateDepartmentPayload {
  name: string;
  code: string;
  description?: string;
  parent_department_id?: number | null;
}

export interface UpdateDepartmentPayload {
  name?: string;
  code?: string;
  description?: string;
  parent_department_id?: number | null;
}

export interface DepartmentHierarchy {
  id: number;
  name: string;
  code: string;
  description?: string;
  manager_id?: number | null;
  unit_type: 'department' | 'team' | 'sub-team';
  parent_department_id?: number | null;
  status: 'active' | 'archived';
  created_at: string;
  updated_at: string;
  parent?: DepartmentHierarchy | null;
  children?: DepartmentHierarchy[];
  department_head?: {
    employee_id: number;
    name: string;
    email: string;
  } | null;
  team_count?: number;
  employee_count?: number;
}

export interface ListDepartmentsResponse {
  departments: DepartmentHierarchy[];
  total: number;
}

export const departmentApi = {
  list: async (): Promise<DepartmentHierarchy[]> => {
    return apiClient.get<DepartmentHierarchy[]>('/departments');
  },

  getByID: async (id: number): Promise<DepartmentHierarchy> => {
    return apiClient.get<DepartmentHierarchy>(`/departments/${id}`);
  },

  create: async (payload: CreateDepartmentPayload): Promise<DepartmentHierarchy> => {
    return apiClient.post<DepartmentHierarchy>('/departments', payload);
  },

  update: async (id: number, payload: UpdateDepartmentPayload): Promise<DepartmentHierarchy> => {
    return apiClient.put<DepartmentHierarchy>(`/departments/${id}`, payload);
  },

  delete: async (id: number): Promise<void> => {
    return apiClient.delete<void>(`/departments/${id}`);
  },
};