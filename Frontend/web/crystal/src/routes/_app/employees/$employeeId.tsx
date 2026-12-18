import { createFileRoute } from '@tanstack/react-router'
import { EmployeeProfilePage } from '@/modules/employees'

export const Route = createFileRoute('/_app/employees/$employeeId')({
  component: EmployeeProfileRoute,
})

function EmployeeProfileRoute() {
  const { employeeId } = Route.useParams()
  return <EmployeeProfilePage employeeId={employeeId} />
}
