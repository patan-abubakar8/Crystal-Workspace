import { useEffect, useState } from 'react'
import {
  Button,
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@/components/ui'
import { ApiError } from '@/core/api/client'
import { useNotification } from '@/core/context/NotificationContext'
import { useUpdateEmployee } from '../hooks/useEmployees'
import type {
  EmployeeDepartment,
  EmployeeDetail,
  EmployeeDesignation,
  EmployeeDirectoryItem,
  EmployeeFormValues,
} from '../api/employee.types'
import { createEmployeeSchema, validateStep } from '../api/employee.schema'
import { EmployeeForm } from './EmployeeForm'
import {
  employeeToFormValues,
  toUpdateEmployeePayload,
} from '../utils/employee.helpers'

interface EditEmployeeDialogProps {
  employee: EmployeeDetail
  open: boolean
  onOpenChange: (open: boolean) => void
  departments: EmployeeDepartment[]
  designations: EmployeeDesignation[]
  managers: EmployeeDirectoryItem[]
  onSaved: () => void
}

export function EditEmployeeDialog({
  employee,
  open,
  onOpenChange,
  departments,
  designations,
  managers,
  onSaved,
}: EditEmployeeDialogProps) {
  const { success, error } = useNotification()
  const updateEmployee = useUpdateEmployee(employee.id)
  const [values, setValues] = useState<EmployeeFormValues>(() =>
    employeeToFormValues(employee)
  )
  const [errors, setErrors] = useState<Record<string, string>>({})

  useEffect(() => {
    if (open) {
      setValues(employeeToFormValues(employee))
      setErrors({})
    }
  }, [open, employee])

  const handleSubmit = async () => {
    const result = validateStep(createEmployeeSchema, values)
    if (!result.success) {
      setErrors(result.errors)
      return
    }
    setErrors({})

    try {
      await updateEmployee.mutateAsync(toUpdateEmployeePayload(values))
      success('Employee updated', 'The profile and audit history were updated.')
      onOpenChange(false)
      onSaved()
    } catch (err) {
      error('Could not update employee', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-w-4xl">
        <DialogHeader>
          <DialogTitle>Edit employee</DialogTitle>
          <DialogDescription>
            Changes are recorded in the employee activity history. Use the profile tabs to manage
            documents and emergency contacts.
          </DialogDescription>
        </DialogHeader>

        <div className="max-h-[62vh] overflow-y-auto pr-1">
          <EmployeeForm
            values={values}
            errors={errors}
            onChange={(patch) => setValues((current) => ({ ...current, ...patch }))}
            departments={departments}
            designations={designations}
            managers={managers}
            section="all"
            mode="edit"
            employeeId={employee.id}
          />
        </div>

        <DialogFooter>
          <Button
            variant="outline"
            onClick={() => onOpenChange(false)}
            disabled={updateEmployee.isPending}
          >
            Cancel
          </Button>
          <Button onClick={handleSubmit} disabled={updateEmployee.isPending}>
            {updateEmployee.isPending ? 'Saving…' : 'Save changes'}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
