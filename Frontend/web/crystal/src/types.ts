export type UserRole = 'SuperAdmin' | 'Admin' | 'HR' | 'Manager' | 'Employee';

export interface User {
  id: string;
  tenantId?: string | null;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  roleId?: string | null;
  roleName: string;
  isPlatformAdmin: boolean;
  isActive: boolean;
  emailVerified: boolean;
  lastLoginAt?: string | null;
}

export interface AuthSession {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  user: User;
  tenant?: TenantSummary | null;
  permissions: IReadOnlyList<string>;
  employeeId?: string | null;
}

export interface TenantSummary {
  id: string;
  company_name: string;
  slug: string;
  status: string;
}

export interface ApiResponse<T = unknown> {
  success: boolean;
  data?: T;
  message?: string;
  error?: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  page_size: number;
  total_count: number;
  total_pages: number;
  has_next_page: boolean;
  has_previous_page: boolean;
}

export interface PageQuery {
  page?: number;
  page_size?: number;
  search?: string;
  sort_by?: string;
  descending?: boolean;
}

export type IReadOnlyList<T> = ReadonlyArray<T>;

export interface DashboardStats {
  total_employees: number;
  active_employees: number;
  new_hires_this_month: number;
  departments: number;
  present_today: number;
  absent_today: number;
  on_leave_today: number;
  pending_leave_requests: number;
  pending_expenses: number;
  expense_amount_this_month: number;
  pending_asset_requests: number;
  open_job_positions: number;
  applications_this_month: number;
  active_projects: number;
  open_tasks: number;
  unread_notifications: number;
}

export interface MyDashboardDto {
  pending_leave_requests: number;
  available_leave_days: number;
  pending_expenses: number;
  expense_amount: number;
  open_tasks: number;
  unread_notifications: number;
  today_status?: string | null;
  clock_in?: string | null;
  clock_out?: string | null;
}

export interface Department {
  id: string;
  name: string;
  code: string;
  description?: string | null;
  parent_department_id?: string | null;
  manager_employee_id?: string | null;
  manager_name?: string | null;
  employee_count: number;
  is_active: boolean;
}

export interface Employee {
  id: string;
  employee_code: string;
  first_name: string;
  middle_name?: string | null;
  last_name: string;
  full_name: string;
  email: string;
  personal_email?: string | null;
  phone_number: string;
  alternate_phone?: string | null;
  date_of_birth?: string | null;
  gender?: string | null;
  marital_status?: string | null;
  date_of_joining: string;
  employment_type: string;
  status: string;
  department_id: string;
  department_name?: string | null;
  designation_id: string;
  designation_title?: string | null;
  manager_id?: string | null;
  manager_name?: string | null;
  work_location?: string | null;
  office_location?: string | null;
  address?: string | null;
  city?: string | null;
  country?: string | null;
  bank_name?: string | null;
  bank_account_number?: string | null;
  tax_id?: string | null;
  onboarding_status: string;
  user_id?: string | null;
  created_at: string;
}

export interface LeaveType {
  id: string;
  name: string;
  code: string;
  is_paid: boolean;
  requires_approval: boolean;
  max_days_per_request?: number | null;
  carry_forward: boolean;
  color: string;
  is_active: boolean;
}

export interface LeaveRequest {
  id: string;
  employee_id: string;
  employee_name?: string | null;
  leave_type_id: string;
  leave_type_name?: string | null;
  start_date: string;
  end_date: string;
  total_days: number;
  reason: string;
  status: 'Pending' | 'Approved' | 'Rejected';
  applied_at: string;
  reviewed_at?: string | null;
  reviewed_by_id?: string | null;
  rejection_reason?: string | null;
}

export interface LeaveBalance {
  id: string;
  employee_id: string;
  employee_name: string;
  leave_type_id: string;
  leave_type_name: string;
  year: number;
  entitled_days: number;
  used_days: number;
  carried_forward_days: number;
  adjusted_days: number;
  available_days: number;
}

export interface AttendanceRecord {
  id: string;
  employee_id: string;
  employee_name?: string | null;
  employee_code?: string | null;
  department_name?: string | null;
  date: string;
  clock_in?: string | null;
  clock_out?: string | null;
  total_minutes: number;
  status: string;
  work_mode: string;
  notes?: string | null;
  created_at: string;
  updated_at: string;
}

export interface Project {
  id: string;
  name: string;
  code: string;
  client_name?: string | null;
  customer_id?: string | null;
  description?: string | null;
  priority: string;
  project_type: string;
  start_date: string;
  end_date?: string | null;
  status: string;
  budgeted_hours: number;
  billable_hours_budget: number;
  budget_amount?: number | null;
  hourly_rate?: number | null;
  manager_employee_id?: string | null;
  manager_name?: string | null;
  member_count: number;
  task_count: number;
  completed_task_count: number;
}

export interface TaskItem {
  id: string;
  project_id: string;
  project_name: string;
  parent_task_id?: string | null;
  title: string;
  description?: string | null;
  status: string;
  priority: string;
  estimated_hours: number;
  actual_hours: number;
  assigned_to_employee_id?: string | null;
  assignee_name?: string | null;
  due_date?: string | null;
  completed_at?: string | null;
}

export interface PagePermission {
  module: string;
  canView: boolean;
  canCreate: boolean;
  canUpdate: boolean;
  canDelete: boolean;
  canExport?: boolean;
  canArchive?: boolean;
}

export type PermissionsMap = Record<string, PagePermission>;

export interface RoleRecord {
  id: string;
  name: string;
  description: string;
  is_system: boolean;
  created_at: string;
  updated_at: string;
}

export interface SalaryRecord {
  id: string;
  employee_id: string;
  basic_salary: number;
  hra: number;
  conveyance: number;
  medical_allowance: number;
  special_allowance: number;
  provident_fund: number;
  professional_tax: number;
  tds: number;
  gross_salary: number;
  net_salary: number;
  effective_date: string;
}