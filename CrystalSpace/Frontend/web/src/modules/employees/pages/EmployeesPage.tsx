import React, { useEffect, useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { ApiError } from '../../../core/api/client';
import { employeeApi } from '../api/employeeApi';
import { employeeDraftApi } from '../api/employeeDraftApi';
import { departmentApi } from '../../departments/api/departmentApi';
import { queryKeys } from '../../../core/api/queryClient';
import { useNotification } from '../../../core/context/NotificationContext';
import { usePermissions } from '../../../core/context/PermissionContext';
import { attendanceApi } from '../../attendance/api/attendanceApi';
import { leaveApi } from '../../leaves/api/leaveApi';
import { Avatar, Badge, BodyText, Button as DsButton, Caption, Card as DsCard, Heading, Tabs } from '../../../design-system';
import type { DraftSubmitResult, Employee } from '../../../types';
import { EmployeeDetailDrawer } from '../components/EmployeeDetailDrawer';
import { DraftsPanel } from '../components/DraftsPanel';
import { EmployeeOnboardingWizard } from '../components/onboarding/EmployeeOnboardingWizard';
import {
    Users,
    Search,
    Plus,
    Eye,
    Trash2,
    UserCheck,
    AlertCircle,
    CheckCircle2,
    Copy,
    LayoutGrid,
    Rows3,
    Mail,
    BriefcaseBusiness,
    MapPin,
    CalendarDays,
    ArrowLeft,
} from 'lucide-react';
import './EmployeesPage.css';

interface EmployeesPageProps {
    isAddModalOpen?: boolean;
    onCloseAddModal?: () => void;
}

type View = 'directory' | 'drafts' | 'wizard';
type EmployeeLayout = 'cards' | 'widecards';

export const EmployeesPage: React.FC<EmployeesPageProps> = ({
    isAddModalOpen,
    onCloseAddModal,
}) => {
    const queryClient = useQueryClient();
    const { success, error } = useNotification();
    const { can } = usePermissions();

    const [view, setView] = useState<View>('directory');
    const [activeDraftId, setActiveDraftId] = useState<number | null>(null);
    const [submitResult, setSubmitResult] = useState<DraftSubmitResult | null>(null);
    const [selectedEmployeeId, setSelectedEmployeeId] = useState<number | null>(null);
    const [selectedEmployee, setSelectedEmployee] = useState<Employee | null>(null);
    const [employeeLayout, setEmployeeLayout] = useState<EmployeeLayout>('cards');
    const [filtersOpen, setFiltersOpen] = useState(false);

    const [searchQuery, setSearchQuery] = useState('');
    const [selectedDeptId, setSelectedDeptId] = useState<number | undefined>(undefined);
    const [statusFilter, setStatusFilter] = useState('');
    const [designationFilter, setDesignationFilter] = useState('');
    const [sort, setSort] = useState('name-asc');
    const [page, setPage] = useState(1);

    const canStartOnboarding =
        can('employees', 'create') || can('employees-drafts', 'create');
    const canViewDrafts = can('employees-drafts', 'view') || can('employees', 'create');

    const { data: departments = [] } = useQuery({
        queryKey: queryKeys.departments.all,
        queryFn: departmentApi.list,
    });

    const { data: allEmployees = [] } = useQuery({
        queryKey: queryKeys.employees.list({ scope: 'filter-options' }),
        queryFn: () => employeeApi.list({ page_size: 100 }),
    });

    const designations = Array.from(new Set(allEmployees.map((e) => e.designation).filter(Boolean))).sort();

    const [sortBy, sortDir] = sort.split('-') as [
        'name' | 'employee_code' | 'joining_date' | 'department',
        'asc' | 'desc',
    ];

    const { data: employeePage, isLoading } = useQuery({
        queryKey: queryKeys.employees.list({
            department_id: selectedDeptId,
            search_query: searchQuery,
            status: statusFilter,
            designation: designationFilter,
            sort_by: sortBy,
            sort_dir: sortDir,
            page,
        }),
        queryFn: () =>
            employeeApi.listPaged({
                department_id: selectedDeptId,
                search_query: searchQuery || undefined,
                status: statusFilter || undefined,
                designation: designationFilter || undefined,
                sort_by: sortBy,
                sort_dir: sortDir,
                page,
                page_size: 10,
            }),
        enabled: view === 'directory',
    });

    const employees = employeePage?.items ?? [];
    const totalPages = employeePage?.total_page ?? 1;

    const controlStyle = {
        height: '44px',
        borderRadius: '10px',
        border: '1px solid var(--border-default)',
        background: 'var(--bg-surface)',
        color: 'var(--text-primary)',
        fontSize: '0.95rem',
        lineHeight: '1.2',
        boxSizing: 'border-box' as const,
    };

    useEffect(() => {
        setPage(1);
    }, [searchQuery, selectedDeptId, statusFilter, designationFilter, sort]);

    // Starting from the dashboard button opens a fresh draft
    const startMutation = useMutation({
        mutationFn: () => employeeDraftApi.create(),
        onSuccess: (res) => {
            setActiveDraftId(res.draft.id);
            setSubmitResult(null);
            setView('wizard');
            queryClient.invalidateQueries({ queryKey: queryKeys.employeeDrafts.all });
            onCloseAddModal?.();
        },
        onError: (err: { message?: string }) =>
            error('Could not start onboarding', err.message ?? 'Please try again.'),
    });

    useEffect(() => {
        if (isAddModalOpen) {
            if (canStartOnboarding) startMutation.mutate();
            else onCloseAddModal?.();
        }
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [isAddModalOpen]);

    const deactivateMutation = useMutation({
        mutationFn: (id: number) => employeeApi.delete(id),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: queryKeys.employees.all });
            queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.stats });
            success('Employee deactivated', 'The employee is now inactive and has been removed from active assignments.');
        },
        onError: (err: { message?: string }) => error('Deactivation failed', err.message ?? 'Failed to deactivate employee'),
    });

    const handleDelete = (emp: Employee) => {
        if (confirm(`Deactivate ${emp.first_name} ${emp.last_name}? Their application account will also be disabled.`)) {
            deactivateMutation.mutate(emp.id);
        }
    };

    const handleSubmitted = (result: DraftSubmitResult) => {
        setSubmitResult(result);
        setActiveDraftId(null);
        setView('directory');
        setPage(1);
        queryClient.invalidateQueries({ queryKey: queryKeys.employees.all });
        queryClient.invalidateQueries({ queryKey: queryKeys.employeeDrafts.all });
        queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.stats });
        success('Employee created', `${result.employee_code} was created successfully.`);
    };

    if (view === 'wizard' && activeDraftId) {
        return (
            <EmployeeOnboardingWizard
                draftId={activeDraftId}
                onExit={() => {
                    setActiveDraftId(null);
                    setView('drafts');
                    queryClient.invalidateQueries({ queryKey: queryKeys.employeeDrafts.all });
                }}
                onSubmitted={handleSubmitted}
            />
        );
    }

    if (selectedEmployee) {
        return (
            <EmployeeProfilePage
                employee={selectedEmployee}
                onBack={() => setSelectedEmployee(null)}
            />
        );
    }

    return (
        <div style={{ display: 'flex', flexDirection: 'column', gap: '1.25rem', height: '100%' }}>
            {submitResult && (
                <div
                    className="card"
                    style={{
                        padding: '0.9rem 1.1rem',
                        borderColor: 'var(--color-success)',
                        background: 'var(--color-success-bg)',
                        display: 'flex',
                        gap: '0.75rem',
                        alignItems: 'flex-start',
                    }}
                >
                    <CheckCircle2 size={18} color="var(--color-success)" />
                    <div style={{ flex: 1, fontSize: '0.8125rem' }}>
                        <div>
                            Employee <strong style={{ fontWeight: 500 }}>{submitResult.employee_code}</strong> created
                            {submitResult.account_provisioned ? ' with an application account.' : '.'}
                        </div>
                        {submitResult.temporary_password && (
                            <div style={{ marginTop: '0.25rem', color: 'var(--text-secondary)' }}>
                                Temporary password (shown once):{' '}
                                <code style={{ fontFamily: 'monospace' }}>{submitResult.temporary_password}</code>{' '}
                                <button
                                    className="btn-link"
                                    style={{ fontSize: '0.75rem' }}
                                    onClick={() => navigator.clipboard?.writeText(submitResult.temporary_password!)}
                                >
                                    <Copy size={11} /> copy
                                </button>
                            </div>
                        )}
                    </div>
                    <button className="btn btn-ghost btn-sm" onClick={() => setSubmitResult(null)}>
                        Dismiss
                    </button>
                </div>
            )}

            {/* Page Header Bar (Outside content container, directly on Canvas) */}
            <div
                style={{
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'space-between',
                    gap: '1rem',
                    flexWrap: 'wrap',
                    marginBottom: '0.25rem',
                }}
            >
                <h1
                    style={{
                        margin: 0,
                        fontSize: '1.5rem',
                        fontWeight: 600,
                        letterSpacing: '-0.02em',
                        color: 'var(--text-primary)',
                    }}
                >
                    Employees
                </h1>

                <div style={{ display: 'flex', alignItems: 'center', gap: '0.65rem', flexWrap: 'wrap', marginLeft: 'auto' }}>
                    <div style={{ position: 'relative', width: '300px', maxWidth: '100%', height: '36px' }}>
                        <Search
                            size={15}
                            style={{ position: 'absolute', left: '0.85rem', top: '50%', transform: 'translateY(-50%)', color: 'var(--text-tertiary)' }}
                        />
                        <input
                            id="input-employee-search"
                            type="text"
                            placeholder="Search by name, email, or employee code…"
                            value={searchQuery}
                            onChange={(e) => setSearchQuery(e.target.value)}
                            style={{
                                width: '100%',
                                height: '36px',
                                paddingLeft: '2.4rem',
                                paddingRight: '0.8rem',
                                borderRadius: '8px',
                                border: '1px solid var(--border-default)',
                                background: 'var(--bg-surface)',
                                fontSize: '0.8125rem',
                                color: 'var(--text-primary)',
                                outline: 'none',
                                boxSizing: 'border-box',
                            }}
                        />
                    </div>

                    <button
                        type="button"
                        aria-expanded={filtersOpen}
                        aria-controls="employee-filters-panel"
                        onClick={() => setFiltersOpen((open) => !open)}
                        style={{
                            height: '36px',
                            padding: '0 0.95rem',
                            borderRadius: '8px',
                            border: '1px solid var(--border-default)',
                            background: filtersOpen ? 'var(--bg-muted)' : 'var(--bg-surface)',
                            color: 'var(--text-primary)',
                            fontSize: '0.8125rem',
                            fontWeight: 500,
                            display: 'inline-flex',
                            alignItems: 'center',
                            justifyContent: 'center',
                            cursor: 'pointer',
                        }}
                    >
                        Filters
                    </button>

                    {/* View Switch: Icons Only */}
                    <div
                        style={{
                            display: 'inline-flex',
                            alignItems: 'center',
                            height: '36px',
                            padding: '2px',
                            borderRadius: '8px',
                            background: 'var(--bg-surface)',
                            border: '1px solid var(--border-default)',
                            gap: '2px',
                        }}
                    >
                        <button
                            type="button"
                            onClick={() => setEmployeeLayout('cards')}
                            title="Grid cards view"
                            aria-label="Grid cards view"
                            style={{
                                display: 'inline-flex',
                                alignItems: 'center',
                                justifyContent: 'center',
                                border: 'none',
                                borderRadius: '6px',
                                width: '32px',
                                height: '30px',
                                background: employeeLayout === 'cards' ? 'var(--bg-muted)' : 'transparent',
                                color: employeeLayout === 'cards' ? 'var(--text-primary)' : 'var(--text-secondary)',
                                cursor: 'pointer',
                            }}
                        >
                            <LayoutGrid size={15} />
                        </button>
                        <button
                            type="button"
                            onClick={() => setEmployeeLayout('widecards')}
                            title="Wide list cards view"
                            aria-label="Wide list cards view"
                            style={{
                                display: 'inline-flex',
                                alignItems: 'center',
                                justifyContent: 'center',
                                border: 'none',
                                borderRadius: '6px',
                                width: '32px',
                                height: '30px',
                                background: employeeLayout === 'widecards' ? 'var(--bg-muted)' : 'transparent',
                                color: employeeLayout === 'widecards' ? 'var(--text-primary)' : 'var(--text-secondary)',
                                cursor: 'pointer',
                            }}
                        >
                            <Rows3 size={15} />
                        </button>
                    </div>

                    {canStartOnboarding && (
                        <button
                            id="btn-add-employee-trigger"
                            onClick={() => startMutation.mutate()}
                            disabled={startMutation.isPending}
                            style={{
                                height: '36px',
                                padding: '0 0.95rem',
                                borderRadius: '8px',
                                border: 'none',
                                background: '#111827',
                                color: '#ffffff',
                                fontSize: '0.8125rem',
                                fontWeight: 500,
                                display: 'inline-flex',
                                alignItems: 'center',
                                justifyContent: 'center',
                                gap: '0.4rem',
                                cursor: 'pointer',
                            }}
                        >
                            <Plus size={15} /> {startMutation.isPending ? 'Starting…' : 'Onboard Employee'}
                        </button>
                    )}
                </div>
            </div>

            {/* Elevated Content Container for Tabs, Filters & Directory Cards */}
            <div className="canvas-elevated-card" style={{ flex: 1, padding: '1.5rem', overflowY: 'auto' }}>
                <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
                    <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', gap: '1rem', minWidth: 0 }}>
                        <nav aria-label="Employee sections" style={{ display: 'flex', flex: '1 1 auto', minWidth: 0, gap: '0.35rem', overflowX: 'auto', paddingBottom: '0.25rem', whiteSpace: 'nowrap' }}>
                            {[
                                { id: 'directory' as View, label: 'All Employees' },
                                ...(canViewDrafts ? [{ id: 'drafts' as View, label: 'Onboarding Employees' }] : []),
                            ].map((tab) => (
                                <button
                                    key={tab.id}
                                    type="button"
                                    onClick={() => setView(tab.id)}
                                    aria-current={view === tab.id ? 'page' : undefined}
                                    style={{
                                        flexShrink: 0,
                                        border: '1px solid var(--border-default)',
                                        borderRadius: '8px',
                                        padding: '0.45rem 0.85rem',
                                        borderColor: view === tab.id ? 'var(--sidebar-active-border)' : 'var(--border-default)',
                                        background: view === tab.id ? 'var(--sidebar-active-bg)' : 'var(--bg-surface)',
                                        color: view === tab.id ? 'var(--sidebar-active-color)' : 'var(--text-secondary)',
                                        cursor: 'pointer',
                                        font: 'inherit',
                                        fontSize: '0.82rem',
                                    }}
                                >
                                    {tab.label}
                                </button>
                            ))}
                        </nav>

                        {view === 'directory' && (
                            <div style={{ display: 'flex', flexShrink: 0, alignItems: 'center', gap: '0.4rem', color: 'var(--text-tertiary)', fontSize: '0.8125rem' }}>
                                <UserCheck size={16} />
                                <span>{employeePage?.total ?? 0} employees</span>
                            </div>
                        )}
                    </div>

                    {view === 'directory' && filtersOpen && (
                        <section
                            id="employee-filters-panel"
                            aria-label="Employee filters"
                            style={{
                                display: 'grid',
                                gridTemplateColumns: 'repeat(auto-fit, minmax(min(100%, 190px), 1fr))',
                                gap: '0.75rem',
                                padding: '1rem',
                                border: '1px solid var(--border-default)',
                                borderRadius: '14px',
                                background: 'var(--bg-surface)',
                            }}
                        >
                            <select
                                aria-label="Filter by department"
                                className="form-control"
                                style={{ ...controlStyle, width: '100%', padding: '0 2.25rem 0 0.9rem', cursor: 'pointer' }}
                                value={selectedDeptId ?? ''}
                                onChange={(e) => setSelectedDeptId(e.target.value ? Number(e.target.value) : undefined)}
                            >
                                <option value="">All Departments</option>
                                {departments.map((d) => (
                                    <option key={d.id} value={d.id}>{d.name}</option>
                                ))}
                            </select>

                            <select
                                aria-label="Filter by designation"
                                className="form-control"
                                style={{ ...controlStyle, width: '100%', padding: '0 2.25rem 0 0.9rem', cursor: 'pointer' }}
                                value={designationFilter}
                                onChange={(e) => setDesignationFilter(e.target.value)}
                            >
                                <option value="">All Designations</option>
                                {designations.map((d) => (
                                    <option key={d} value={d}>{d}</option>
                                ))}
                            </select>

                            <select
                                aria-label="Filter by status"
                                className="form-control"
                                style={{ ...controlStyle, width: '100%', padding: '0 2.25rem 0 0.9rem', cursor: 'pointer' }}
                                value={statusFilter}
                                onChange={(e) => setStatusFilter(e.target.value)}
                            >
                                <option value="">All Statuses</option>
                                {['Active', 'Probation', 'OnLeave', 'Suspended', 'Resigned', 'Terminated', 'Inactive'].map((status) => (
                                    <option key={status} value={status}>{status}</option>
                                ))}
                            </select>

                            <select
                                aria-label="Sort employees"
                                className="form-control"
                                style={{ ...controlStyle, width: '100%', padding: '0 2.25rem 0 0.9rem', cursor: 'pointer' }}
                                value={sort}
                                onChange={(e) => setSort(e.target.value)}
                            >
                                <option value="name-asc">Name (A–Z)</option>
                                <option value="name-desc">Name (Z–A)</option>
                                <option value="joining_date-desc">Newest joiners</option>
                                <option value="employee_code-asc">Employee code</option>
                                <option value="department-asc">Department</option>
                            </select>
                        </section>
                    )}

            {view === 'drafts' ? (
                <DraftsPanel
                    onResume={(id) => {
                        setActiveDraftId(id);
                        setSubmitResult(null);
                        setView('wizard');
                    }}
                />
            ) : (
                <>
                    <div style={{ display: employeeLayout === 'cards' ? 'grid' : 'grid', gridTemplateColumns: employeeLayout === 'cards' ? 'repeat(auto-fill, minmax(min(100%, 260px), 1fr))' : '1fr', gap: 'var(--space-4)' }}>
                        {isLoading ? (
                            <div style={{ padding: '3rem', textAlign: 'center', color: 'var(--text-secondary)', gridColumn: '1 / -1' }}>
                                Loading workforce directory…
                            </div>
                        ) : employees.length === 0 ? (
                            <div style={{ padding: '3.5rem 1rem', textAlign: 'center', gridColumn: '1 / -1' }}>
                                <Users size={40} color="var(--text-tertiary)" style={{ marginBottom: '0.75rem' }} />
                                <div style={{ fontSize: '1rem' }}>No employees found</div>
                                <p style={{ color: 'var(--text-secondary)', fontSize: '0.875rem', marginTop: '0.25rem' }}>
                                    {searchQuery || selectedDeptId || statusFilter || designationFilter
                                        ? 'Try adjusting the filters or search keywords.'
                                        : 'Click “Onboard Employee” to add the first team member.'}
                                </p>
                            </div>
                        ) : (
                            employees.map((emp) => {
                                const manager = emp.manager_id ? allEmployees.find((m) => m.id === emp.manager_id) : undefined;
                                const cardStyle = employeeLayout === 'widecards'
                                    ? {
                                        display: 'grid',
                                        gridTemplateColumns: 'minmax(0, 1.3fr) minmax(0, 1fr) auto',
                                        alignItems: 'center',
                                        gap: 'var(--space-4)',
                                    }
                                    : {
                                        display: 'grid',
                                        gap: 'var(--space-4)',
                                    };

                                return (
                                    <div key={emp.id} className="card" style={{ ...cardStyle, textAlign: 'left', padding: '1.2rem' }}>
                                        <div style={{ display: 'flex', alignItems: 'center', gap: '0.85rem', minWidth: 0 }}>
                                            <div
                                                style={{
                                                    width: '42px',
                                                    height: '42px',
                                                    borderRadius: 'var(--radius-full)',
                                                    background: 'var(--color-primary-gradient)',
                                                    display: 'flex',
                                                    alignItems: 'center',
                                                    justifyContent: 'center',
                                                    color: '#ffffff',
                                                    fontSize: '0.8rem',
                                                    flexShrink: 0,
                                                }}
                                            >
                                                {emp.first_name.charAt(0)}
                                                {emp.last_name.charAt(0)}
                                            </div>
                                            <div style={{ minWidth: 0 }}>
                                                <div style={{ fontWeight: 600, fontSize: '1rem', overflowWrap: 'anywhere' }}>{emp.first_name} {emp.last_name}</div>
                                                <div style={{ fontSize: '0.76rem', color: 'var(--text-secondary)' }}>{emp.designation}</div>
                                            </div>
                                        </div>

                                        <div style={{ display: 'grid', gap: '0.5rem', color: 'var(--text-secondary)', fontSize: '0.8rem' }}>
                                            <div style={{ display: 'flex', alignItems: 'center', gap: '0.45rem' }}>
                                                <BriefcaseBusiness size={14} />
                                                <span>{emp.department_name || (emp.department_id ? `Dept #${emp.department_id}` : 'Unassigned')}</span>
                                            </div>
                                            <div style={{ display: 'flex', alignItems: 'center', gap: '0.45rem' }}>
                                                <Mail size={14} />
                                                <span>{emp.email}</span>
                                            </div>
                                            <div style={{ display: 'flex', alignItems: 'center', gap: '0.45rem' }}>
                                                <MapPin size={14} />
                                                <span>{emp.work_location || emp.office_location || 'Location not set'}</span>
                                            </div>
                                            <div style={{ display: 'flex', alignItems: 'center', gap: '0.45rem' }}>
                                                <CalendarDays size={14} />
                                                <span>{emp.date_of_joining ? new Date(emp.date_of_joining).toLocaleDateString() : '—'}</span>
                                            </div>
                                        </div>

                                        <div style={{ display: 'grid', gap: '0.8rem', justifyItems: 'end' }}>
                                            <span
                                                className={
                                                    emp.status === 'Active'
                                                        ? 'badge badge-success'
                                                        : emp.status === 'Probation' || emp.status === 'OnLeave'
                                                            ? 'badge badge-warning'
                                                            : 'badge badge-danger'
                                                }
                                            >
                                                {emp.status}
                                            </span>
                                            <div style={{ display: 'flex', gap: '0.5rem', flexWrap: 'wrap', justifyContent: 'flex-end' }}>
                                                <button
                                                    className="btn btn-secondary btn-sm"
                                                    onClick={() => {
                                                        setSelectedEmployeeId(null);
                                                        setSelectedEmployee(emp);
                                                    }}
                                                >
                                                    <Eye size={14} /> View employee
                                                </button>
                                                {can('employees', 'delete') && (
                                                    <button
                                                        className="btn btn-danger btn-sm"
                                                        onClick={() => handleDelete(emp)}
                                                        aria-label={`Deactivate ${emp.first_name} ${emp.last_name}`}
                                                        title="Deactivate employee"
                                                    >
                                                        <Trash2 size={14} />
                                                    </button>
                                                )}
                                            </div>
                                            <div style={{ fontSize: '0.75rem', color: 'var(--text-tertiary)', textAlign: 'right' }}>
                                                Code: {emp.employee_code}
                                                {manager ? ` • Manager: ${manager.first_name} ${manager.last_name}` : ''}
                                            </div>
                                        </div>
                                    </div>
                                );
                            })
                        )}
                    </div>

                    {totalPages > 1 && (
                        <div style={{ display: 'flex', justifyContent: 'flex-end', alignItems: 'center', gap: '0.5rem' }}>
                            <button className="btn btn-secondary btn-sm" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
                                Previous
                            </button>
                            <span style={{ fontSize: '0.8125rem', color: 'var(--text-tertiary)' }}>
                                Page {page} of {totalPages}
                            </span>
                            <button
                                className="btn btn-secondary btn-sm"
                                disabled={page >= totalPages}
                                onClick={() => setPage((p) => p + 1)}
                            >
                                Next
                            </button>
                        </div>
                    )}

                    {!canStartOnboarding && (
                        <div style={{ display: 'flex', alignItems: 'center', gap: '0.4rem', fontSize: '0.75rem', color: 'var(--text-tertiary)' }}>
                            <AlertCircle size={13} /> You have read-only access to the employee directory.
                        </div>
                    )}
                </>
            )}
            </div>
            </div>

            {selectedEmployeeId !== null && !selectedEmployee && (
                <EmployeeDetailDrawer
                    employeeId={selectedEmployeeId}
                    onClose={() => {
                        setSelectedEmployeeId(null);
                        setSelectedEmployee(null);
                    }}
                />
            )}
        </div>
    );
};

