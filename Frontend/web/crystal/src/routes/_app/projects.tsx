import { createFileRoute } from '@tanstack/react-router'
import { ProjectsListPage } from '@/modules/projects'

export const Route = createFileRoute('/_app/projects')({
  component: ProjectsListPage,
})
