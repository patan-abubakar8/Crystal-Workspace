export type EmployeeStatusValue =
  | 'Draft'
  | 'Invited'
  | 'Onboarding'
  | 'Active'
  | 'Probation'
  | 'OnLeave'
  | 'Suspended'
  | 'NoticePeriod'
  | 'Resigned'
  | 'Terminated'
  | 'Exited'

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
  hasNextPage: boolean
  hasPreviousPage: boolean
}

export interface EmployeeDirectoryItem {
  id: string
  employeeCode: string
  fullName: string
  firstName: string
  lastName: string
  email: string
  phoneNumber: string
  photoUrl?: string | null
  dateOfJoining: string
  employmentType: string
  status: string
  onboardingStatus: string
  departmentId: string
  departmentName?: string | null
  designationId: string
  designationTitle?: string | null
  managerId?: string | null
  managerName?: string | null
  workLocation?: string | null
  officeLocation?: string | null
  profileCompletion: number
  isArchived: boolean
  archivedAt?: string | null
}

export interface EmployeeDetail {
  id: string
  employeeCode: string
  firstName: string
  middleName?: string | null
  lastName: string
  fullName: string
  email: string
  personalEmail?: string | null
  phoneNumber: string
  alternatePhone?: string | null
  dateOfBirth?: string | null
  gender?: string | null
  maritalStatus?: string | null
  dateOfJoining: string
  employmentType: string
  status: string
  workMode: string
  departmentId: string
  departmentName?: string | null
  designationId: string
  designationTitle?: string | null
  jobTitle?: string | null
  managerId?: string | null
  managerName?: string | null
  workLocation?: string | null
  officeLocation?: string | null
  address?: string | null
  permanentAddress?: string | null
  city?: string | null
  country?: string | null
  photoUrl?: string | null
  probationEndsAt?: string | null
  confirmationDate?: string | null
  noticePeriodDays?: number | null
  lastWorkingDay?: string | null
  weeklyWorkingDays: number
  onboardingStatus: string
  userId?: string | null
  isArchived: boolean
  archivedAt?: string | null
  archiveReason?: string | null
  profileCompletion: number
  createdAt: string
}

export interface EmergencyContact {
  id: string
  name: string
  relationship: string
  phoneNumber: string
  email?: string | null
}

export interface EmployeeDocument {
  id: string
  type: string
  title: string
  fileName: string
  fileUrl: string
  issuedAt?: string | null
  expiresAt?: string | null
  isVerified: boolean
  verifiedAt?: string | null
  verifiedBy?: string | null
  uploadedBy?: string | null
  uploadedAt: string
  notes?: string | null
  contentType?: string | null
  sizeBytes?: number | null
  hasStoredFile?: boolean
}

export interface EmployeeDetailsResponse {
  employee: EmployeeDetail
  canViewSensitive: boolean
  emergencyContact?: EmergencyContact | null
  documents: EmployeeDocument[]
}

export interface EmployeeSummary {
  id: string
  fullName: string
  employeeCode: string
  photoUrl?: string | null
  departmentName?: string | null
  designationTitle?: string | null
  status: string
  dateOfJoining: string
}

export interface UpcomingDate {
  employeeId: string
  fullName: string
  photoUrl?: string | null
  date: string
  daysUntil: number
  years?: number | null
}

export interface Anniversary {
  employeeId: string
  fullName: string
  photoUrl?: string | null
  dateOfJoining: string
  years: number
  daysUntil: number
}

export interface EmployeeAttention {
  employeeId: string
  fullName: string
  reason: string
  severity: 'warning' | 'info' | string
}

