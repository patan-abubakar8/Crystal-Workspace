import { useContext, useEffect, useState } from 'react'
import { createPortal } from 'react-dom'
import { Link, useNavigate } from '@tanstack/react-router'
import {
  AlertTriangle,
  Archive,
  ArrowDownUp,
  Building2,
  Download,
  Filter,
  LayoutDashboard,
  Plus,
  RotateCcw,
  Search,
} from 'lucide-react'
import {
  Button,
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  Input,
  Label,
} from '@/components/ui'
import { ApiError } from '@/core/api/client'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'
import { PageHeaderContext } from '../../../components/layout/PageHeaderContext'
import { departmentApi } from '../api/department.api'
import type { DepartmentListItem } from '../api/department.types'
import {
  useArchiveDepartment,
  useDepartmentList,
  useRestoreDepartment,
} from '../hooks/useDepartments'
import { DepartmentFormDialog } from '../components/DepartmentFormDialog'
import { DepartmentStatusBadge } from '../components/DepartmentStatusBadge'
import {
  DEPARTMENT_STATUSES,
  formatDate,
  labelize,
} from '../utils/department.helpers'

const PAGE_SIZE_OPTIONS = [10, 20, 50]

const SORT_OPTIONS = [
  { value: 'name', label: 'Name' },
  { value: 'code', label: 'Code' },
  { value: 'employees', label: 'Headcount' },
  { value: 'status', label: 'Status' },
  { value: 'updated', label: 'Recently updated' },
  { value: 'created', label: 'Recently created' },
] as const

const QUICK_FILTERS = [
  { label: 'All', status: '' },
  { label: 'Active', status: 'Active' },
  { label: 'Inactive', status: 'Inactive' },
  { label: 'Drafts', status: 'Draft' },
] as const

