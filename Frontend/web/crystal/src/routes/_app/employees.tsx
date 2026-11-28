import { createFileRoute } from '@tanstack/react-router'
import { EmployeesListPage } from '@/modules/employees'

export const Route = createFileRoute('/_app/employees')({
  component: EmployeesListPage,
})
