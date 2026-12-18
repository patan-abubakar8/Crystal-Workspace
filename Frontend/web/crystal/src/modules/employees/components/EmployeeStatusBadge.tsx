import { Badge } from '@/components/ui'
import { labelize, statusVariant } from '../utils/employee.helpers'

export function EmployeeStatusBadge({
  status,
  className,
}: {
  status: string
  className?: string
}) {
  return (
    <Badge variant={statusVariant(status)} className={className}>
      {labelize(status)}
    </Badge>
  )
}
