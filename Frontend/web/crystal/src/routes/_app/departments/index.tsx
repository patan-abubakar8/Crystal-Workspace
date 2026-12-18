import { createFileRoute } from '@tanstack/react-router'
import { DepartmentDirectoryPage } from '@/modules/departments'

export const Route = createFileRoute('/_app/departments/')({
  component: DepartmentDirectoryPage,
})
