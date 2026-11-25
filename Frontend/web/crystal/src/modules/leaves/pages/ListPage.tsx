import { useState } from 'react'
import { Button, Card, Badge, Avatar, Input } from '@/components/ui'
import { Plus, Calendar, MoreVertical } from 'lucide-react'

const MOCK_LEAVES = [
  { id: 1, employee: 'John Doe', type: 'Annual Leave', startDate: '2026-12-01', endDate: '2026-12-05', status: 'Approved' },
  { id: 2, employee: 'Jane Smith', type: 'Sick Leave', startDate: '2026-11-20', endDate: '2026-11-22', status: 'Pending' },
  { id: 3, employee: 'Bob Wilson', type: 'Casual Leave', startDate: '2026-11-15', endDate: '2026-11-15', status: 'Approved' },
  { id: 4, employee: 'Alice Brown', type: 'Maternity Leave', startDate: '2026-12-10', endDate: '2027-02-10', status: 'Approved' },
]

export default function LeavesListPage() {
  const [search, setSearch] = useState('')

  return (
    <div className="p-6">
      {/* Header */}
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-2xl font-bold">Leaves</h1>
          <p className="text-text-sub text-sm mt-1">
            Manage leave requests and track employee attendance.
          </p>
        </div>
        <Button>
          <Plus className="size-4 mr-2" />
          New Request
        </Button>
      </div>

      {/* Filters */}
      <div className="flex items-center gap-4 mb-6">
        <div className="relative flex-1 max-w-md">
          <Input.Wrapper className="pl-9">
            <Input.Input
              placeholder="Search employee..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </Input.Wrapper>
        </div>
        <div className="flex gap-2">
          <Button variant="secondary">Pending</Button>
          <Button variant="secondary">Approved</Button>
          <Button variant="secondary">Rejected</Button>
        </div>
      </div>

      {/* List */}
      <div className="space-y-3">
        {MOCK_LEAVES.filter(l => l.employee.toLowerCase().includes(search.toLowerCase())).map((leave) => (
          <Card.Root key={leave.id} hover>
            <Card.Body>
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-4">
                  <Avatar.Root size="md">
                    <Avatar.Fallback>{leave.employee.slice(0, 2)}</Avatar.Fallback>
                  </Avatar.Root>
                  <div>
                    <h3 className="font-semibold">{leave.employee}</h3>
                    <p className="text-xs text-text-sub">{leave.type}</p>
                    <div className="flex items-center gap-2 mt-1">
                      <Calendar className="size-3 text-text-soft" />
                      <span className="text-xs text-text-sub">
                        {leave.startDate} → {leave.endDate}
                      </span>
                    </div>
                  </div>
                </div>
                <Badge variant={leave.status === 'Approved' ? 'green' : leave.status === 'Pending' ? 'yellow' : 'red'}>
                  {leave.status}
                </Badge>
              </div>
            </Card.Body>
          </Card.Root>
        ))}
      </div>
    </div>
  )
}