const EmployeeProfilePage: React.FC<{ employee: Employee; onBack: () => void }> = ({ employee, onBack }) => {
    const [activeTab, setActiveTab] = useState<'overview' | 'personal' | 'employment' | 'compensation' | 'attendance' | 'leaves' | 'access'>('overview');
    const { can } = usePermissions();

    const tabs = [
        { id: 'overview', label: 'Overview' },
        { id: 'personal', label: 'Personal Details' },
        { id: 'employment', label: 'Employment' },
        { id: 'compensation', label: 'Compensation' },
        { id: 'attendance', label: 'Attendance' },
        { id: 'leaves', label: 'Leaves' },
        { id: 'access', label: 'Account & Access' },
    ] as const;

    const statusVariant =
        employee.status === 'Active'
            ? 'success'
            : employee.status === 'Probation' || employee.status === 'OnLeave'
                ? 'warning'
                : 'error';

    const canViewAttendance = can('attendance', 'view');
    const canViewLeaves = can('leaves', 'view');
    const canViewCompensation = can('salaries', 'view') && can('employees-compensation', 'view');

    const attendanceQuery = useQuery({
        queryKey: queryKeys.attendance.summary(employee.id, 30),
        queryFn: () => attendanceApi.getSummary(employee.id, 30),
        enabled: activeTab === 'overview' && canViewAttendance,
    });
    const leaveBalancesQuery = useQuery({
        queryKey: queryKeys.leaves.balances(employee.id),
        queryFn: () => leaveApi.getBalances(employee.id),
        enabled: activeTab === 'overview' && canViewLeaves,
    });
    const salaryQuery = useQuery({
        queryKey: [...queryKeys.employees.detail(employee.id), 'salary'],
        queryFn: () => employeeApi.salary(employee.id),
        enabled: activeTab === 'overview' && canViewCompensation,
        retry: false,
    });
    const extrasQuery = useQuery({
        queryKey: [...queryKeys.employees.detail(employee.id), 'extras'],
        queryFn: () => employeeApi.extras(employee.id),
        enabled: activeTab === 'overview',
    });

    const leaveBalances = leaveBalancesQuery.data ?? [];
    const totalLeaveDays = leaveBalances.reduce((total, balance) => total + balance.total_days, 0);
    const usedLeaveDays = leaveBalances.reduce((total, balance) => total + balance.used_days, 0);
    const remainingLeaveDays = leaveBalances.reduce((total, balance) => total + balance.balance_days, 0);
    const assignedAssets = extrasQuery.data?.assets?.filter((asset) => !asset.returned_at) ?? [];
    const salaryNotFound = salaryQuery.error instanceof ApiError && salaryQuery.error.statusCode === 404;

    return (
        <div style={{ display: 'flex', flexDirection: 'column', gap: '1.25rem', height: '100%', minHeight: 0, minWidth: 0 }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 'var(--space-4)' }}>
                <h1 className="page-title" style={{ margin: 0 }}>Employee Details</h1>
                <button className="btn btn-ghost btn-sm" onClick={onBack}>
                    <ArrowLeft size={15} /> Back to employee directory
                </button>
            </div>
            <div className="canvas-elevated-card" style={{ flex: 1, minHeight: 0, minWidth: 0, padding: '1.5rem', overflowY: 'auto', display: 'flex', flexDirection: 'column', gap: 'var(--space-4)' }}>
                <header style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 'var(--ds-space-4)' }}>
                    <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--ds-space-4)' }}>
                        <Avatar name={`${employee.first_name} ${employee.last_name}`} size="lg" variant="monochrome" />
                        <div style={{ display: 'grid', gap: 'var(--ds-space-1)' }}>
                            <Heading level={3}>{employee.first_name} {employee.last_name}</Heading>
                            <BodyText style={{ color: 'var(--ds-text-secondary)' }}>{employee.designation}</BodyText>
                        </div>
                    </div>
                    <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--ds-space-3)' }}>
                        <div style={{ display: 'grid', justifyItems: 'end', gap: 'var(--ds-space-1)' }}>
                            <Caption>Employee ID</Caption>
                            <Badge variant="neutral">{employee.employee_code}</Badge>
                        </div>
                        <Badge variant={statusVariant}>{employee.status}</Badge>
                    </div>
                </header>
                <div style={{ position: 'sticky', top: 0, zIndex: 1, background: 'var(--bg-surface)' }}>
                    <Tabs
                        tabs={[...tabs]}
                        activeId={activeTab}
                        onChange={(id) => {
                            const selectedTab = tabs.find((tab) => tab.id === id);
                            if (selectedTab) setActiveTab(selectedTab.id);
                        }}
                        ariaLabel="Employee detail sections"
                        variant="monochrome"
                        className="ds-tabs--divider-gap ds-tabs--compact"
                    />
                </div>

            <div style={{ display: 'grid', gap: 'var(--space-4)' }}>
                {activeTab === 'overview' && (
                    <div style={{ display: 'grid', gap: 'var(--ds-space-4)' }}>
                        <div className="employee-overview__grid">
                            {canViewAttendance && (
                                <OverviewCard title="Attendance · 30 days" icon={<CalendarDays size={18} aria-hidden="true" />}>
                                    {attendanceQuery.isLoading ? (
                                        <Caption>Loading attendance summary…</Caption>
                                    ) : attendanceQuery.isError ? (
                                        <OverviewQueryError message="Could not load attendance summary." onRetry={() => void attendanceQuery.refetch()} />
                                    ) : attendanceQuery.data ? (
                                        <>
                                            <Heading level={2}>{Math.round(attendanceQuery.data.attendance_rate)}%</Heading>
                                            <BodyText>
                                                {attendanceQuery.data.total_present_days} of {attendanceQuery.data.total_work_days} work days present
                                            </BodyText>
                                            <Caption>
                                                {attendanceQuery.data.total_late_days} late · {attendanceQuery.data.avg_daily_hours.toFixed(1)} avg hours/day
                                            </Caption>
                                        </>
                                    ) : (
                                        <Caption>No attendance summary available.</Caption>
                                    )}
                                </OverviewCard>
                            )}

                            {canViewLeaves && (
                                <OverviewCard title="Leave balance" icon={<CheckCircle2 size={18} aria-hidden="true" />}>
                                    {leaveBalancesQuery.isLoading ? (
                                        <Caption>Loading leave balance…</Caption>
                                    ) : leaveBalancesQuery.isError ? (
                                        <OverviewQueryError message="Could not load leave balance." onRetry={() => void leaveBalancesQuery.refetch()} />
                                    ) : leaveBalances.length > 0 ? (
                                        <>
                                            <Heading level={2}>{formatDays(remainingLeaveDays)} days</Heading>
                                            <BodyText>remaining across {leaveBalances.length} leave types</BodyText>
                                            <Caption>{formatDays(usedLeaveDays)} used of {formatDays(totalLeaveDays)} allocated</Caption>
                                        </>
                                    ) : (
                                        <Caption>No leave balances on file.</Caption>
                                    )}
                                </OverviewCard>
                            )}

                            {canViewCompensation && (
                                <OverviewCard title="Compensation" icon={<BriefcaseBusiness size={18} aria-hidden="true" />}>
                                    {salaryQuery.isLoading ? (
                                        <Caption>Loading compensation summary…</Caption>
                                    ) : salaryNotFound ? (
                                        <Caption>No compensation record on file.</Caption>
                                    ) : salaryQuery.isError ? (
                                        <OverviewQueryError message="Could not load compensation summary." onRetry={() => void salaryQuery.refetch()} />
                                    ) : salaryQuery.data ? (
                                        <>
                                            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(2, minmax(0, 1fr))', gap: 'var(--ds-space-3)' }}>
                                                <div>
                                                    <Caption>Gross</Caption>
                                                    <BodyText style={{ fontWeight: 600 }}>{formatSalary(salaryQuery.data.gross_salary)}</BodyText>
                                                </div>
                                                <div>
                                                    <Caption>Net</Caption>
                                                    <BodyText style={{ fontWeight: 600 }}>{formatSalary(salaryQuery.data.net_salary)}</BodyText>
                                                </div>
                                            </div>
                                            <Caption>Effective {new Date(salaryQuery.data.effective_date).toLocaleDateString()}</Caption>
                                        </>
                                    ) : (
                                        <Caption>No compensation record on file.</Caption>
                                    )}
                                </OverviewCard>
                            )}

                            <OverviewCard title="Devices" icon={<LayoutGrid size={18} aria-hidden="true" />}>
                                {extrasQuery.isLoading ? (
                                    <Caption>Loading assigned devices…</Caption>
                                ) : extrasQuery.isError ? (
                                    <OverviewQueryError message="Could not load device summary." onRetry={() => void extrasQuery.refetch()} />
                                ) : extrasQuery.data?.assets === undefined ? (
                                    <Caption>Device information is unavailable for this profile.</Caption>
                                ) : assignedAssets.length > 0 ? (
                                    <>
                                        <Heading level={2}>{assignedAssets.length}</Heading>
                                        <Caption>currently assigned</Caption>
                                        <div style={{ display: 'grid', gap: 'var(--ds-space-2)' }}>
                                            {assignedAssets.slice(0, 2).map((asset) => (
                                                <div key={asset.id} style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 'var(--ds-space-2)' }}>
                                                    <BodyText>{[asset.manufacturer, asset.model].filter(Boolean).join(' ') || asset.category}</BodyText>
                                                    <Caption>{asset.asset_tag}</Caption>
                                                </div>
                                            ))}
                                            {assignedAssets.length > 2 && <Caption>and {assignedAssets.length - 2} more</Caption>}
                                        </div>
                                    </>
                                ) : (
                                    <Caption>No devices currently assigned.</Caption>
                                )}
                            </OverviewCard>
                        </div>

                        <DsCard variant="outlined" style={{ display: 'grid', gap: 'var(--ds-space-4)' }}>
                            <Heading level={4}>At a glance</Heading>
                            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(180px, 1fr))', gap: 'var(--ds-space-4)' }}>
                                <DetailItem label="Work location" value={employee.work_location || employee.office_location || '—'} />
                                <DetailItem label="Employment type" value={employee.professional_detail?.employment_type || '—'} />
                                <DetailItem label="Joined" value={employee.date_of_joining ? new Date(employee.date_of_joining).toLocaleDateString() : '—'} />
                                <DetailItem label="Manager" value={employee.manager_id ? `Employee #${employee.manager_id}` : '—'} />
                            </div>
                        </DsCard>
                    </div>
                )}

                {activeTab === 'personal' && (
                    <div className="card" style={{ display: 'grid', gap: '1rem', padding: '1.25rem' }}>
                        <h2 className="section-title">Personal details</h2>
                        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: '1rem' }}>
                            <DetailItem label="Full name" value={[employee.first_name, employee.middle_name, employee.last_name].filter(Boolean).join(' ')} />
                            <DetailItem label="Personal email" value={employee.personal_email || '—'} />
                            <DetailItem label="Phone" value={employee.phone_number || '—'} />
                            <DetailItem label="Alternate phone" value={employee.alternate_phone || '—'} />
                            <DetailItem label="Address" value={employee.personal_detail?.address || '—'} />
                        </div>
                    </div>
                )}

                {activeTab === 'employment' && (
                    <div className="card" style={{ display: 'grid', gap: '1rem', padding: '1.25rem' }}>
                        <h2 className="section-title">Employment</h2>
                        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: '1rem' }}>
                            <DetailItem label="Employee code" value={employee.employee_code} />
                            <DetailItem label="Designation" value={employee.designation} />
                            <DetailItem label="Job title" value={employee.job_title || '—'} />
                            <DetailItem label="Department" value={employee.department_name || '—'} />
                            <DetailItem label="Employment type" value={employee.professional_detail?.employment_type || '—'} />
                            <DetailItem label="Work mode" value={employee.professional_detail?.work_mode || '—'} />
                        </div>
                    </div>
                )}

                {activeTab === 'compensation' && (
                    <div className="card" style={{ display: 'grid', gap: '1rem', padding: '1.25rem' }}>
                        <h2 className="section-title">Compensation</h2>
                        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: '1rem' }}>
                            <DetailItem label="Basic salary" value="—" />
                            <DetailItem label="HRA" value="—" />
                            <DetailItem label="Net salary" value="—" />
                        </div>
                    </div>
                )}

                {activeTab === 'attendance' && (
                    <div className="card" style={{ display: 'grid', gap: '1rem', padding: '1.25rem' }}>
                        <h2 className="section-title">Attendance</h2>
                        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: '1rem' }}>
                            <DetailItem label="Current status" value={employee.status} />
                            <DetailItem label="Last check-in" value="—" />
                            <DetailItem label="This month" value="—" />
                        </div>
                    </div>
                )}

                {activeTab === 'leaves' && (
                    <div className="card" style={{ display: 'grid', gap: '1rem', padding: '1.25rem' }}>
                        <h2 className="section-title">Leaves</h2>
                        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: '1rem' }}>
                            <DetailItem label="Used leave" value="—" />
                            <DetailItem label="Available" value="—" />
                            <DetailItem label="Pending requests" value="—" />
                        </div>
                    </div>
                )}

                {activeTab === 'access' && (
                    <div className="card" style={{ display: 'grid', gap: '1rem', padding: '1.25rem' }}>
                        <h2 className="section-title">Account & access</h2>
                        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: '1rem' }}>
                            <DetailItem label="Email" value={employee.email} />
                            <DetailItem label="Office location" value={employee.office_location || '—'} />
                            <DetailItem label="Work location" value={employee.work_location || '—'} />
                            <DetailItem label="Status" value={employee.status} />
                        </div>
                    </div>
                )}
            </div>
        </div>
        </div>
    );
};

