// Departments module — structure, leadership, headcount and transfers
export { default as DepartmentDirectoryPage } from './pages/DepartmentDirectory'
export { default as DepartmentDashboardPage } from './pages/DepartmentDashboard'
export { default as DepartmentProfilePage } from './pages/DepartmentProfile'

export { departmentApi } from './api/department.api'
export * from './api/department.types'
export * from './hooks/useDepartments'
