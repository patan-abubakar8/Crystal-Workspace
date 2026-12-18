import { useEffect, useMemo, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Plus, Save, ShieldCheck } from 'lucide-react'
import {
  Badge,
  Button,
  Card,
  CardContent,
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  Input,
  Label,
  Separator,
} from '@/components/ui'
import { cn } from '@/lib/utils'
import { apiClient, ApiError } from '@/core/api/client'
import { queryKeys } from '@/core/api/queryClient'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'

interface Role {
  id: string
  name: string
  description?: string | null
  isSystem: boolean
  permissions: string[]
}

interface Permission {
  key: string
  module: string
  action: string
  description: string
}

const labelize = (value: string) =>
  value
    .replace(/([a-z])([A-Z])/g, '$1 $2')
    .replace(/[-_]/g, ' ')
    .replace(/\b\w/g, (letter) => letter.toUpperCase())

export default function RolesListPage() {
  const { can } = usePermissions()
  const { success, error } = useNotification()
  const queryClient = useQueryClient()

  const [selectedId, setSelectedId] = useState('')
  const [draft, setDraft] = useState<Set<string>>(new Set())
  const [createOpen, setCreateOpen] = useState(false)
  const [form, setForm] = useState({ name: '', description: '' })

  const { data: roles, isLoading } = useQuery({
    queryKey: queryKeys.permissions.roles,
    queryFn: () => apiClient.get<Role[]>('/users/roles'),
  })

  const { data: permissions } = useQuery({
    queryKey: ['users', 'permissions'],
    queryFn: () => apiClient.get<Permission[]>('/users/permissions'),
  })

  useEffect(() => {
    if (!roles?.length) return
    if (!roles.some((role) => role.id === selectedId)) {
      setSelectedId(roles[0].id)
    }
  }, [roles, selectedId])

  const selected = roles?.find((role) => role.id === selectedId)

  useEffect(() => {
    setDraft(new Set(selected?.permissions ?? []))
  }, [selected?.id, selected?.permissions])

  const grouped = useMemo(() => {
    const modules = new Map<string, Permission[]>()
    ;(permissions ?? []).forEach((permission) => {
      const list = modules.get(permission.module) ?? []
      list.push(permission)
      modules.set(permission.module, list)
    })
    return [...modules.entries()]
      .map(([module, items]) => ({
        module,
        items: items.sort((a, b) => a.action.localeCompare(b.action)),
      }))
      .sort((a, b) => a.module.localeCompare(b.module))
  }, [permissions])

  const save = useMutation({
    mutationFn: () =>
      apiClient.put<Role>(`/users/roles/${selectedId}/permissions`, {
        permissions: [...draft],
      }),
    onSuccess: (role) => {
      success('Permissions saved', `${role.name} now has ${role.permissions.length} permissions.`)
      queryClient.invalidateQueries({ queryKey: queryKeys.permissions.roles })
    },
    onError: (err) =>
      error('Could not save', err instanceof ApiError ? err.message : 'Try again in a moment.'),
  })

  const createRole = useMutation({
    mutationFn: () =>
      apiClient.post<Role>('/users/roles', {
        name: form.name.trim(),
        description: form.description.trim() || null,
        permissions: [],
      }),
    onSuccess: (role) => {
      success('Role created', `${role.name} is ready for permissions.`)
      setCreateOpen(false)
      setForm({ name: '', description: '' })
      setSelectedId(role.id)
      queryClient.invalidateQueries({ queryKey: queryKeys.permissions.roles })
    },
    onError: (err) =>
      error('Could not create role', err instanceof ApiError ? err.message : 'Check the name.'),
  })

  const canManage = can('roles', 'update')
  const canCreate = can('roles', 'create')

  const dirty = useMemo(() => {
    const original = new Set(selected?.permissions ?? [])
    if (original.size !== draft.size) return true
    for (const key of draft) {
      if (!original.has(key)) return true
    }
    return false
  }, [selected?.permissions, draft])

  const toggle = (key: string) => {
    setDraft((current) => {
      const next = new Set(current)
      if (next.has(key)) next.delete(key)
      else next.add(key)
      return next
    })
  }

  const toggleModule = (items: Permission[], select: boolean) => {
    setDraft((current) => {
      const next = new Set(current)
      items.forEach((item) => {
        if (select) next.add(item.key)
        else next.delete(item.key)
      })
      return next
    })
  }

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-7xl space-y-4">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h1 className="text-xs font-bold text-text-strong">Roles &amp; permissions</h1>
            <p className="mt-1 text-xs text-text-sub">
              Roles group permission keys; changing them affects every user with that role.
            </p>
          </div>
          {canCreate ? (
            <Button onClick={() => setCreateOpen(true)}>
              <Plus className="mr-2 size-4" />
              New Role
            </Button>
          ) : null}
        </div>

        <div className="grid grid-cols-1 gap-4 lg:grid-cols-[300px_minmax(0,1fr)]">
          {/* Roles */}
          <Card className="overflow-hidden">
            <div className="border-b border-border px-4 py-3">
              <p className="text-xs font-semibold text-text-strong">
                Roles {roles ? `(${roles.length})` : ''}
              </p>
            </div>
            <div className="max-h-[70vh] overflow-y-auto p-2">
              {isLoading ? (
                <p className="p-4 text-xs text-text-soft">Loading rolesâ€¦</p>
              ) : (
                <ul className="space-y-1.5">
                  {(roles ?? []).map((role) => {
                    const isSelected = role.id === selectedId
                    return (
                      <li key={role.id}>
                        <button
                          type="button"
                          onClick={() => setSelectedId(role.id)}
                          className={cn(
                            'w-full rounded-lg border p-3 text-left transition-colors',
                            isSelected
                              ? 'border-primary/60 bg-primary/10'
                              : 'border-transparent hover:border-border hover:bg-bg-card-hover/50'
                          )}
                        >
                          <div className="flex items-center justify-between gap-2">
                            <p className="text-xs font-semibold text-text-strong">{role.name}</p>
                            {role.isSystem ? <Badge variant="outline">System</Badge> : null}
                          </div>
                          <p className="mt-0.5 line-clamp-2 text-[11px] text-text-sub">
                            {role.description || 'No description'}
                          </p>
                          <p className="mt-1 text-[10px] text-text-soft">
                            {role.permissions.length} permissions
                          </p>
                        </button>
                      </li>
                    )
                  })}
                </ul>
              )}
            </div>
          </Card>

          {/* Permission matrix */}
          <Card>
            {!selected ? (
              <CardContent className="p-8 text-center text-xs text-text-soft">
                Select a role to review its permissions.
              </CardContent>
            ) : (
              <>
                <div className="flex flex-col gap-3 border-b border-border p-5 sm:flex-row sm:items-center sm:justify-between">
                  <div>
                    <div className="flex items-center gap-2">
                      <ShieldCheck className="size-4 text-primary" />
                      <h2 className="text-xs font-semibold text-text-strong">{selected.name}</h2>
                      {selected.isSystem ? <Badge variant="outline">System role</Badge> : null}
                    </div>
                    <p className="text-xs text-text-sub">
                      {selected.description || 'No description'}
                    </p>
                  </div>

                  {canManage ? (
                    <Button
                      onClick={() => save.mutate()}
                      disabled={!dirty || save.isPending}
                    >
                      <Save className="mr-2 size-4" />
                      {save.isPending ? 'Savingâ€¦' : dirty ? 'Save changes' : 'Saved'}
                    </Button>
                  ) : null}
                </div>

                <CardContent className="max-h-[62vh] space-y-5 overflow-y-auto p-5">
                  {grouped.map((group, index) => {
                    const allSelected = group.items.every((item) => draft.has(item.key))
                    const someSelected = group.items.some((item) => draft.has(item.key))
                    return (
                      <div key={group.module}>
                        {index > 0 ? <Separator className="mb-4" /> : null}
                        <div className="mb-2 flex items-center justify-between">
                          <div>
                            <p className="text-xs font-semibold text-text-strong">
                              {labelize(group.module)}
                            </p>
                            <p className="text-[11px] text-text-soft">
                              {group.items.filter((item) => draft.has(item.key)).length} of{' '}
                              {group.items.length} granted
                            </p>
                          </div>
                          {canManage ? (
                            <Button
                              variant="ghost"
                              size="sm"
                              onClick={() => toggleModule(group.items, !allSelected)}
                            >
                              {allSelected ? 'Clear' : someSelected ? 'Select all' : 'Select all'}
                            </Button>
                          ) : null}
                        </div>

                        <div className="grid grid-cols-1 gap-1.5 sm:grid-cols-2 xl:grid-cols-3">
                          {group.items.map((permission) => (
                            <label
                              key={permission.key}
                              className={cn(
                                'flex cursor-pointer items-start gap-2 rounded-md border border-border/60 bg-bg-card-hover/20 px-2.5 py-2 text-[11px] transition-colors',
                                draft.has(permission.key) && 'border-primary/40 bg-primary/5',
                                !canManage && 'cursor-default'
                              )}
                            >
                              <input
                                type="checkbox"
                                className="mt-0.5 size-3.5 accent-[hsl(var(--primary))]"
                                checked={draft.has(permission.key)}
                                disabled={!canManage}
                                onChange={() => toggle(permission.key)}
                              />
                              <span>
                                <span className="block font-medium text-text-strong">
                                  {labelize(permission.action)}
                                </span>
                                <span className="block text-[10px] text-text-soft">
                                  {permission.description}
                                </span>
                              </span>
                            </label>
                          ))}
                        </div>
                      </div>
                    )
                  })}

                  {grouped.length === 0 ? (
                    <p className="text-xs text-text-soft">No permissions registered.</p>
                  ) : null}
                </CardContent>
              </>
            )}
          </Card>
        </div>
      </div>

      <Dialog
        open={createOpen}
        onOpenChange={(open) => {
          setCreateOpen(open)
          if (!open) setForm({ name: '', description: '' })
        }}
      >
        <DialogContent>
          <DialogHeader>
            <DialogTitle>New Role</DialogTitle>
            <DialogDescription>
              Create the role first, then grant permissions from the matrix.
            </DialogDescription>
          </DialogHeader>

          <form
            className="space-y-3"
            onSubmit={(event) => {
              event.preventDefault()
              if (form.name.trim()) createRole.mutate()
            }}
          >
            <div className="space-y-1.5">
              <Label htmlFor="roleName">Role name *</Label>
              <Input
                id="roleName"
                value={form.name}
                onChange={(event) => setForm({ ...form, name: event.target.value })}
                placeholder="Team Lead, Contractor, Payroll Officerâ€¦"
              />
            </div>
            <div className="space-y-1.5">
              <Label htmlFor="roleDescription">Description</Label>
              <textarea
                id="roleDescription"
                rows={3}
                className="w-full rounded-md border border-input bg-background px-3 py-2 text-xs text-foreground placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring"
                value={form.description}
                onChange={(event) => setForm({ ...form, description: event.target.value })}
              />
            </div>

            <DialogFooter>
              <Button
                type="button"
                variant="outline"
                onClick={() => setCreateOpen(false)}
                disabled={createRole.isPending}
              >
                Cancel
              </Button>
              <Button
                type="submit"
                disabled={!form.name.trim() || createRole.isPending}
              >
                {createRole.isPending ? 'Creatingâ€¦' : 'Create role'}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    </div>
  )
}




