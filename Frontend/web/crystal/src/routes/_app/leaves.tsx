import { createFileRoute } from '@tanstack/react-router'
import { LeavesListPage } from '@/modules/leaves'

export const Route = createFileRoute('/_app/leaves')({
  component: LeavesListPage,
})
