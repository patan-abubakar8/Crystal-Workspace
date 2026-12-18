import { createFileRoute } from '@tanstack/react-router'
import { DesignSystemDemo } from '@/design-system/demo/DemoPage'

export const Route = createFileRoute('/_app/design-system')({
  component: DesignSystemDemo,
})