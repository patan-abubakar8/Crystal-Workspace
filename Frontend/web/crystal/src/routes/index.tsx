import { createFileRoute, Link } from '@tanstack/react-router'
import { HomePage } from '@/modules/publicsite'

export const Route = createFileRoute('/')({
  component: HomePage,
})