export interface EmployeeHistoryEntry {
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

export interface EmployeeDashboard {
  totalEmployees: number
  activeEmployees: number
  onLeave: number
  newThisMonth: number
  pendingOnboarding: number
  onProbation: number
  servingNotice: number
  exited: number
  byDepartment: { label: string; count: number }[]
  byEmploymentType: { label: string; count: number }[]
  recentJoiners: EmployeeSummary[]
  upcomingBirthdays: UpcomingDate[]
  upcomingAnniversaries: Anniversary[]
  pendingDocuments: number
  recentActivities: EmployeeHistoryEntry[]
  needsAttention: EmployeeAttention[]
}

export interface EmployeeWorkspace {
  employee: EmployeeDetail
  presentDays: number
  absentDays: number
  lateDays: number
  totalHours: number
  availableLeaveDays: number
  activeProjects: number
  openTasks: number
  overdueTasks: number
  documentCount: number
  pendingDocumentCount: number
  activeAssets: number
  recentActivity: EmployeeHistoryEntry[]
}

export interface EmployeeAttendanceRecord {
  id: string
  date: string
  clockIn?: string | null
  clockOut?: string | null
  totalMinutes: number
  status: string
  workMode: string
}

export interface EmployeeAttendanceTab {
  presentDays: number
  absentDays: number
  lateDays: number
  leaveDays: number
  totalHours: number
  records: EmployeeAttendanceRecord[]
}

export interface EmployeeLeaveBalance {
  id: string
  leaveType: string
  year: number
  entitledDays: number
  usedDays: number
  availableDays: number
}

export interface EmployeeLeaveRequest {
  id: string
  leaveType: string
  startDate: string
  endDate: string
  totalDays: number
  status: string
  appliedAt: string
  reason?: string | null
}

export interface EmployeeLeaveTab {
  balances: EmployeeLeaveBalance[]
  requests: EmployeeLeaveRequest[]
}

export interface EmployeeProject {
  projectId: string
  name: string
  code: string
  role: string
  status: string
  startDate: string
  endDate?: string | null
  allocatedHours: number
}

export interface EmployeeTask {
  id: string
  title: string
  projectName: string
  status: string
  priority: string
  dueDate?: string | null
  estimatedHours: number
  actualHours: number
  isOverdue: boolean
}

export interface EmployeeTimeLog {
  id: string
  date: string
  projectName: string
  taskTitle?: string | null
  hours: number
  billable: boolean
  description?: string | null
}

export interface EmployeeAsset {
  assignmentId: string
  assetId: string
  assetTag: string
  name: string
  category?: string | null
  serialNumber?: string | null
  assignedAt: string
  returnedAt?: string | null
  conditionOnAssign: string
  conditionOnReturn?: string | null
}

export interface CompensationComponent {
  label: string
  amount: number
  kind: string
}

export interface SalaryRevision {
  id: string
  effectiveFrom: string
  effectiveTo?: string | null
  gross: number
  net: number
  basic: number
  hra: number
  conveyance: number
  medicalAllowance: number
  specialAllowance: number
  providentFund: number
  professionalTax: number
  tds: number
  currency: string
  reason?: string | null
  isActive: boolean
}

export interface SalaryRevisionInput {
  basic: number
  hra: number
  conveyance: number
  medicalAllowance: number
  specialAllowance: number
  providentFund: number
  professionalTax: number
  tds: number
  currency?: string | null
  effectiveFrom: string
  revisionReason?: string | null
}

export interface EmployeeChecklistTask {
  id: string
  title: string
  description?: string | null
  category: string
  owner: string
  status: string
  sortOrder: number
  dueDate?: string | null
  isRequired: boolean
  completedAt?: string | null
  completedBy?: string | null
  notes?: string | null
}

export interface EmployeeChecklist {
  id: string
  kind: string
  status: string
  templateName?: string | null
  startDate: string
  dueDate?: string | null
  completedAt?: string | null
  createdAt: string
  totalTasks: number
  completedTasks: number
  requiredTasks: number
  requiredCompletedTasks: number
  progress: number
  tasks: EmployeeChecklistTask[]
}

export interface EmployeeCompensation {
  canView: boolean
  currency?: string | null
  gross?: number | null
  net?: number | null
  components: CompensationComponent[]
  history: SalaryRevision[]
}

export interface EmployeeDepartment {
  id: string
  name: string
  code?: string
}

export interface EmployeeDesignation {
  id: string
  title: string
}

export interface EmployeeListParams {
  page?: number
  pageSize?: number
  search?: string
  departmentId?: string
  designationId?: string
  status?: string
  employmentType?: string
  managerId?: string
  workLocation?: string
  joiningFrom?: string
  joiningTo?: string
  includeArchived?: boolean
  archivedOnly?: boolean
  sortBy?: string
  descending?: boolean
}

export interface BulkEmployeeResult {
  updated: number
  skipped: string[]
}

export type BulkEmployeeAction = 'Activate' | 'Deactivate' | 'Archive' | 'Restore'

export interface ImportEmployeeFailure {
  row: number
  employeeCode?: string | null
  message: string
}

export interface ImportEmployeesResult {
  created: number
  failed: number
  failures: ImportEmployeeFailure[]
}

export interface EmployeeDraft {
  id: string
  ownerUserId: string
  currentStep: number
  dataJson: string
  status: string
  createdAt: string
  updatedAt?: string | null
}

export interface EmployeeFormValues {
  employeeCode: string
  firstName: string
  middleName: string
  lastName: string
  email: string
  personalEmail: string
  phoneNumber: string
  alternatePhone: string
  dateOfBirth: string
  gender: string
  maritalStatus: string
  photoUrl: string
  address: string
  permanentAddress: string
  city: string
  country: string
  emergencyContactName: string
  emergencyContactRelationship: string
  emergencyContactPhone: string
  emergencyContactEmail: string
  departmentId: string
  designationId: string
  jobTitle: string
  employmentType: string
  status: string
  dateOfJoining: string
  workMode: string
  workLocation: string
  officeLocation: string
  managerId: string
  probationPeriodMonths: string
  confirmationDate: string
  noticePeriodDays: string
  weeklyWorkingDays: string
  attendancePolicyId: string
  leavePolicyId: string
  createLogin: boolean
  temporaryPassword: string
}
