import { createFileRoute } from '@tanstack/react-router'
import { DepartmentDashboardPage } from '@/modules/departments'

export const Route = createFileRoute('/_app/departments/dashboard')({
  component: DepartmentDashboardPage,
})