const salaryFormatter = new Intl.NumberFormat('en-IN', {
    style: 'currency',
    currency: 'INR',
    maximumFractionDigits: 0,
});

const formatSalary = (amount: number) => salaryFormatter.format(amount);
const formatDays = (days: number) => Number.isInteger(days) ? String(days) : days.toFixed(1);

const OverviewCard: React.FC<{ title: string; icon: React.ReactNode; children: React.ReactNode }> = ({ title, icon, children }) => (
    <DsCard variant="outlined" className="employee-overview__card" style={{ display: 'grid', alignContent: 'start', gap: 'var(--ds-space-3)', minHeight: '150px' }}>
        <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--ds-space-3)' }}>
            <span style={{ display: 'grid', placeItems: 'center', width: '36px', height: '36px', borderRadius: 'var(--ds-radius-2)', background: 'var(--ds-color-neutral-100)', color: 'var(--ds-text-primary)' }}>
                {icon}
            </span>
            <Heading level={4}>{title}</Heading>
        </div>
        <div style={{ display: 'grid', alignContent: 'start', gap: 'var(--ds-space-2)' }}>{children}</div>
    </DsCard>
);

const OverviewQueryError: React.FC<{ message: string; onRetry: () => void }> = ({ message, onRetry }) => (
    <div role="alert" style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', flexWrap: 'wrap', gap: 'var(--ds-space-2)' }}>
        <BodyText>{message}</BodyText>
        <DsButton type="button" variant="ghost" size="sm" onClick={onRetry}>Retry</DsButton>
    </div>
);

const DetailItem: React.FC<{ label: string; value: string }> = ({ label, value }) => (
    <div style={{ display: 'grid', gap: '0.3rem', color: 'var(--text-secondary)', fontSize: '0.8rem' }}>
        <span className="form-hint">{label}</span>
        <strong style={{ color: 'var(--text-primary)', fontSize: '0.9rem' }}>{value || '—'}</strong>
    </div>
);