export default function DepartmentDirectoryPage() {
  const navigate = useNavigate()
  const { heading: pageHeaderHost } = useContext(PageHeaderContext)
  const { can } = usePermissions()
  const { success, error } = useNotification()

  const [search, setSearch] = useState('')
  const [appliedSearch, setAppliedSearch] = useState('')
  const [status, setStatus] = useState('')
  const [category, setCategory] = useState('')
  const [includeArchived, setIncludeArchived] = useState(false)
  const [withoutManager, setWithoutManager] = useState(false)
  const [filtersOpen, setFiltersOpen] = useState(false)
  const [sortBy, setSortBy] = useState<string>('name')
  const [descending, setDescending] = useState(false)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(20)
  const [createOpen, setCreateOpen] = useState(false)
  const [archiveTarget, setArchiveTarget] = useState<DepartmentListItem | null>(null)
  const [archiveReason, setArchiveReason] = useState('')
  const [isExporting, setIsExporting] = useState(false)

  useEffect(() => {
    const timer = setTimeout(() => {
      setAppliedSearch(search)
      setPage(1)
    }, 300)
    return () => clearTimeout(timer)
  }, [search])

  const params = {
    page,
    pageSize,
    search: appliedSearch.trim() || undefined,
    status: status || undefined,
    category: category.trim() || undefined,
    includeArchived: includeArchived || undefined,
    withoutManager: withoutManager || undefined,
    sortBy,
    descending,
  }

  const { data, isLoading, isError, refetch } = useDepartmentList(params)
  const countParams = {
    ...params,
    page: 1,
    pageSize: 1,
    status: undefined,
    sortBy: undefined,
    descending: undefined,
  }
  const { data: allDepartmentCount } = useDepartmentList(countParams)
  const { data: activeDepartmentCount } = useDepartmentList({
    ...countParams,
    status: 'Active',
  })
  const { data: inactiveDepartmentCount } = useDepartmentList({
    ...countParams,
    status: 'Inactive',
  })
  const { data: draftDepartmentCount } = useDepartmentList({
    ...countParams,
    status: 'Draft',
  })
  const archiveDepartment = useArchiveDepartment()
  const restoreDepartment = useRestoreDepartment()

  const canCreate = can('departments', 'create')
  const canArchive = can('departments', 'archive')
  const canExport = can('departments', 'export')

  const items = data?.items ?? []
  const totalPages = Math.max(1, data?.totalPages ?? 1)
  const activeFilterCount =
    Number(Boolean(status)) +
    Number(Boolean(category.trim())) +
    Number(includeArchived) +
    Number(withoutManager) +
    Number(sortBy !== 'name') +
    Number(descending)
  const quickFilterCounts = {
    All: allDepartmentCount?.totalCount,
    Active: activeDepartmentCount?.totalCount,
    Inactive: inactiveDepartmentCount?.totalCount,
    Drafts: draftDepartmentCount?.totalCount,
  }

  const confirmArchive = async () => {
    if (!archiveTarget) return
    try {
      await archiveDepartment.mutateAsync({ id: archiveTarget.id, reason: archiveReason })
      success('Department archived', `${archiveTarget.name} is preserved but out of the structure.`)
      setArchiveTarget(null)
      setArchiveReason('')
    } catch (err) {
      error('Could not archive department', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const handleRestore = async (department: DepartmentListItem) => {
    try {
      await restoreDepartment.mutateAsync(department.id)
      success('Department restored', `${department.name} is back in the active structure.`)
    } catch (err) {
      error('Could not restore department', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const handleExport = async () => {
    setIsExporting(true)
    try {
      const blob = await departmentApi.exportCsv(params)
      const url = URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.href = url
      link.download = `departments-${new Date().toISOString().slice(0, 10)}.csv`
      document.body.appendChild(link)
      link.click()
      link.remove()
      URL.revokeObjectURL(url)
      success('Export ready', 'The department CSV has been downloaded.')
    } catch (err) {
      error('Export failed', err instanceof ApiError ? err.message : 'Try again.')
    } finally {
      setIsExporting(false)
    }
  }

  const activeQuickFilter = QUICK_FILTERS.find((option) => option.status === status)?.label
  const pageHeader = (
    <div className="flex min-w-0 flex-col gap-3">
      <div className="flex flex-wrap items-center justify-between gap-2 pr-20">
        <h1 className="text-xl font-semibold tracking-tight text-text-strong">
          Departments
        </h1>

        <div className="flex flex-wrap items-center gap-2">
          <Button variant="outline" size="sm" asChild>
            <Link to="/departments/dashboard">
              <LayoutDashboard className="mr-2 size-4" />
              Overview
            </Link>
          </Button>
          {canExport ? (
            <Button
              variant="outline"
              size="sm"
              onClick={handleExport}
              disabled={isExporting}
            >
              <Download className="mr-2 size-4" />
              {isExporting ? 'Exporting…' : 'Export'}
            </Button>
          ) : null}
        </div>
      </div>

      <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
        <div className="flex flex-wrap items-center gap-1.5" aria-label="Quick department filters">
          {QUICK_FILTERS.map(({ label, status: filterStatus }) => (
            <button
              key={label}
              type="button"
              aria-pressed={activeQuickFilter === label}
              onClick={() => {
                setStatus(filterStatus)
                setPage(1)
              }}
              className={`rounded-full border px-3.5 py-1.5 text-xs font-medium transition-colors ${
                activeQuickFilter === label
                  ? 'border-primary bg-primary-light text-primary'
                  : 'border-border bg-bg-card text-text-sub hover:bg-bg-card-hover hover:text-text-strong'
              }`}
            >
              {label}
              <span className="ml-2 rounded-full bg-white/70 px-1.5 py-0.5 text-[10px] font-semibold tabular-nums text-text-strong">
                {quickFilterCounts[label] ?? '—'}
              </span>
            </button>
          ))}
        </div>

        <div className="flex flex-col gap-2 sm:flex-row sm:items-center">
          <div className="relative w-full sm:w-72 lg:w-80">
            <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-text-soft" />
            <Input
              className="pl-9"
              placeholder="Search departments..."
              value={search}
              onChange={(event) => setSearch(event.target.value)}
            />
          </div>
          <Button
            variant="outline"
            aria-expanded={filtersOpen}
            aria-controls="department-directory-filters"
            onClick={() => setFiltersOpen((open) => !open)}
          >
            <Filter className="mr-2 size-4" />
            Filters
            {activeFilterCount > 0 ? (
              <span className="ml-2 inline-flex h-5 min-w-5 items-center justify-center rounded-full bg-primary px-1.5 text-[11px] font-semibold text-primary-foreground">
                {activeFilterCount}
              </span>
            ) : null}
          </Button>
          {canCreate ? (
            <Button onClick={() => setCreateOpen(true)}>
              <Plus className="mr-2 size-4" />
              New Department
            </Button>
          ) : null}
        </div>
      </div>
    </div>
  )

  return (
    <div className="p-4 md:p-6">
      {pageHeaderHost ? createPortal(pageHeader, pageHeaderHost) : null}
      <div className="w-full space-y-4">
        {filtersOpen ? (
          <div
            id="department-directory-filters"
            className="rounded-2xl border border-border bg-bg-surface p-4"
          >
            <div className="mb-3 flex items-center justify-between">
              <div>
                <h3 className="text-xs font-semibold text-text-strong">Department filters</h3>
                <p className="text-[11px] text-text-soft">
                  Filter by status, category, leadership and sort order.
                </p>
              </div>
              <Button
                variant="ghost"
                size="sm"
                onClick={() => {
                  setStatus('')
                  setCategory('')
                  setIncludeArchived(false)
                  setWithoutManager(false)
                  setSortBy('name')
                  setDescending(false)
                  setPage(1)
                }}
              >
                Clear all
              </Button>
            </div>

            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-4">
              <div className="space-y-1.5">
                <Label className="text-[11px] uppercase tracking-wide text-text-soft">Status</Label>
                <select
                  aria-label="Filter by status"
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={status}
                  onChange={(event) => {
                    setStatus(event.target.value)
                    setPage(1)
                  }}
                >
                  <option value="">All statuses</option>
                  {DEPARTMENT_STATUSES.map((option) => (
                    <option key={option} value={option}>
                      {labelize(option)}
                    </option>
                  ))}
                </select>
              </div>

              <div className="space-y-1.5">
                <Label className="text-[11px] uppercase tracking-wide text-text-soft">Category</Label>
                <Input
                  placeholder="Engineering"
                  value={category}
                  onChange={(event) => {
                    setCategory(event.target.value)
                    setPage(1)
                  }}
                />
              </div>

              <div className="flex flex-col justify-center gap-3">
                <label className="inline-flex items-center gap-2 text-xs text-text-sub">
                  <input
                    type="checkbox"
                    className="size-4 accent-primary"
                    checked={includeArchived}
                    onChange={(event) => {
                      setIncludeArchived(event.target.checked)
                      setPage(1)
                    }}
                  />
                  Include archived
                </label>
                <label className="inline-flex items-center gap-2 text-xs text-text-sub">
                  <input
                    type="checkbox"
                    className="size-4 accent-primary"
                    checked={withoutManager}
                    onChange={(event) => {
                      setWithoutManager(event.target.checked)
                      setPage(1)
                    }}
                  />
                  Only without a head
                </label>
              </div>

              <div className="space-y-1.5">
                <Label className="text-[11px] uppercase tracking-wide text-text-soft">Sort by</Label>
                <div className="flex gap-2">
                  <select
                    aria-label="Sort departments"
                    className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                    value={sortBy}
                    onChange={(event) => {
                      setSortBy(event.target.value)
                      setPage(1)
                    }}
                  >
                    {SORT_OPTIONS.map((option) => (
                      <option key={option.value} value={option.value}>
                        {option.label}
                      </option>
                    ))}
                  </select>
                  <Button
                    type="button"
                    variant="outline"
                    size="icon"
                    title={descending ? 'Descending' : 'Ascending'}
                    aria-label={descending ? 'Sort ascending' : 'Sort descending'}
                    onClick={() => {
                      setDescending((value) => !value)
                      setPage(1)
                    }}
                  >
                    <ArrowDownUp className="size-4" />
                  </Button>
                </div>
              </div>
            </div>
          </div>
        ) : null}

        {isError ? (
          <div className="rounded-2xl border border-border bg-bg-card p-10 text-center">
            <AlertTriangle className="mx-auto size-6 text-amber-500" />
            <p className="mt-2 text-sm font-medium text-text-strong">
              Could not load departments
            </p>
            <p className="mt-1 text-xs text-text-sub">
              Check the API connection, or that your role can view departments.
            </p>
            <Button variant="outline" className="mt-3" onClick={() => refetch()}>
              Retry
            </Button>
          </div>
        ) : (
          <div className="overflow-x-auto rounded-2xl border border-border bg-bg-card">
            <table className="w-full min-w-[840px] text-left text-xs">
              <thead className="border-b border-border text-[11px] uppercase tracking-wide text-text-soft">
                <tr>
                  <th className="px-4 py-2.5 font-medium">Department</th>
                  <th className="px-4 py-2.5 font-medium">Head</th>
                  <th className="px-4 py-2.5 font-medium">People</th>
                  <th className="px-4 py-2.5 font-medium">Teams</th>
                  <th className="px-4 py-2.5 font-medium">Status</th>
                  <th className="px-4 py-2.5 font-medium">Updated</th>
                  <th className="px-4 py-2.5 text-right font-medium">Actions</th>
                </tr>
              </thead>
              <tbody>
                {isLoading
                  ? Array.from({ length: 6 }).map((_, index) => (
                      <tr key={index} className="border-b border-border/60">
                        <td colSpan={7} className="px-4 py-3">
                          <div className="h-4 animate-pulse rounded bg-bg-card-hover" />
                        </td>
                      </tr>
                    ))
                  : items.map((department) => (
                      <tr
                        key={department.id}
                        className="border-b border-border/60 transition-colors last:border-0 hover:bg-bg-card-hover/40"
                      >
                        <td className="px-4 py-2.5">
                          <Link
                            to="/departments/$departmentId"
                            params={{ departmentId: department.id }}
                            className="block"
                          >
                            <span className="font-medium text-text-strong hover:underline">
                              {department.name}
                            </span>
                            <span className="block text-[11px] text-text-soft">
                              {department.code}
                              {department.category ? ` · ${department.category}` : ''}
                            </span>
                          </Link>
                        </td>
                        <td className="px-4 py-2.5 text-text-sub">
                          {department.managerName ?? (
                            <span className="text-amber-400">Unassigned</span>
                          )}
                        </td>
                        <td className="px-4 py-2.5 text-text-sub">{department.employeeCount}</td>
                        <td className="px-4 py-2.5 text-text-sub">{department.teamCount}</td>
                        <td className="px-4 py-2.5">
                          <DepartmentStatusBadge status={department.status} />
                        </td>
                        <td className="px-4 py-2.5 text-text-soft">
                          {formatDate(department.updatedAt ?? department.createdAt)}
                        </td>
                        <td className="px-4 py-2.5">
                          <div className="flex items-center justify-end gap-1">
                            <Button
                              size="sm"
                              variant="ghost"
                              onClick={() =>
                                navigate({
                                  to: '/departments/$departmentId',
                                  params: { departmentId: department.id },
                                })
                              }
                            >
                              Open
                            </Button>
                            {canArchive && department.isArchived ? (
                              <Button
                                size="sm"
                                variant="ghost"
                                onClick={() => handleRestore(department)}
                                disabled={restoreDepartment.isPending}
                              >
                                <RotateCcw className="mr-1 size-3.5" />
                                Restore
                              </Button>
                            ) : null}
                            {canArchive && !department.isArchived ? (
                              <Button
                                size="sm"
                                variant="ghost"
                                onClick={() => setArchiveTarget(department)}
                              >
                                <Archive className="mr-1 size-3.5" />
                                Archive
                              </Button>
                            ) : null}
                          </div>
                        </td>
                      </tr>
                    ))}
              </tbody>
            </table>

            {!isLoading && items.length === 0 ? (
              <div className="border-t border-dashed border-border px-5 py-12 text-center">
                <Building2 className="mx-auto size-8 text-text-disabled" />
                <p className="mt-3 text-sm font-medium text-text-strong">No departments found</p>
                <p className="mt-1 text-xs text-text-sub">
                  Try a different search, or clear the status and category filters.
                </p>
                {canCreate ? (
                  <Button className="mt-4" onClick={() => setCreateOpen(true)}>
                    <Plus className="mr-2 size-4" />
                    Create the first department
                  </Button>
                ) : null}
              </div>
            ) : null}
          </div>
        )}

        <div className="flex flex-col items-center justify-between gap-3 sm:flex-row">
          <p className="text-xs text-text-sub">
            Page {page} of {totalPages}
          </p>
          <div className="flex items-center gap-2">
            <select
              aria-label="Rows per page"
              className="h-8 rounded-md border border-input bg-background px-2 text-[11px] text-foreground"
              value={pageSize}
              onChange={(event) => {
                setPageSize(Number(event.target.value))
                setPage(1)
              }}
            >
              {PAGE_SIZE_OPTIONS.map((option) => (
                <option key={option} value={option}>
                  {option} / page
                </option>
              ))}
            </select>
            <Button
              variant="outline"
              size="sm"
              disabled={page <= 1}
              onClick={() => setPage((current) => Math.max(1, current - 1))}
            >
              Previous
            </Button>
            <Button
              variant="outline"
              size="sm"
              disabled={page >= totalPages}
              onClick={() => setPage((current) => Math.min(totalPages, current + 1))}
            >
              Next
            </Button>
          </div>
        </div>
      </div>

      <DepartmentFormDialog open={createOpen} onOpenChange={setCreateOpen} />

      <Dialog
        open={Boolean(archiveTarget)}
        onOpenChange={(open) => !open && setArchiveTarget(null)}
      >
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Archive department</DialogTitle>
            <DialogDescription>
              {archiveTarget?.name} leaves the active structure but keeps its record, history and
              transfers. Move its employees out first — archiving is blocked while people or child
              departments remain.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-1.5">
            <Label htmlFor="department-archive-reason">Reason (optional)</Label>
            <Input
              id="department-archive-reason"
              value={archiveReason}
              onChange={(event) => setArchiveReason(event.target.value)}
              placeholder="Merged with another department, closed function…"
            />
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={() => setArchiveTarget(null)}>
              Cancel
            </Button>
            <Button
              variant="destructive"
              onClick={confirmArchive}
              disabled={archiveDepartment.isPending}
            >
              {archiveDepartment.isPending ? 'Archiving…' : 'Archive department'}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  )
}
