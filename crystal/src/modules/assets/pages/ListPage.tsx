import { useState } from 'react'
import { Button, Card, Badge, Avatar, Input } from '@/components/ui'
import { Plus, Search, MoreVertical } from 'lucide-react'

const MOCK_ASSETS = [
  { id: 1, name: 'MacBook Pro M3', category: 'Electronics', assignedTo: 'John Doe', status: 'Available' },
  { id: 2, name: 'Dell Monitor 27"', category: 'Electronics', assignedTo: 'Jane Smith', status: 'In Use' },
  { id: 3, name: 'Office Chair', category: 'Furniture', assignedTo: '', status: 'Available' },
  { id: 4, name: 'Keyboard Logitech', category: 'Electronics', assignedTo: 'Bob Wilson', status: 'In Use' },
  { id: 5, name: 'Headset Sony', category: 'Electronics', assignedTo: '', status: 'Maintenance' },
]

export default function AssetsListPage() {
  const [search, setSearch] = useState('')

  return (
    <div className="p-6">
      {/* Header */}
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-2xl font-bold">Assets</h1>
          <p className="text-text-sub text-sm mt-1">
            Track and manage company assets across all departments.
          </p>
        </div>
        <Button>
          <Plus className="size-4 mr-2" />
          Add Asset
        </Button>
      </div>

      {/* Filters & Search */}
      <div className="flex items-center gap-4 mb-6">
        <div className="relative flex-1 max-w-md">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 size-4 text-text-soft" />
          <Input.Wrapper className="pl-9">
            <Input.Input
              placeholder="Search assets..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </Input.Wrapper>
        </div>
      </div>

      {/* Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
        {MOCK_ASSETS.filter(a => a.name.toLowerCase().includes(search.toLowerCase())).map((asset) => (
          <Card.Root key={asset.id} hover>
            <Card.Body>
              <div className="flex items-start justify-between mb-3">
                <div className="w-10 h-10 rounded-lg bg-bg-card-hover flex items-center justify-center text-2xl">
                  💻
                </div>
                <Badge variant={asset.status === 'Available' ? 'green' : asset.status === 'In Use' ? 'blue' : 'orange'}>
                  {asset.status}
                </Badge>
              </div>
              <h3 className="font-semibold mb-1">{asset.name}</h3>
              <p className="text-xs text-text-sub mb-3">{asset.category}</p>
              <div className="flex items-center justify-between mt-auto">
                <div className="flex items-center gap-2">
                  <Avatar.Root size="sm">
                    <Avatar.Fallback>{asset.assignedTo ? asset.assignedTo.slice(0, 2) : '?'}</Avatar.Fallback>
                  </Avatar.Root>
                  <span className="text-xs text-text-sub truncate max-w-[100px]">
                    {asset.assignedTo || 'Unassigned'}
                  </span>
                </div>
                <Button variant="ghost" size="icon" className="!p-1">
                  <MoreVertical className="size-4" />
                </Button>
              </div>
            </Card.Body>
          </Card.Root>
        ))}
      </div>
    </div>
  )
}
