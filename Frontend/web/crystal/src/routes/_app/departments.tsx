import { createFileRoute } from '@tanstack/react-router'
import { DepartmentsListPage } from '@/modules/departments'

export const Route = createFileRoute('/_app/departments')({
  component: DepartmentsListPage,
})
