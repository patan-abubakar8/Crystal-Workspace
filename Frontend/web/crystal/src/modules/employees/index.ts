// Employees module — canonical workforce identity and lifecycle
export { default as EmployeeDirectoryPage } from './pages/EmployeeDirectory'
export { default as EmployeeDashboardPage } from './pages/EmployeeDashboard'
export { default as CreateEmployeePage } from './pages/CreateEmployee'
export { default as EmployeeProfilePage } from './pages/EmployeeProfile'

export { employeeApi } from './api/employee.api'
export * from './api/employee.types'
export * from './hooks/useEmployees'
