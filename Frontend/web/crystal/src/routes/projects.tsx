import { createFileRoute } from '@tanstack/react-router'
import { ProjectsListPage } from '@/modules/projects'

export const Route = createFileRoute('/projects')({
  component: ProjectsListPage,
})