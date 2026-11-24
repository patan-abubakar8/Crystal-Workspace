import React, { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { Search, UsersRound } from 'lucide-react';
import { queryKeys } from '../../../core/api/queryClient';
import { Button, Card } from '../../../core/ui';
import { employeeApi } from '../../employees/api/employeeApi';

interface DepartmentEmployeesPageProps {
  departmentId: number;
}

const errorMessage = (error: unknown) =>
  error instanceof Error ? error.message : 'Something went wrong. Please try again.';

export const DepartmentEmployeesPage: React.FC<DepartmentEmployeesPageProps> = ({ departmentId }) => {
  const [search, setSearch] = useState('');
  const [status, setStatus] = useState('');
  const [page, setPage] = useState(1);
  const pageSize = 10;

  const filters = {
    department_id: departmentId,
    search_query: search.trim() || undefined,
    status: status || undefined,
    sort_by: 'name' as const,
    sort_dir: 'asc' as const,
    page,
    page_size: pageSize,
  };
  const employeesQuery = useQuery({
    queryKey: queryKeys.employees.list(filters),
    queryFn: () => employeeApi.listPaged(filters),
  });
  const employees = employeesQuery.data?.items ?? [];
  const total = employeesQuery.data?.total ?? 0;
  const totalPages = Math.max(1, employeesQuery.data?.total_page ?? 1);

  return (
    <div style={{ display: 'grid', gap: 'var(--space-4)' }}>
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', flexWrap: 'wrap', gap: 'var(--space-3)' }}>
        <div>
          <h2 className="section-title">Department employees</h2>
          <p className="form-hint">People currently assigned to this department.</p>
        </div>
        <span className="badge">{total} {total === 1 ? 'employee' : 'employees'}</span>
      </div>

      <div style={{ display: 'flex', gap: 'var(--space-3)', flexWrap: 'wrap' }}>
        <label style={{ position: 'relative', flex: '1 1 240px' }}>
          <Search
            size={16}
            aria-hidden="true"
            style={{ position: 'absolute', top: '50%', left: '0.75rem', transform: 'translateY(-50%)', color: 'var(--text-tertiary)' }}
          />
          <input
            className="form-control"
            value={search}
            onChange={(event) => {
              setSearch(event.target.value);
              setPage(1);
            }}
            placeholder="Search employees"
            aria-label="Search department employees"
            style={{ paddingLeft: '2.25rem' }}
          />
        </label>
        <select
          className="form-control"
          value={status}
          onChange={(event) => {
            setStatus(event.target.value);
            setPage(1);
          }}
          aria-label="Filter employees by status"
          style={{ width: 'auto', minWidth: '150px' }}
        >
          <option value="">All statuses</option>
          <option value="Active">Active</option>
          <option value="Probation">Probation</option>
          <option value="OnLeave">On leave</option>
          <option value="Inactive">Inactive</option>
        </select>
      </div>

      {employeesQuery.isLoading && (
        <div role="status" aria-live="polite" className="form-hint">Loading employees…</div>
      )}
      {employeesQuery.isError && (
        <div role="alert" className="form-error">
          Could not load department employees. {errorMessage(employeesQuery.error)}
          <Button size="small" variant="outline" onClick={() => employeesQuery.refetch()}>Try again</Button>
        </div>
      )}
      {employeesQuery.isSuccess && employees.length === 0 && (
        <div style={{ padding: 'var(--space-6) var(--space-3)', textAlign: 'center', color: 'var(--text-secondary)' }}>
          <UsersRound size={24} style={{ marginBottom: 'var(--space-2)' }} />
          <div>{search || status ? 'No employees match these filters.' : 'No employees are assigned to this department yet.'}</div>
        </div>
      )}
      {employees.length > 0 && (
        <Card style={{ padding: 0, overflow: 'hidden' }}>
          <div style={{ overflowX: 'auto' }}>
            <table className="data-table">
              <thead>
                <tr>
                  <th>Employee</th>
                  <th>Employee ID</th>
                  <th>Role</th>
                  <th>Status</th>
                  <th>Joined</th>
                </tr>
              </thead>
              <tbody>
                {employees.map((employee) => (
                  <tr key={employee.id}>
                    <td>
                      <div style={{ fontWeight: 600 }}>{employee.first_name} {employee.last_name}</div>
                      <div className="form-hint">{employee.email}</div>
                    </td>
                    <td>{employee.employee_code || `#${employee.id}`}</td>
                    <td>{employee.designation || employee.job_title || '—'}</td>
                    <td><span className="badge">{employee.status}</span></td>
                    <td>{new Date(employee.date_of_joining).toLocaleDateString()}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </Card>
      )}

      {totalPages > 1 && (
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 'var(--space-3)' }}>
          <span className="form-hint">Page {page} of {totalPages}</span>
          <div style={{ display: 'flex', gap: 'var(--space-2)' }}>
            <Button size="small" variant="outline" disabled={page <= 1} onClick={() => setPage((value) => value - 1)}>
              Previous
            </Button>
            <Button size="small" variant="outline" disabled={page >= totalPages} onClick={() => setPage((value) => value + 1)}>
              Next
            </Button>
          </div>
        </div>
      )}
    </div>
  );
};
