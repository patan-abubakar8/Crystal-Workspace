import { Badge } from '@/components/ui'
import { departmentStatusVariant, labelize } from '../utils/department.helpers'

export function DepartmentStatusBadge({ status }: { status: string }) {
  return <Badge variant={departmentStatusVariant(status)}>{labelize(status)}</Badge>
}
