export type DepartmentStatusValue = 'Draft' | 'Active' | 'Inactive' | 'Archived'

export interface DepartmentListItem {
  id: string
  name: string
  code: string
  description?: string | null
  category?: string | null
  logoUrl?: string | null
  status: string
  parentDepartmentId?: string | null
  parentName?: string | null
  managerEmployeeId?: string | null
  managerName?: string | null
  location?: string | null
  costCenterCode?: string | null
  email?: string | null
  contactNumber?: string | null
  employeeCount: number
  childCount: number
  teamCount: number
  level: number
  isArchived: boolean
  createdAt: string
  updatedAt?: string | null
}

export interface DepartmentLeader {
  employeeId: string
  fullName: string
  role: string
  designationTitle?: string | null
  photoUrl?: string | null
  status: string
}

export interface DepartmentDetail {
  id: string
  name: string
  code: string
  description?: string | null
  category?: string | null
  logoUrl?: string | null
  status: string
  parentDepartmentId?: string | null
  parentName?: string | null
  managerEmployeeId?: string | null
  managerName?: string | null
  assistantManagerEmployeeId?: string | null
  assistantManagerName?: string | null
  administratorEmployeeId?: string | null
  administratorName?: string | null
  reportingManagerEmployeeId?: string | null
  reportingManagerName?: string | null
  location?: string | null
  officeLocation?: string | null
  costCenterCode?: string | null
  email?: string | null
  contactNumber?: string | null
  effectiveFrom?: string | null
  isArchived: boolean
  archivedAt?: string | null
  archiveReason?: string | null
  employeeCount: number
  activeEmployeeCount: number
  childCount: number
  teamCount: number
  level: number
  createdAt: string
  updatedAt?: string | null
  children: DepartmentListItem[]
  leadership: DepartmentLeader[]
}

export interface TeamMember {
  assignmentId: string
  employeeId: string
  fullName: string
  employeeCode: string
  designationTitle?: string | null
  role: string
  isPrimary: boolean
  status: string
  joinedAt: string
  endedAt?: string | null
  isActive: boolean
}

export interface TeamListItem {
  id: string
  name: string
  code: string
  departmentId?: string | null
  departmentName?: string | null
  leaderEmployeeId?: string | null
  leaderName?: string | null
  assistantLeaderName?: string | null
  status: string
  category?: string | null
  location?: string | null
  workMode?: string | null
  memberCount: number
  isArchived: boolean
  createdAt: string
  updatedAt?: string | null
}

export interface TeamDetail {
  id: string
  name: string
  code: string
  description?: string | null
  departmentId?: string | null
  departmentName?: string | null
  departmentHeadEmployeeId?: string | null
  departmentHeadName?: string | null
  leaderEmployeeId?: string | null
  leaderName?: string | null
  assistantLeaderEmployeeId?: string | null
  assistantLeaderName?: string | null
  status: string
  category?: string | null
  location?: string | null
  workMode?: string | null
  memberCount: number
  formerMemberCount: number
  isArchived: boolean
  archivedAt?: string | null
  archiveReason?: string | null
  createdAt: string
  updatedAt?: string | null
  members: TeamMember[]
}

export interface TeamListParams {
  page?: number
  pageSize?: number
  search?: string
  departmentId?: string
  status?: string
  leaderEmployeeId?: string
  includeArchived?: boolean
  archivedOnly?: boolean
  withoutLeader?: boolean
  sortBy?: string
  descending?: boolean
}

export interface TeamMemberResult {
  added: number
  skipped: number
  messages: string[]
}

export interface DepartmentActivity {
  id: string
  action: string
  entity: string
  entityId?: string | null
  details?: string | null
  previousValue?: string | null
  newValue?: string | null
  performedBy: string
  occurredAt: string
}

export interface DepartmentTransfer {
  id: string
  employeeId: string
  employeeName: string
  employeeCode: string
  fromDepartmentId?: string | null
  fromDepartmentName?: string | null
  toDepartmentId: string
  toDepartmentName: string
  managerEmployeeId?: string | null
  managerName?: string | null
  effectiveDate: string
  reason?: string | null
  performedBy: string
  occurredAt: string
}

export interface DepartmentAttention {
  departmentId: string
  name: string
  reason: string
  severity: string
}

export interface GroupCount {
  label: string
  count: number
}

export interface DepartmentDashboard {
  totalDepartments: number
  activeDepartments: number
  inactiveDepartments: number
  draftDepartments: number
  archivedDepartments: number
  totalEmployees: number
  departmentsWithoutManager: number
  departmentsWithoutEmployees: number
  newThisMonth: number
  unassignedEmployees: number
  byCategory: GroupCount[]
  headcountByDepartment: GroupCount[]
  recentlyCreated: DepartmentListItem[]
  recentlyUpdated: DepartmentListItem[]
  withoutManagers: DepartmentListItem[]
  emptyDepartments: DepartmentListItem[]
  recentActivity: DepartmentActivity[]
  needsAttention: DepartmentAttention[]
}

export interface DepartmentAssignmentResult {
  moved: number
  unchanged: number
  skipped: string[]
}

export interface DepartmentListParams {
  page?: number
  pageSize?: number
  search?: string
  status?: string
  parentDepartmentId?: string
  managerEmployeeId?: string
  category?: string
  location?: string
  withoutManager?: boolean
  includeArchived?: boolean
  archivedOnly?: boolean
  sortBy?: string
  descending?: boolean
}

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
  hasNextPage: boolean
  hasPreviousPage: boolean
}
