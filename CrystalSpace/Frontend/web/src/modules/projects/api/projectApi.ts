import { apiClient } from '../../../core/api/client';

export type ProjectStatus = 'Draft' | 'Planning' | 'Active' | 'OnHold' | 'Completed' | 'Cancelled' | 'Archived';
export type TaskStatus = 'Backlog' | 'Todo' | 'InProgress' | 'Review' | 'Done';

export interface Project {
  id: number;
  name: string;
  project_code?: string;
  client_name?: string;
  description?: string;
  priority?: string;
  project_type?: string;
  start_date: string;
  end_date?: string | null;
  status: ProjectStatus;
  total_budgeted_hours: number;
  billable_hours_budget?: number;
  non_billable_allowance?: number;
  created_at: string;
}

export interface ProjectTask {
  id: number;
  project_id: number;
  title: string;
  description?: string;
  status: TaskStatus;
  priority: string;
  estimated_hours: number;
  actual_hours: number;
  assigned_to_employee_id?: number | null;
  assignee_name?: string;
  due_date?: string | null;
}

export interface ProjectMember {
  id: number;
  project_id: number;
  employee_id: number;
  employee_name?: string;
  employee_email?: string;
  project_role: string;
  allocated_hours: number;
  allocation_start: string;
  allocation_end?: string | null;
}

export interface ProjectBudgetAdjustment {
  id: number;
  project_id: number;
  request_title: string;
  description?: string;
  requester_employee_id: number;
  requester_name?: string;
  requested_at: string;
  client_requirement_change: boolean;
  additional_estimated_hours: number;
  impact_summary?: string;
  budget_impact_hours: number;
  approval_status: string;
  approval_comments?: string;
}

export interface ProjectDashboardSummary {
  project?: Project;
  total_allocated_hours: number;
  approved_consumed_hours: number;
  remaining_budget_hours: number;
  budget_utilization: number;
  pending_approvals: number;
  open_tasks: number;
  open_bugs: number;
  outstanding_changes: number;
}

export interface CreateProjectPayload {
  name: string;
  project_code: string;
  client_name?: string;
  description?: string;
  priority?: string;
  project_type?: string;
  organizational_unit_id?: number;
  project_manager_employee_id: number;
  start_date: string;
  end_date?: string;
  total_budgeted_hours: number;
}

export interface CreateProjectTaskPayload {
  project_id: number;
  title: string;
  priority: string;
  estimated_hours: number;
  due_date?: string;
}

export interface CreateProjectMemberPayload {
  employee_id: number;
  project_role: string;
  allocated_hours: number;
  allocation_start: string;
}

export interface CreateBudgetAdjustmentPayload {
  request_title: string;
  description?: string;
  requester_employee_id: number;
  client_requirement_change: boolean;
  additional_estimated_hours: number;
  impact_summary?: string;
  budget_impact_hours: number;
}

export const projectApi = {
  list: () => apiClient.get<Project[]>('/projects'),
  getDashboard: (id: number) => apiClient.get<ProjectDashboardSummary>(`/projects/${id}/dashboard`),
  listTasks: (id: number) => apiClient.get<ProjectTask[]>(`/projects/${id}/tasks`),
  listMembers: (id: number) => apiClient.get<ProjectMember[]>(`/projects/${id}/members`),
  listBudgetAdjustments: (id: number) =>
    apiClient.get<ProjectBudgetAdjustment[]>(`/projects/${id}/budget-adjustments`),
  create: (payload: CreateProjectPayload) => apiClient.post<Project>('/projects', payload),
  createTask: (id: number, payload: CreateProjectTaskPayload) =>
    apiClient.post<ProjectTask>(`/projects/${id}/tasks`, payload),
  updateTaskStatus: (taskId: number, status: TaskStatus) =>
    apiClient.patch<void>(`/projects/tasks/${taskId}/status`, { status }),
  addMember: (id: number, payload: CreateProjectMemberPayload) =>
    apiClient.post<ProjectMember>(`/projects/${id}/members`, payload),
  createBudgetAdjustment: (id: number, payload: CreateBudgetAdjustmentPayload) =>
    apiClient.post<ProjectBudgetAdjustment>(`/projects/${id}/budget-adjustments`, payload),
};
