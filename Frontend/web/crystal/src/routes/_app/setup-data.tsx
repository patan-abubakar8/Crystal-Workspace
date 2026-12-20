import { createFileRoute } from '@tanstack/react-router'
import SetupDataPage from '@/modules/setup-data/pages/SetupDataPage'

export const Route = createFileRoute('/_app/setup-data')({
  component: SetupDataPage,
})
