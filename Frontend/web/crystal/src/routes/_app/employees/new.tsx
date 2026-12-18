import { createFileRoute } from '@tanstack/react-router'
import { CreateEmployeePage } from '@/modules/employees'

export const Route = createFileRoute('/_app/employees/new')({
  validateSearch: (search: Record<string, unknown>) => ({
    draft: typeof search.draft === 'string' ? search.draft : undefined,
  }),
  component: CreateEmployeePage,
})
