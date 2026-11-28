import { createFileRoute } from '@tanstack/react-router'
import { AttendanceDashboardPage } from '@/modules/attendance'

export const Route = createFileRoute('/_app/attendance')({
  component: AttendanceDashboardPage,
})
