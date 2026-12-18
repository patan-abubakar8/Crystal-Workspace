import { useEffect, useMemo, useRef, useState } from 'react'
import { useNavigate, useSearch } from '@tanstack/react-router'
import { ArrowLeft, ArrowRight, AlertTriangle, Check, Loader2, Save, ShieldAlert } from 'lucide-react'
import { Badge, Button, Card, CardContent, Separator } from '@/components/ui'
import { cn } from '@/lib/utils'
import { ApiError } from '@/core/api/client'
import { useNotification } from '@/core/context/NotificationContext'
import { usePermissions } from '@/core/context/PermissionContext'
import type { EmployeeFormValues } from '../api/employee.types'
import { employeeApi } from '../api/employee.api'
import { createEmployeeSchema, personalStepSchema, employmentStepSchema, validateStep } from '../api/employee.schema'
import {
  useCreateEmployee,
  useDeleteDraft,
  useDepartments,
  useDesignations,
  useEmployeeDirectoryOptions,
  useEmployeeDraft,
  useNextEmployeeCode,
  useSaveDraft,
} from '../hooks/useEmployees'
import { EmployeeForm } from '../components/EmployeeForm'
import { emptyEmployeeForm, toCreateEmployeePayload } from '../utils/employee.helpers'

const STEPS = [
  { id: 1, title: 'Personal information', description: 'Identity, contact and emergency details' },
  { id: 2, title: 'Employment information', description: 'Role, reporting line and work setup' },
] as const

function CompletionMeter({ values }: { values: EmployeeFormValues }) {
  const completion = useMemo(() => {
    const checks = [
      values.firstName,
      values.lastName,
      values.email,
      values.phoneNumber,
      values.dateOfBirth,
      values.departmentId,
      values.designationId,
      values.dateOfJoining,
      values.managerId,
      values.workLocation,
      values.address,
      values.emergencyContactName,
    ]
    return Math.round((checks.filter((value) => value.trim() !== '').length / checks.length) * 100)
  }, [values])

  return (
    <div className="rounded-xl border border-border bg-bg-surface p-3">
      <div className="flex items-center justify-between text-[11px] text-text-sub">
        <span>Profile completion</span>
        <span className="font-semibold text-text-strong">{completion}%</span>
      </div>
      <div className="mt-2 h-1.5 overflow-hidden rounded-full bg-bg-card-hover">
        <div
          className="h-full rounded-full bg-gradient-to-r from-emerald-500 to-sky-500"
          style={{ width: `${completion}%` }}
        />
      </div>
      <p className="mt-2 text-[11px] text-text-soft">
        You can complete the remaining details at any time from the employee profile.
      </p>
    </div>
  )
}

