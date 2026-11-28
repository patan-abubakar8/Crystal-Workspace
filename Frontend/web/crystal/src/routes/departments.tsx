import { createFileRoute } from '@tanstack/react-router'
import { DepartmentsListPage } from '@/modules/departments'

export const Route = createFileRoute('/departments')({
  component: DepartmentsListPage,
})