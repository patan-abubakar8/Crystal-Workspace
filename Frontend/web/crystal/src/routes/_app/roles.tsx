import { createFileRoute } from '@tanstack/react-router'
import { RolesListPage } from '@/modules/roles'

export const Route = createFileRoute('/_app/roles')({
  component: RolesListPage,
})