export default function CreateEmployeePage() {
  const navigate = useNavigate()
  const search = useSearch({ strict: false }) as { draft?: string }
  const { can } = usePermissions()
  const { success, error, info } = useNotification()

  const canCreate = can('employees', 'create')

  const [values, setValues] = useState<EmployeeFormValues>(emptyEmployeeForm)
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [step, setStep] = useState<1 | 2>(1)
  const [draftId, setDraftId] = useState<string | undefined>(search.draft)
  const [duplicate, setDuplicate] = useState<{ employeeId?: string | null; fullName?: string | null } | null>(null)
  const restored = useRef(false)

  const { data: departments } = useDepartments(canCreate)
  const { data: designations } = useDesignations(canCreate)
  const { data: managers } = useEmployeeDirectoryOptions(canCreate)
  const { data: nextCode } = useNextEmployeeCode(canCreate)
  const { data: draft } = useEmployeeDraft(search.draft)

  const createEmployee = useCreateEmployee()
  const saveDraft = useSaveDraft()
  const deleteDraft = useDeleteDraft()

  useEffect(() => {
    if (!draft || restored.current) return
    restored.current = true

    try {
      const parsed = JSON.parse(draft.dataJson) as Partial<EmployeeFormValues>
      setValues((current) => ({ ...current, ...parsed, temporaryPassword: '' }))
      setStep(draft.currentStep === 2 ? 2 : 1)
      setDraftId(draft.id)
    } catch {
      info('Draft could not be restored', 'The saved draft data is not readable. Starting fresh.')
    }
  }, [draft, info])

  const onChange = (patch: Partial<EmployeeFormValues>) => {
    setValues((current) => ({ ...current, ...patch }))
    setErrors((current) => {
      const next = { ...current }
      Object.keys(patch).forEach((key) => delete next[key])
      return next
    })
  }

  const checkDuplicate = async () => {
    if (!values.email.trim()) return
    try {
      const result = await employeeApi.checkDuplicate(values.email.trim())
      setDuplicate(result.hasDuplicate ? result : null)
    } catch {
      setDuplicate(null)
    }
  }

  const persistDraft = async () => {
    try {
      const saved = await saveDraft.mutateAsync({
        draftId,
        step,
        dataJson: JSON.stringify({ ...values, temporaryPassword: '' }),
      })
      setDraftId(saved.id)
      success('Draft saved', 'Resume it any time from the employee directory.')
      if (!draftId) {
        navigate({ to: '/employees/new', search: { draft: saved.id }, replace: true })
      }
    } catch (err) {
      error('Could not save draft', err instanceof ApiError ? err.message : 'Try again.')
    }
  }

  const goNext = () => {
    const result = validateStep(personalStepSchema, values)
    if (!result.success) {
      setErrors(result.errors)
      return
    }
    setErrors({})
    setStep(2)
  }

  const submit = async () => {
    const personalResult = validateStep(personalStepSchema, values)
    const result = validateStep(createEmployeeSchema, values)

    if (!personalResult.success || !result.success) {
      setErrors(result.success ? personalResult.errors : result.errors)
      setStep(personalResult.success ? 2 : 1)
      return
    }

    try {
      const employee = await createEmployee.mutateAsync(toCreateEmployeePayload(values))

      if (values.emergencyContactName.trim() && values.emergencyContactPhone.trim()) {
        try {
          await employeeApi.upsertEmergencyContact(employee.id, {
            name: values.emergencyContactName.trim(),
            relationship: values.emergencyContactRelationship.trim() || 'Contact',
            phoneNumber: values.emergencyContactPhone.trim(),
            email: values.emergencyContactEmail.trim() || null,
          })
        } catch {
          info(
            'Emergency contact not saved',
            'The employee was created. Add the emergency contact from the Personal tab.'
          )
        }
      }

      if (draftId) {
        await deleteDraft.mutateAsync(draftId).catch(() => undefined)
      }

      success('Employee created', `${employee.fullName} (${employee.employeeCode}) is ready.`)
      navigate({ to: '/employees/$employeeId', params: { employeeId: employee.id } })
    } catch (err) {
      error(
        'Could not create employee',
        err instanceof ApiError ? err.message : 'Check the form and try again.'
      )
    }
  }

  if (!canCreate) {
    return (
      <div className="p-4 md:p-6">
        <div className="mx-auto max-w-lg rounded-2xl border border-border bg-bg-card p-8 text-center">
          <ShieldAlert className="mx-auto size-6 text-amber-500" />
          <h1 className="mt-3 text-sm font-semibold text-text-strong">
            You cannot create employees
          </h1>
          <p className="mt-1 text-xs text-text-sub">
            Your role does not include the <code>employees.create</code> permission. Ask a workspace
            administrator for access.
          </p>
          <Button variant="outline" className="mt-4" onClick={() => navigate({ to: '/employees' })}>
            Back to directory
          </Button>
        </div>
      </div>
    )
  }

  return (
    <div className="p-4 md:p-6">
      <div className="mx-auto max-w-6xl space-y-4">
        <div className="flex items-start justify-between gap-3">
          <div>
            <Button
              variant="ghost"
              size="sm"
              className="mb-1 -ml-2 text-text-sub"
              onClick={() => navigate({ to: '/employees' })}
            >
              <ArrowLeft className="mr-1.5 size-4" />
              Employee directory
            </Button>
            <h1 className="text-lg font-semibold tracking-tight text-text-strong">
              Create employee
            </h1>
            <p className="mt-1 text-xs text-text-sub">
              Build the workforce identity once. Attendance, leave, projects, assets and payroll all
              reference this record.
            </p>
          </div>
          <Badge variant="outline">{nextCode ? `Next ID ${nextCode.employeeCode}` : 'Auto ID'}</Badge>
        </div>

        <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_280px]">
          <Card>
            <CardContent className="p-5">
              <ol className="mb-5 flex flex-col gap-3 sm:flex-row sm:items-center">
                {STEPS.map((entry, index) => {
                  const isActive = step === entry.id
                  const isComplete = step > entry.id
                  return (
                    <li key={entry.id} className="flex flex-1 items-center gap-3">
                      <span
                        className={cn(
                          'grid size-7 shrink-0 place-items-center rounded-full border text-[11px] font-semibold',
                          isActive
                            ? 'border-primary bg-primary text-primary-foreground'
                            : isComplete
                              ? 'border-emerald-500/40 bg-emerald-500/15 text-emerald-500'
                              : 'border-border text-text-soft'
                        )}
                      >
                        {isComplete ? <Check className="size-3.5" /> : entry.id}
                      </span>
                      <div className="min-w-0">
                        <p
                          className={cn(
                            'truncate text-xs font-medium',
                            isActive ? 'text-text-strong' : 'text-text-sub'
                          )}
                        >
                          {entry.title}
                        </p>
                        <p className="truncate text-[10px] text-text-soft">{entry.description}</p>
                      </div>
                      {index < STEPS.length - 1 ? (
                        <Separator className="hidden flex-1 sm:block" />
                      ) : null}
                    </li>
                  )
                })}
              </ol>

              <EmployeeForm
                values={values}
                errors={errors}
                onChange={onChange}
                departments={departments ?? []}
                designations={designations ?? []}
                managers={managers?.items ?? []}
                section={step === 1 ? 'personal' : 'employment'}
                mode="create"
                employeeId={undefined}
              />

              <div className="mt-5 flex flex-col gap-2 border-t border-border pt-4 sm:flex-row sm:items-center sm:justify-between">
                <div className="flex gap-2">
                  {step === 2 ? (
                    <Button variant="outline" onClick={() => setStep(1)}>
                      <ArrowLeft className="mr-1.5 size-4" />
                      Back
                    </Button>
                  ) : null}
                  <Button
                    variant="ghost"
                    onClick={persistDraft}
                    disabled={saveDraft.isPending}
                  >
                    {saveDraft.isPending ? (
                      <Loader2 className="mr-1.5 size-4 animate-spin" />
                    ) : (
                      <Save className="mr-1.5 size-4" />
                    )}
                    Save as draft
                  </Button>
                </div>

                <div className="flex gap-2">
                  {step === 1 ? (
                    <Button onClick={goNext}>
                      Save and continue
                      <ArrowRight className="ml-1.5 size-4" />
                    </Button>
                  ) : (
                    <Button onClick={submit} disabled={createEmployee.isPending}>
                      {createEmployee.isPending ? (
                        <Loader2 className="mr-1.5 size-4 animate-spin" />
                      ) : null}
                      {createEmployee.isPending ? 'Creating…' : 'Create employee'}
                    </Button>
                  )}
                </div>
              </div>
            </CardContent>
          </Card>

          <div className="space-y-3">
            <CompletionMeter values={values} />

            <div className="rounded-xl border border-border bg-bg-card p-4">
              <p className="text-xs font-semibold text-text-strong">Good to know</p>
              <ul className="mt-2 space-y-2 text-[11px] leading-relaxed text-text-sub">
                <li>· The employee ID is generated automatically when left blank.</li>
                <li>· Work email and employee ID are unique inside the workspace.</li>
                <li>· Drafts are private until an employee record is created.</li>
                <li>· Enabling login creates a workspace account with the Employee role.</li>
              </ul>
            </div>

            {values.email.trim() ? (
              <div className="rounded-xl border border-border bg-bg-card p-4">
                <p className="text-xs font-semibold text-text-strong">Duplicate check</p>
                <Button
                  variant="outline"
                  size="sm"
                  className="mt-2 w-full"
                  onClick={checkDuplicate}
                >
                  Check work email
                </Button>
                {duplicate ? (
                  <div className="mt-2 flex items-start gap-2 rounded-lg border border-amber-500/30 bg-amber-500/10 p-2 text-[11px] text-amber-600">
                    <AlertTriangle className="mt-0.5 size-3.5 shrink-0" />
                    <span>
                      {duplicate.fullName ?? 'An employee'} already uses this email.
                      {duplicate.employeeId ? (
                        <button
                          type="button"
                          className="ml-1 font-semibold underline"
                          onClick={() =>
                            navigate({
                              to: '/employees/$employeeId',
                              params: { employeeId: duplicate.employeeId! },
                            })
                          }
                        >
                          Open record
                        </button>
                      ) : null}
                    </span>
                  </div>
                ) : (
                  <p className="mt-2 text-[11px] text-text-soft">
                    Run a check before saving to avoid a duplicate record.
                  </p>
                )}
              </div>
            ) : null}
          </div>
        </div>
      </div>
    </div>
  )
}
