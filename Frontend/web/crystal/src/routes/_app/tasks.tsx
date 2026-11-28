import { createFileRoute } from '@tanstack/react-router'
import { TasksListPage } from '@/modules/tasks'

export const Route = createFileRoute('/_app/tasks')({
  component: TasksListPage,
})
