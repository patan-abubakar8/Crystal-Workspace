import { useEffect, useMemo, useState } from 'react'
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
import { useEmployeeDirectoryOptions } from '@/modules/employees'
import type { DepartmentDetail } from '../api/department.types'
import {
  departmentFormSchema,
  emptyDepartmentForm,
  toDepartmentPayload,
  type DepartmentFormValues,
} from '../api/department.schema'
import {
  useCreateDepartment,
  useNextDepartmentCode,
  useUpdateDepartment,
} from '../hooks/useDepartments'

const EMPLOYEE_FIELDS: {
  key: keyof DepartmentFormValues
  label: string
  hint: string
}[] = [
  { key: 'managerEmployeeId', label: 'Department head', hint: 'Accountable for the department' },
  { key: 'assistantManagerEmployeeId', label: 'Assistant head', hint: 'Deputy for the head' },
  { key: 'administratorEmployeeId', label: 'Administrator', hint: 'Handles department admin' },
  {
    key: 'reportingManagerEmployeeId',
    label: 'Reporting manager',
    hint: 'Escalation contact for the department',
  },
]

const inputClass =
  'h-10 w-full rounded-md border border-input bg-background px-3 text-xs text-foreground'

export function DepartmentFormDialog({
  open,
  onOpenChange,
  department,
}: {
  open: boolean
  onOpenChange: (open: boolean) => void
  department?: DepartmentDetail | null
}) {
  const { success, error } = useNotification()
  const isEdit = Boolean(department)

  const [values, setValues] = useState<DepartmentFormValues>(emptyDepartmentForm)
  const [errors, setErrors] = useState<Record<string, string>>({})

  const { data: employees } = useEmployeeDirectoryOptions(open)
  const { data: nextCode } = useNextDepartmentCode(open && !isEdit)

  const createDepartment = useCreateDepartment()
  const updateDepartment = useUpdateDepartment(department?.id ?? '')
  const isSaving = createDepartment.isPending || updateDepartment.isPending

  useEffect(() => {
    if (!open) return

    if (department) {
      setValues({
        name: department.name,
        code: department.code,
        description: department.description ?? '',
        category: department.category ?? '',
        status: department.status,
        managerEmployeeId: department.managerEmployeeId ?? '',
        assistantManagerEmployeeId: department.assistantManagerEmployeeId ?? '',
        administratorEmployeeId: department.administratorEmployeeId ?? '',
        reportingManagerEmployeeId: department.reportingManagerEmployeeId ?? '',
        location: department.location ?? '',
        officeLocation: department.officeLocation ?? '',
        costCenterCode: department.costCenterCode ?? '',
        email: department.email ?? '',
        contactNumber: department.contactNumber ?? '',
        effectiveFrom: department.effectiveFrom ?? '',
      })
    } else {
      setValues(emptyDepartmentForm())
    }

    setErrors({})
  }, [open, department])

  useEffect(() => {
    if (!open || isEdit || !nextCode?.code) return
    setValues((current) => (current.code === '' ? { ...current, code: nextCode.code } : current))
  }, [open, isEdit, nextCode])

  const employeeOptions = useMemo(() => employees?.items ?? [], [employees])

  const update = (key: keyof DepartmentFormValues, value: string) =>
    setValues((current) => ({ ...current, [key]: value }))

  const submit = async () => {
    const parsed = departmentFormSchema.safeParse(values)

    if (!parsed.success) {
      const next: Record<string, string> = {}
      parsed.error.issues.forEach((issue) => {
        const key = String(issue.path[0] ?? 'name')
        if (!next[key]) next[key] = issue.message
      })
      setErrors(next)
      return
    }

    setErrors({})
    const payload = toDepartmentPayload(parsed.data)

    try {
      if (department) {
        await updateDepartment.mutateAsync(payload)
        success('Department updated', `${payload.name} was saved.`)
      } else {
        await createDepartment.mutateAsync(payload)
        success('Department created', `${payload.name} is ready for staffing.`)
      }
      onOpenChange(false)
    } catch (err) {
      error(
        department ? 'Could not update department' : 'Could not create department',
        err instanceof ApiError ? err.message : 'Please review the form and try again.'
      )
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-h-[90vh] max-w-2xl overflow-y-auto">
        <DialogHeader>
          <DialogTitle>{isEdit ? 'Edit department' : 'New department'}</DialogTitle>
          <DialogDescription>
            Departments own headcount, leadership and the reporting structure. Leave the code blank
            to let the workspace assign the next one.
          </DialogDescription>
        </DialogHeader>

        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
          <div className="space-y-1.5 sm:col-span-2">
            <Label htmlFor="department-name">Name</Label>
            <Input
              id="department-name"
              value={values.name}
              onChange={(event) => update('name', event.target.value)}
              placeholder="Platform Engineering"
            />
            {errors.name ? <p className="text-[11px] text-rose-400">{errors.name}</p> : null}
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="department-code">Code</Label>
            <Input
              id="department-code"
              value={values.code}
              onChange={(event) => update('code', event.target.value)}
              placeholder="DEP-001"
            />
            {errors.code ? <p className="text-[11px] text-rose-400">{errors.code}</p> : null}
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="department-status">Status</Label>
            <select
              id="department-status"
              className={inputClass}
              value={values.status}
              onChange={(event) => update('status', event.target.value)}
            >
              <option value="Draft">Draft</option>
              <option value="Active">Active</option>
              <option value="Inactive">Inactive</option>
            </select>
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="department-category">Category</Label>
            <Input
              id="department-category"
              value={values.category}
              onChange={(event) => update('category', event.target.value)}
              placeholder="Engineering"
            />
          </div>

          {EMPLOYEE_FIELDS.map((field) => (
            <div key={field.key} className="space-y-1.5">
              <Label htmlFor={`department-${field.key}`}>{field.label}</Label>
              <select
                id={`department-${field.key}`}
                className={inputClass}
                value={values[field.key]}
                onChange={(event) => update(field.key, event.target.value)}
              >
                <option value="">Not assigned</option>
                {employeeOptions.map((employee) => (
                  <option key={employee.id} value={employee.id}>
                    {employee.fullName} · {employee.employeeCode}
                  </option>
                ))}
              </select>
              <p className="text-[11px] text-text-soft">{field.hint}</p>
            </div>
          ))}

          <div className="space-y-1.5 sm:col-span-2">
            <Label htmlFor="department-description">Description</Label>
            <textarea
              id="department-description"
              className="min-h-20 w-full rounded-md border border-input bg-background px-3 py-2 text-xs text-foreground"
              value={values.description}
              onChange={(event) => update('description', event.target.value)}
              placeholder="What this department owns and how it is measured."
            />
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="department-location">Location</Label>
            <Input
              id="department-location"
              value={values.location}
              onChange={(event) => update('location', event.target.value)}
              placeholder="Bengaluru"
            />
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="department-office">Office</Label>
            <Input
              id="department-office"
              value={values.officeLocation}
              onChange={(event) => update('officeLocation', event.target.value)}
              placeholder="Tower B, 4th floor"
            />
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="department-cost-center">Cost center</Label>
            <Input
              id="department-cost-center"
              value={values.costCenterCode}
              onChange={(event) => update('costCenterCode', event.target.value)}
              placeholder="CC-ENG-01"
            />
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="department-effective-from">Effective from</Label>
            <Input
              id="department-effective-from"
              type="date"
              value={values.effectiveFrom}
              onChange={(event) => update('effectiveFrom', event.target.value)}
            />
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="department-email">Group email</Label>
            <Input
              id="department-email"
              type="email"
              value={values.email}
              onChange={(event) => update('email', event.target.value)}
              placeholder="platform@acme.test"
            />
            {errors.email ? <p className="text-[11px] text-rose-400">{errors.email}</p> : null}
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="department-contact">Contact number</Label>
            <Input
              id="department-contact"
              value={values.contactNumber}
              onChange={(event) => update('contactNumber', event.target.value)}
              placeholder="+91 80 1234 5678"
            />
          </div>
        </div>

        <DialogFooter>
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            Cancel
          </Button>
          <Button onClick={submit} disabled={isSaving}>
            {isSaving ? 'Saving…' : isEdit ? 'Save changes' : 'Create department'}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
