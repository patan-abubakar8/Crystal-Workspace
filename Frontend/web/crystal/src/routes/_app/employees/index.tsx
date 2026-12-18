import { createFileRoute } from '@tanstack/react-router'
import { EmployeeDirectoryPage } from '@/modules/employees'

export const Route = createFileRoute('/_app/employees/')({
  component: EmployeeDirectoryPage,
})
