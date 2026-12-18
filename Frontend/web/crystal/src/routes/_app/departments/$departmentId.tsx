import { createFileRoute } from '@tanstack/react-router'
import { DepartmentProfilePage } from '@/modules/departments'

export const Route = createFileRoute('/_app/departments/$departmentId')({
  component: DepartmentProfileRoute,
})

function DepartmentProfileRoute() {
  const { departmentId } = Route.useParams()
  return <DepartmentProfilePage departmentId={departmentId} />
}
