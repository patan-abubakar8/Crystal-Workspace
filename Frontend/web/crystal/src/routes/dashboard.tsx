import { createFileRoute } from '@tanstack/react-router'
import { LeavesListPage } from '@/modules/leaves'

export const Route = createFileRoute('/dashboard')({
  component: () => <LeavesListPage />,
})