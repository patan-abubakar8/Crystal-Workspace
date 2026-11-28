import { createFileRoute } from '@tanstack/react-router'
import { AttendanceDashboardPage } from '@/modules/attendance'

export const Route = createFileRoute('/attendance')({
  component: AttendanceDashboardPage,
})