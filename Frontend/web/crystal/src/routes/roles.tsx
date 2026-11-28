import { createFileRoute } from '@tanstack/react-router'

export const Route = createFileRoute('/roles')({
  component: () => (
    <div className="p-6">
      <h1 className="text-2xl font-bold">Roles & Permissions</h1>
      <p className="text-muted-foreground">Manage workspace roles and access control.</p>
    </div>
  ),
})