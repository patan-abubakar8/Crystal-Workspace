import { useContext, useEffect, useMemo, useState } from 'react'
import { createPortal } from 'react-dom'
import { useNavigate } from '@tanstack/react-router'
import {
  AlertTriangle,
  Download,
  FileUp,
  Filter,
  LayoutGrid,
  List,
  Plus,
  Search,
  Users,
} from 'lucide-react'
import {
  Avatar,
  AvatarFallback,
  AvatarImage,
  Badge,
  Button,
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
import { PageHeaderContext } from '../../../components/layout/PageHeaderContext'
import { ApiError } from '@/core/api/client'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'
import { useAuth } from '@/modules/auth/context/AuthContext'
import type { EmployeeDirectoryItem } from '../api/employee.types'
import {
  employeeApi,
} from '../api/employee.api'
import {
  useBulkEmployeeAction,
  useChangeEmployeeStatus,
  useDepartments,
  useDesignations,
  useEmployeeDetail,
  useEmployeeDirectoryOptions,
  useEmployeeDrafts,
  useEmployeeList,
  useArchiveEmployee,
  useImportEmployees,
  useRestoreEmployee,
} from '../hooks/useEmployees'
import {
  emptyFilters,
  EmployeeFilters,
  type DirectoryFilterValues,
} from '../components/EmployeeFilters'
import { EmployeeTable } from '../components/EmployeeTable'
import { EmployeeCard } from '../components/EmployeeCard'
import { EmployeeStatusBadge } from '../components/EmployeeStatusBadge'
import {
  emptyEmployeeForm,
  formatDate,
  initials,
  labelize,
  parseEmployeeCsv,
  toCreateEmployeePayload,
} from '../utils/employee.helpers'

const PAGE_SIZE_OPTIONS = [12, 24, 48]

const QUICK_FILTERS = [
  { label: 'All', status: '' },
  { label: 'Active', status: 'Active' },
  { label: 'Inactive', status: 'Suspended' },
  { label: 'Drafts', status: 'Draft' },
] as const

export default function EmployeeDirectoryPage() {
  const navigate = useNavigate()
  const { heading: pageHeaderHost } = useContext(PageHeaderContext)
  const { can } = usePermissions()
  const { user } = useAuth()
  const { success, error, info } = useNotification()

  const [search, setSearch] = useState('')
  const [appliedSearch, setAppliedSearch] = useState('')
  const [filters, setFilters] = useState<DirectoryFilterValues>(emptyFilters)
  const [filtersOpen, setFiltersOpen] = useState(false)
  const [viewMode, setViewMode] = useState<'grid' | 'list'>('grid')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(12)
  const [sortBy, setSortBy] = useState<string>('name')
  const [descending, setDescending] = useState(false)
  const [selected, setSelected] = useState<Set<string>>(new Set())
  const [quickViewId, setQuickViewId] = useState<string | null>(null)
  const [archiveTarget, setArchiveTarget] = useState<EmployeeDirectoryItem | null>(null)
  const [archiveReason, setArchiveReason] = useState('')
  const [importOpen, setImportOpen] = useState(false)
  const [importFile, setImportFile] = useState<File | null>(null)
  const [importDepartmentId, setImportDepartmentId] = useState('')
  const [importDesignationId, setImportDesignationId] = useState('')
  const [importResult, setImportResult] = useState<
    { created: number; failed: number; failures: { row: number; message: string }[] } | null
  >(null)
  const [isExporting, setIsExporting] = useState(false)

  useEffect(() => {
    const timer = setTimeout(() => {
      setAppliedSearch(search)
      setPage(1)
    }, 300)
    return () => clearTimeout(timer)
  }, [search])

  const queryParams = {
    page,
    pageSize,
    search: appliedSearch.trim() || undefined,
    departmentId: filters.departmentId || undefined,
    designationId: filters.designationId || undefined,
    status: filters.status || undefined,
    employmentType: filters.employmentType || undefined,
    managerId: filters.managerId || undefined,
    workLocation: filters.workLocation.trim() || undefined,
    joiningFrom: filters.joiningFrom || undefined,
    joiningTo: filters.joiningTo || undefined,
    includeArchived: filters.includeArchived || undefined,
    sortBy,
    descending,
  }

  const { data: employees, isLoading, isError, refetch } = useEmployeeList(queryParams)
  const countQueryParams = {
    ...queryParams,
    page: 1,
    pageSize: 1,
    status: undefined,
    sortBy: undefined,
    descending: undefined,
  }
  const { data: allEmployeeCount } = useEmployeeList(countQueryParams)
  const { data: activeEmployeeCount } = useEmployeeList({
    ...countQueryParams,
    status: 'Active',
  })
  const { data: inactiveEmployeeCount } = useEmployeeList({
    ...countQueryParams,
    status: 'Suspended',
  })
  const { data: draftEmployeeCount } = useEmployeeList({
    ...countQueryParams,
    status: 'Draft',
  })
  const { data: departments } = useDepartments()
  const { data: designations } = useDesignations()
  const { data: managerOptions } = useEmployeeDirectoryOptions()
  const { data: drafts } = useEmployeeDrafts(Boolean(user?.id))
  const { data: quickView, isLoading: isQuickViewLoading } = useEmployeeDetail(quickViewId)

  const bulkAction = useBulkEmployeeAction()
  const archiveEmployee = useArchiveEmployee()
  const restoreEmployee = useRestoreEmployee()
  const importEmployees = useImportEmployees()
  const statusMutation = useChangeEmployeeStatus()

  const canCreate = can('employees', 'create')
  const canUpdate = can('employees', 'update')
  const canArchive = can('employees', 'archive')
  const canExport = can('employees', 'export')

  const activeFilterCount = useMemo(
    () =>
      Object.entries(filters).filter(([key, value]) =>
        key === 'includeArchived' ? value === true : Boolean(value)
      ).length +
      Number(sortBy !== 'name') +
      Number(descending),
    [filters, sortBy, descending]
  )

  const myDraft = useMemo(() => {
    if (!drafts?.items || !user?.id) return null
    return (
      drafts.items.find(
        (draft) => draft.ownerUserId === user.id && draft.status !== 'Approved'
      ) ?? null
    )
  }, [drafts, user?.id])

  const items = employees?.items ?? []
  const totalPages = Math.max(1, employees?.totalPages ?? 1)
  const activeQuickFilter = QUICK_FILTERS.find(({ status }) => status === filters.status)?.label
  const quickFilterCounts = {
    All: allEmployeeCount?.totalCount,
    Active: activeEmployeeCount?.totalCount,
    Inactive: inactiveEmployeeCount?.totalCount,
    Drafts: draftEmployeeCount?.totalCount,
  }

  const toggleSelection = (id: string) => {
    setSelected((current) => {
      const next = new Set(current)
      if (next.has(id)) next.delete(id)
      else next.add(id)
      return next
    })
  }

  const toggleAll = () => {
    setSelected((current) => {
      if (items.length > 0 && items.every((employee) => current.has(employee.id))) {
        return new Set()
      }
      return new Set(items.map((employee) => employee.id))
    })
  }

  const openProfile = (employee: EmployeeDirectoryItem) => {
    navigate({ to: '/employees/$employeeId', params: { employeeId: employee.id } })
  }

  const runBulk = async (action: 'Activate' | 'Deactivate' | 'Archive' | 'Restore') => {
    if (selected.size === 0) return
    try {
      const result = await bulkAction.mutateAsync({ ids: Array.from(selected), action })
      success(
        'Directory updated',
        `${result.updated} employee${result.updated === 1 ? '' : 's'} updated${
          result.skipped.length > 0 ? `, ${result.skipped.length} skipped` : ''
        }.`
      )
      setSelected(new Set())
    } catch (err) {
      error('Bulk action failed', err instanceof ApiError ? err.message : 'Please try again.')
    }
  }

  const runStatusChange = async (
    employee: EmployeeDirectoryItem,
    status: 'Active' | 'Suspended'
  ) => {
    try {
      await statusMutation.mutateAsync({ id: employee.id, status })
      success('Status updated', `${employee.fullName} is now ${labelize(status)}.`)
    } catch (err) {
      error('Could not update status', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const confirmArchive = async () => {
    if (!archiveTarget) return
    try {
      await archiveEmployee.mutateAsync({ id: archiveTarget.id, reason: archiveReason })
      success('Employee archived', `${archiveTarget.fullName} was archived, not deleted.`)
      setArchiveTarget(null)
      setArchiveReason('')
    } catch (err) {
      error('Could not archive employee', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const handleRestore = async (employee: EmployeeDirectoryItem) => {
    try {
      await restoreEmployee.mutateAsync(employee.id)
      success('Employee restored', `${employee.fullName} is back in the active directory.`)
    } catch (err) {
      error('Could not restore employee', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const handleExport = async () => {
    setIsExporting(true)
    try {
      const blob = await employeeApi.exportCsv()
      const url = URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.href = url
      link.download = `employees-${new Date().toISOString().slice(0, 10)}.csv`
      document.body.appendChild(link)
      link.click()
      link.remove()
      URL.revokeObjectURL(url)
      success('Export ready', 'The employee directory CSV has been downloaded.')
    } catch (err) {
      error('Export failed', err instanceof ApiError ? err.message : 'Try again.')
    } finally {
      setIsExporting(false)
    }
  }

  const handleImport = async () => {
    if (!importFile || !importDepartmentId || !importDesignationId) {
      info('Import needs a file and defaults', 'Select a CSV plus a default department and designation.')
      return
    }

    try {
      const text = await importFile.text()
      const rows = parseEmployeeCsv(text)

      if (rows.length === 0) {
        error('Nothing to import', 'The CSV has a header row but no employee rows.')
        return
      }

      const payload = rows.map((row) =>
        toCreateEmployeePayload({
          ...emptyEmployeeForm(),
          ...row.values,
          employeeCode: row.values.employeeCode ?? '',
          departmentId: importDepartmentId,
          designationId: importDesignationId,
          createLogin: false,
          temporaryPassword: '',
        })
      )

      const result = await importEmployees.mutateAsync(payload)
      setImportResult({
        created: result.created,
        failed: result.failed,
        failures: result.failures.map((failure) => ({
          row: failure.row,
          message: failure.message,
        })),
      })

      if (result.created > 0) {
        success('Import finished', `${result.created} employees created.`)
      }
    } catch (err) {
      error('Import failed', err instanceof ApiError ? err.message : 'Check the CSV and try again.')
    }
  }

  const quickEmployee = quickView?.employee
  const pageHeader = (
    <div className="flex min-w-0 flex-col gap-3">
      <div className="flex flex-wrap items-center justify-between gap-2 pr-20">
        <h1 className="text-xl font-semibold tracking-tight text-text-strong">
          Employees
        </h1>

        <div className="flex flex-wrap items-center gap-2">
          {canCreate ? (
            <Button
              variant="outline"
              size="sm"
              onClick={() => {
                setImportResult(null)
                setImportFile(null)
                setImportOpen(true)
              }}
            >
              <FileUp className="mr-2 size-4" />
              Import
            </Button>
          ) : null}
          {canExport ? (
            <Button variant="outline" size="sm" onClick={handleExport} disabled={isExporting}>
              <Download className="mr-2 size-4" />
              {isExporting ? 'Exporting…' : 'Export'}
            </Button>
          ) : null}
          <div className="inline-flex items-center rounded-md border border-border bg-bg-card p-0.5" aria-label="Employee view mode">
            <button
              type="button"
              aria-label="Card view"
              title="Card view"
              aria-pressed={viewMode === 'grid'}
              onClick={() => setViewMode('grid')}
              className={cn(
                'grid size-7 place-items-center rounded-md transition-colors',
                viewMode === 'grid'
                  ? 'bg-text-strong text-bg-base'
                  : 'text-text-sub hover:text-text-strong'
              )}
            >
              <LayoutGrid className="size-4" />
            </button>
            <button
              type="button"
              aria-label="List view"
              title="List view"
              aria-pressed={viewMode === 'list'}
              onClick={() => setViewMode('list')}
              className={cn(
                'grid size-7 place-items-center rounded-md transition-colors',
                viewMode === 'list'
                  ? 'bg-text-strong text-bg-base'
                  : 'text-text-sub hover:text-text-strong'
              )}
            >
              <List className="size-4" />
            </button>
          </div>
        </div>
      </div>

      <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
        <div className="flex flex-wrap items-center gap-1.5" aria-label="Quick employee filters">
          {QUICK_FILTERS.map(({ label, status }) => (
            <button
              key={label}
              type="button"
              aria-pressed={activeQuickFilter === label}
              onClick={() => {
                setFilters((current) => ({ ...current, status }))
                setPage(1)
              }}
              className={cn(
                'rounded-full border px-3.5 py-1.5 text-xs font-medium transition-colors',
                activeQuickFilter === label
                  ? 'border-primary bg-primary-light text-primary'
                  : 'border-border bg-bg-card text-text-sub hover:bg-bg-card-hover hover:text-text-strong'
              )}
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
              placeholder="Search employees..."
              value={search}
              onChange={(event) => setSearch(event.target.value)}
            />
          </div>

          <Button
            variant="outline"
            aria-expanded={filtersOpen}
            aria-controls="employee-directory-filters"
            onClick={() => setFiltersOpen((open) => !open)}
            className="justify-center"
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
            <Button onClick={() => navigate({ to: '/employees/new' })}>
              <Plus className="mr-2 size-4" />
              New Employee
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
        {myDraft ? (
          <div className="flex flex-col gap-2 rounded-xl border border-primary/30 bg-primary/5 p-3 sm:flex-row sm:items-center sm:justify-between">
            <p className="text-xs text-text-strong">
              You have an unfinished employee draft saved on step {myDraft.currentStep}.
            </p>
            <Button
              size="sm"
              variant="outline"
              onClick={() =>
                navigate({ to: '/employees/new', search: { draft: myDraft.id } })
              }
            >
              Resume draft
            </Button>
          </div>
        ) : null}

        {filtersOpen ? (
          <EmployeeFilters
            values={filters}
            onChange={(patch) => {
              setFilters((current) => ({ ...current, ...patch }))
              setPage(1)
            }}
            onReset={() => {
              setFilters(emptyFilters)
              setSortBy('name')
              setDescending(false)
              setPage(1)
            }}
            departments={departments ?? []}
            designations={designations ?? []}
            managers={managerOptions?.items ?? []}
            sortBy={sortBy}
            descending={descending}
            onSortByChange={(value) => {
              setSortBy(value)
              setPage(1)
            }}
            onDescendingChange={() => {
              setDescending((value) => !value)
              setPage(1)
            }}
          />
        ) : null}

        {selected.size > 0 ? (
          <div className="flex flex-col gap-2 rounded-xl border border-border bg-bg-card p-3 sm:flex-row sm:items-center sm:justify-between">
            <p className="text-xs text-text-sub">
              {selected.size} employee{selected.size === 1 ? '' : 's'} selected
            </p>
            <div className="flex flex-wrap gap-2">
              {canUpdate ? (
                <>
                  <Button
                    size="sm"
                    variant="outline"
                    disabled={bulkAction.isPending}
                    onClick={() => runBulk('Activate')}
                  >
                    Activate
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    disabled={bulkAction.isPending}
                    onClick={() => runBulk('Deactivate')}
                  >
                    Deactivate
                  </Button>
                </>
              ) : null}
              {canArchive ? (
                <>
                  <Button
                    size="sm"
                    variant="outline"
                    disabled={bulkAction.isPending}
                    onClick={() => runBulk('Archive')}
                  >
                    Archive
                  </Button>
                  <Button
                    size="sm"
                    variant="ghost"
                    disabled={bulkAction.isPending}
                    onClick={() => runBulk('Restore')}
                  >
                    Restore
                  </Button>
                </>
              ) : null}
              <Button size="sm" variant="ghost" onClick={() => setSelected(new Set())}>
                Clear
              </Button>
            </div>
          </div>
        ) : null}

        {isError ? (
          <div className="rounded-2xl border border-border bg-bg-card p-10 text-center">
            <AlertTriangle className="mx-auto size-6 text-amber-500" />
            <p className="mt-2 text-sm font-medium text-text-strong">
              Could not load the directory
            </p>
            <p className="mt-1 text-xs text-text-sub">
              Check the API connection and try again.
            </p>
            <Button variant="outline" className="mt-3" onClick={() => refetch()}>
              Retry
            </Button>
          </div>
        ) : viewMode === 'grid' ? (
          <div className="grid min-w-0 grid-cols-1 gap-x-12 gap-y-10 sm:grid-cols-2 xl:grid-cols-3">
            {isLoading
              ? Array.from({ length: 6 }).map((_, index) => (
                  <div
                    key={index}
                    className="mx-auto h-[406px] w-full max-w-[300px] animate-pulse rounded-3xl border border-border bg-bg-card"
                  />
                ))
              : items.map((employee, index) => (
                  <EmployeeCard
                    key={employee.id}
                    employee={employee}
                    index={index}
                    selected={selected.has(employee.id)}
                    onToggle={() => toggleSelection(employee.id)}
                    onOpen={() => openProfile(employee)}
                    canUpdate={canUpdate}
                    canArchive={canArchive}
                    onActivate={() => runStatusChange(employee, 'Active')}
                    onDeactivate={() => runStatusChange(employee, 'Suspended')}
                    onArchive={() => setArchiveTarget(employee)}
                    onRestore={() => handleRestore(employee)}
                  />
                ))}

            {!isLoading && items.length === 0 ? (
              <div className="col-span-full rounded-2xl border border-dashed border-border bg-bg-card px-5 py-14 text-center">
                <Users className="mx-auto size-8 text-text-disabled" />
                <p className="mt-3 text-sm font-medium text-text-strong">No employees found</p>
                <p className="mt-1 text-xs text-text-sub">
                  Try a different search or clear the advanced filters.
                </p>
                {canCreate ? (
                  <Button className="mt-4" onClick={() => navigate({ to: '/employees/new' })}>
                    <Plus className="mr-2 size-4" />
                    Create the first employee
                  </Button>
                ) : null}
              </div>
            ) : null}
          </div>
        ) : (
          <EmployeeTable
            employees={items}
            isLoading={isLoading}
            selected={selected}
            onToggle={toggleSelection}
            onToggleAll={toggleAll}
            onOpen={openProfile}
            onQuickView={(employee) => setQuickViewId(employee.id)}
            canUpdate={canUpdate}
            canArchive={canArchive}
            onActivate={(employee) => runStatusChange(employee, 'Active')}
            onDeactivate={(employee) => runStatusChange(employee, 'Suspended')}
            onArchive={(employee) => setArchiveTarget(employee)}
            onRestore={handleRestore}
          />
        )}

        <div className="flex flex-col items-center justify-between gap-3 sm:flex-row">
          <p className="text-xs text-text-sub">
            Page {page} of {totalPages}
          </p>
          <div className="flex gap-2">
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

      {/* Quick preview */}
      <Dialog open={Boolean(quickViewId)} onOpenChange={(open) => !open && setQuickViewId(null)}>
        <DialogContent className="max-w-lg">
          <DialogHeader>
            <DialogTitle>Employee preview</DialogTitle>
            <DialogDescription>
              A quick look before opening the full employee workspace.
            </DialogDescription>
          </DialogHeader>

          {isQuickViewLoading || !quickEmployee ? (
            <div className="space-y-2 py-4">
              <div className="h-14 animate-pulse rounded-lg bg-bg-card-hover" />
              <div className="h-24 animate-pulse rounded-lg bg-bg-card-hover" />
            </div>
          ) : (
            <div className="space-y-4">
              <div className="flex items-center gap-3">
                <Avatar className="size-12">
                  {quickEmployee.photoUrl ? (
                    <AvatarImage src={quickEmployee.photoUrl} alt="" />
                  ) : null}
                  <AvatarFallback className="bg-primary/15 text-sm font-semibold text-primary">
                    {initials(quickEmployee.fullName)}
                  </AvatarFallback>
                </Avatar>
                <div className="min-w-0">
                  <p className="truncate text-sm font-semibold text-text-strong">
                    {quickEmployee.fullName}
                  </p>
                  <p className="text-[11px] text-text-soft">
                    {quickEmployee.employeeCode} · {quickEmployee.email}
                  </p>
                </div>
                <div className="ml-auto">
                  <EmployeeStatusBadge status={quickEmployee.status} />
                </div>
              </div>

              <div className="grid grid-cols-2 gap-3 rounded-xl border border-border bg-bg-surface p-3">
                {[
                  ['Department', quickEmployee.departmentName ?? '—'],
                  ['Designation', quickEmployee.designationTitle ?? '—'],
                  ['Manager', quickEmployee.managerName ?? '—'],
                  ['Joined', formatDate(quickEmployee.dateOfJoining)],
                  ['Phone', quickEmployee.phoneNumber],
                  [
                    'Location',
                    quickEmployee.workLocation ?? quickEmployee.officeLocation ?? '—',
                  ],
                ].map(([label, value]) => (
                  <div key={label}>
                    <p className="text-[10px] uppercase tracking-wide text-text-soft">{label}</p>
                    <p className="truncate text-xs text-text-strong">{value}</p>
                  </div>
                ))}
              </div>

              <div>
                <div className="mb-1 flex items-center justify-between text-[11px] text-text-sub">
                  <span>Profile completion</span>
                  <span>{quickEmployee.profileCompletion}%</span>
                </div>
                <div className="h-1.5 overflow-hidden rounded-full bg-bg-card-hover">
                  <div
                    className="h-full rounded-full bg-gradient-to-r from-emerald-500 to-sky-500"
                    style={{ width: `${quickEmployee.profileCompletion}%` }}
                  />
                </div>
              </div>

              <DialogFooter>
                <Button variant="outline" onClick={() => setQuickViewId(null)}>
                  Close
                </Button>
                <Button
                  onClick={() => {
                    const id = quickEmployee.id
                    setQuickViewId(null)
                    navigate({ to: '/employees/$employeeId', params: { employeeId: id } })
                  }}
                >
                  Open full profile
                </Button>
              </DialogFooter>
            </div>
          )}
        </DialogContent>
      </Dialog>

      {/* Archive confirmation */}
      <Dialog open={Boolean(archiveTarget)} onOpenChange={(open) => !open && setArchiveTarget(null)}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Archive employee</DialogTitle>
            <DialogDescription>
              {archiveTarget?.fullName} will leave the active directory. The record, history and
              documents are preserved and can be restored at any time.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-1.5">
            <Label htmlFor="archive-reason">Reason (optional)</Label>
            <Input
              id="archive-reason"
              value={archiveReason}
              onChange={(event) => setArchiveReason(event.target.value)}
              placeholder="Transferred, resigned, duplicate record…"
            />
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={() => setArchiveTarget(null)}>
              Cancel
            </Button>
            <Button
              variant="destructive"
              onClick={confirmArchive}
              disabled={archiveEmployee.isPending}
            >
              {archiveEmployee.isPending ? 'Archiving…' : 'Archive employee'}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* CSV import */}
      <Dialog open={importOpen} onOpenChange={setImportOpen}>
        <DialogContent className="max-w-xl">
          <DialogHeader>
            <DialogTitle>Import employees</DialogTitle>
            <DialogDescription>
              Upload a CSV with a header row. Supported columns: first name, last name, email,
              phone, employee code, job title, work location.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-3">
            <div className="space-y-1.5">
              <Label htmlFor="import-file">Employee CSV</Label>
              <input
                id="import-file"
                type="file"
                accept=".csv,text/csv"
                className="w-full rounded-md border border-input bg-background px-3 py-2 text-xs text-foreground file:mr-3 file:rounded file:border-0 file:bg-secondary file:px-2 file:py-1 file:text-[11px]"
                onChange={(event) => setImportFile(event.target.files?.[0] ?? null)}
              />
            </div>

            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
              <div className="space-y-1.5">
                <Label>Default department</Label>
                <select
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={importDepartmentId}
                  onChange={(event) => setImportDepartmentId(event.target.value)}
                >
                  <option value="">Select department</option>
                  {(departments ?? []).map((department) => (
                    <option key={department.id} value={department.id}>
                      {department.name}
                    </option>
                  ))}
                </select>
              </div>
              <div className="space-y-1.5">
                <Label>Default designation</Label>
                <select
                  className="h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground"
                  value={importDesignationId}
                  onChange={(event) => setImportDesignationId(event.target.value)}
                >
                  <option value="">Select designation</option>
                  {(designations ?? []).map((designation) => (
                    <option key={designation.id} value={designation.id}>
                      {designation.title}
                    </option>
                  ))}
                </select>
              </div>
            </div>

            {importResult ? (
              <div className="rounded-lg border border-border bg-bg-surface p-3">
                <div className="flex items-center justify-between">
                  <p className="text-xs text-text-strong">
                    {importResult.created} created · {importResult.failed} failed
                  </p>
                  <Badge variant={importResult.failed > 0 ? 'warning' : 'success'}>
                    {importResult.failed > 0 ? 'Review' : 'Complete'}
                  </Badge>
                </div>
                {importResult.failures.length > 0 ? (
                  <>
                    <Separator className="my-2" />
                    <ul className="max-h-32 space-y-1 overflow-y-auto">
                      {importResult.failures.map((failure) => (
                        <li key={failure.row} className="text-[11px] text-text-sub">
                          Row {failure.row}: {failure.message}
                        </li>
                      ))}
                    </ul>
                  </>
                ) : null}
              </div>
            ) : null}
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={() => setImportOpen(false)}>
              Close
            </Button>
            <Button
              onClick={handleImport}
              disabled={importEmployees.isPending || !importFile}
            >
              {importEmployees.isPending ? 'Importing…' : 'Import employees'}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  )
}
