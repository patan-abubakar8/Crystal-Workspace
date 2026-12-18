export const DEPARTMENT_STATUSES = ['Draft', 'Active', 'Inactive', 'Archived'] as const

export const DEPARTMENT_CATEGORIES = [
  'Engineering',
  'Product',
  'Design',
  'Operations',
  'Finance',
  'People',
  'Sales',
  'Marketing',
  'Support',
] as const

export function labelize(value: string): string {
  return value
    .replace(/([a-z])([A-Z])/g, '$1 $2')
    .replace(/[_-]/g, ' ')
    .replace(/\s+/g, ' ')
    .trim()
    .replace(/^./, (character) => character.toUpperCase())
}

export function formatDate(value?: string | null): string {
  if (!value) return '—'
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return '—'
  return date.toLocaleDateString(undefined, { year: 'numeric', month: 'short', day: 'numeric' })
}

export function formatDateTime(value?: string | null): string {
  if (!value) return '—'
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return '—'
  return date.toLocaleString(undefined, {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  })
}

export function initials(name: string): string {
  return name
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]?.toUpperCase() ?? '')
    .join('')
}

export function departmentStatusVariant(status: string): 'success' | 'warning' | 'info' | 'muted' {
  switch (status) {
    case 'Active':
      return 'success'
    case 'Inactive':
      return 'warning'
    case 'Draft':
      return 'info'
    default:
      return 'muted'
  }
}
