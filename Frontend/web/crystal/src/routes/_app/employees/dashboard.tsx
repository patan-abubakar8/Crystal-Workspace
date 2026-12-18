import { createFileRoute } from '@tanstack/react-router'
import { EmployeeDashboardPage } from '@/modules/employees'

export const Route = createFileRoute('/_app/employees/dashboard')({
  component: EmployeeDashboardPage,
})
