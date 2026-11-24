import React, { useMemo, useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { AlertCircle, Building2, ChevronDown, LayoutGrid, List, Network, Plus } from 'lucide-react';
import { queryKeys } from '../../../core/api/queryClient';
import { useNotification } from '../../../core/context/NotificationContext';
import { usePermissions } from '../../../core/context/PermissionContext';
import { Button, Card, DropdownMenu, EmptyState, SearchField, TextArea, TextInput } from '../../../design-system';
import { OrganizationalTree } from '../../../core/ui/OrganizationalTree';
import { organizationalUnitsApi, type DepartmentHierarchy } from '../../organizational/api/organizationalUnitsApi';
import { DepartmentCard } from '../components/DepartmentCard';
import { DepartmentDetailsPage } from './DepartmentDetailsPage';
import {
    departmentApi,
    type CreateDepartmentPayload,
    type UpdateDepartmentPayload,
} from '../api/departmentApi';

interface DepartmentFormValues {
    name: string;
    code: string;
    description: string;
}

const emptyForm: DepartmentFormValues = { name: '', code: '', description: '' };
const errorMessage = (error: unknown) =>
    error instanceof Error ? error.message : 'Something went wrong. Please try again.';

const DepartmentsPage: React.FC = () => {
    const queryClient = useQueryClient();
    const { success, error } = useNotification();
    const { can } = usePermissions();
    const [form, setForm] = useState<DepartmentFormValues>(emptyForm);
    const [editingId, setEditingId] = useState<number | null>(null);
    const [isFormOpen, setIsFormOpen] = useState(false);
    const [selectedDepartmentId, setSelectedDepartmentId] = useState<number | null>(null);
    const [search, setSearch] = useState('');
    const [view, setView] = useState<'cards' | 'list' | 'tree'>('cards');

    const departmentsQuery = useQuery({
        queryKey: queryKeys.departments.all,
        queryFn: departmentApi.list,
    });
    const unitsQuery = useQuery({
        queryKey: queryKeys.organizationalUnits.all,
        queryFn: organizationalUnitsApi.list,
    });

    const refreshDepartments = () => {
        queryClient.invalidateQueries({ queryKey: queryKeys.departments.all });
        queryClient.invalidateQueries({ queryKey: queryKeys.organizationalUnits.all });
        queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.stats });
    };

    const createMutation = useMutation({
        mutationFn: (payload: CreateDepartmentPayload) => departmentApi.create(payload),
        onSuccess: (department) => {
            refreshDepartments();
            success('Department created', `${department.name} has been added.`);
            closeForm();
        },
        onError: (cause) => error('Could not create department', errorMessage(cause)),
    });

    const updateMutation = useMutation({
        mutationFn: ({ id, payload }: { id: number; payload: UpdateDepartmentPayload }) =>
            departmentApi.update(id, payload),
        onSuccess: (department) => {
            refreshDepartments();
            success('Department updated', `${department.name} has been saved.`);
            closeForm();
        },
        onError: (cause) => error('Could not update department', errorMessage(cause)),
    });

    const archiveMutation = useMutation({
        mutationFn: (id: number) => departmentApi.delete(id),
        onSuccess: () => {
            refreshDepartments();
            success('Department archived', 'The department was removed from the active directory.');
        },
        onError: (cause) => error('Could not archive department', errorMessage(cause)),
    });

    function closeForm() {
        setIsFormOpen(false);
        setEditingId(null);
        setForm(emptyForm);
    }

    const startCreate = () => {
        setForm(emptyForm);
        setEditingId(null);
        setIsFormOpen(true);
    };

    const startEdit = (department: DepartmentHierarchy) => {
        setForm({
            name: department.name,
            code: department.code,
            description: department.description ?? '',
        });
        setEditingId(department.id);
        setIsFormOpen(true);
    };

    const handleSubmit = (event: React.FormEvent) => {
        event.preventDefault();
        const payload = {
            name: form.name.trim(),
            code: form.code.trim().toUpperCase(),
            description: form.description.trim() || undefined,
        };
        if (!payload.name || !payload.code) return;

        if (editingId === null) createMutation.mutate(payload);
        else updateMutation.mutate({ id: editingId, payload });
    };

    const handleArchive = (department: DepartmentHierarchy) => {
        if (window.confirm(`Archive "${department.name}"? Active employees and teams must be reassigned first.`)) {
            archiveMutation.mutate(department.id);
        }
    };

    const departments = departmentsQuery.data ?? [];
    const units = unitsQuery.data ?? [];
    const departmentCards = useMemo(
        () =>
            departments.map((department) => {
                const unit = units.find(
                    (item) => item.unit_type === 'department' && item.department_id === department.id
                );
                return {
                    ...department,
                    department_id: unit?.department_id,
                    employee_count: unitsQuery.isError ? undefined : unit?.employee_count ?? 0,
                    team_count: unitsQuery.isError ? undefined : unit?.team_count ?? 0,
                    department_head: unit?.department_head,
                };
            }),
        [departments, units]
    );
    const filteredDepartments = departmentCards.filter((department) => {
        const term = search.trim().toLowerCase();
        return !term || [department.name, department.code, department.description ?? '']
            .some((value) => value.toLowerCase().includes(term));
    });
    const canCreate = can('departments', 'create');
    const canUpdate = can('departments', 'update');
    const canDelete = can('departments', 'delete');
    const canViewTree = can('organizational_tree', 'view');
    const isSaving = createMutation.isPending || updateMutation.isPending;

    if (selectedDepartmentId !== null) {
        return (
            <DepartmentDetailsPage
                departmentId={selectedDepartmentId}
                onBack={() => setSelectedDepartmentId(null)}
            />
        );
    }

    return (
        <div style={{ display: 'flex', flexDirection: 'column', gap: '1.25rem', height: '100%' }}>
            {/* Page Header Bar (Outside Container, on Canvas) */}
            <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', flexWrap: 'wrap', gap: 'var(--space-4)' }}>
                <h1 className="page-title" style={{ margin: 0 }}>Departments</h1>

                <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'flex-end', gap: '0.65rem', flexWrap: 'wrap', minWidth: 0, marginLeft: 'auto' }}>
                    <div style={{ width: '260px', maxWidth: '100%' }}>
                        <SearchField value={search} onChange={setSearch} placeholder="Search departments…" label="Search departments" />
                    </div>
                    <DropdownMenu
                        label="Choose department view"
                        trigger={<>{view === 'cards' ? <LayoutGrid size={15} /> : view === 'list' ? <List size={15} /> : <Network size={15} />} {view === 'cards' ? 'Cards' : view === 'list' ? 'List' : 'Graphical'} <ChevronDown size={14} /></>}
                        items={[
                            { id: 'cards', label: 'Card view', icon: <LayoutGrid />, onSelect: () => setView('cards') },
                            { id: 'list', label: 'List view', icon: <List />, onSelect: () => setView('list') },
                            ...(canViewTree ? [{ id: 'tree', label: 'Graphical view', icon: <Network />, onSelect: () => setView('tree') }] : []),
                        ]}
                    />

                    {canCreate && (
                        <Button
                            variant="primary"
                            onClick={startCreate}
                            leftIcon={<Plus size={16} />}
                            style={{ background: '#000', borderColor: '#000', color: '#fff' }}
                        >
                            Add department
                        </Button>
                    )}
                </div>
            </div>

            {/* Elevated Content Container */}
            <div className="canvas-elevated-card" style={{ flex: 1, padding: '1.5rem', overflowY: 'auto', display: 'flex', flexDirection: 'column', gap: 'var(--space-5)' }}>
                {isFormOpen && (
                    <Card>
                        <h2 className="section-title">{editingId === null ? 'Create department' : 'Edit department'}</h2>
                        <form onSubmit={handleSubmit} style={{ display: 'grid', gap: 'var(--space-4)' }}>
                            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: 'var(--space-4)' }}>
                                <TextInput
                                    id="department-name"
                                    label="Department name"
                                    value={form.name}
                                    onChange={(event) => setForm((current) => ({ ...current, name: event.target.value }))}
                                    required
                                    maxLength={100}
                                />
                                <TextInput
                                    id="department-code"
                                    label="Department code"
                                    value={form.code}
                                    onChange={(event) => setForm((current) => ({ ...current, code: event.target.value.toUpperCase() }))}
                                    required
                                    maxLength={20}
                                />
                            </div>
                            <TextArea
                                id="department-description"
                                label="Description"
                                rows={3}
                                value={form.description}
                                onChange={(event) => setForm((current) => ({ ...current, description: event.target.value }))}
                            />
                            {(createMutation.isError || updateMutation.isError) && (
                                <div role="alert" className="form-error">
                                    <AlertCircle size={16} /> {errorMessage(createMutation.error ?? updateMutation.error)}
                                </div>
                            )}
                            <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 'var(--space-2)' }}>
                                <Button variant="secondary" onClick={closeForm} disabled={isSaving}>Cancel</Button>
                                <Button type="submit" disabled={isSaving}>
                                    {isSaving ? 'Saving…' : editingId === null ? 'Create department' : 'Save changes'}
                                </Button>
                            </div>
                        </form>
                    </Card>
                )}

                {departmentsQuery.isLoading && (
                    <div role="status" aria-live="polite" className="form-hint">Loading departments…</div>
                )}
                {departmentsQuery.isError && (
                    <div role="alert" className="form-error">
                        <AlertCircle size={16} />
                        <div>
                            <strong>Could not load departments.</strong>
                            <div>{errorMessage(departmentsQuery.error)}</div>
                            <Button size="sm" variant="outline" onClick={() => departmentsQuery.refetch()}>Try again</Button>
                        </div>
                    </div>
                )}
                {departmentsQuery.isSuccess && departments.length === 0 && (
                    <EmptyState
                        icon={<Building2 />}
                        title="No departments found"
                        description={canCreate ? 'Create a department to start organizing your teams and employees.' : 'There are no departments to display.'}
                        action={canCreate ? <Button onClick={startCreate}><Plus size={15} /> Add department</Button> : undefined}
                    />
                )}
                {departmentsQuery.isSuccess && departments.length > 0 && filteredDepartments.length === 0 && (
                    <EmptyState title="No matching departments" description={`No departments match “${search}”. Try a different search.`} />
                )}
                {departmentsQuery.isSuccess && filteredDepartments.length > 0 && view === 'cards' && (
                    <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(min(100%, 300px), 1fr))', gap: 'var(--space-4)' }}>
                        {filteredDepartments.map((department) => (
                            <DepartmentCard
                                key={department.id}
                                department={department}
                                onOpen={() => setSelectedDepartmentId(department.id)}
                                onEdit={canUpdate ? () => startEdit(department) : undefined}
                                onArchive={canDelete ? () => handleArchive(department) : undefined}
                            />
                        ))}
                    </div>
                )}
                {departmentsQuery.isSuccess && filteredDepartments.length > 0 && view === 'list' && (
                    <div style={{ overflowX: 'auto' }}>
                        <table className="data-table">
                            <thead>
                                <tr><th>Department</th><th>Code</th><th>Employees</th><th>Teams</th><th>Actions</th></tr>
                            </thead>
                            <tbody>
                                {filteredDepartments.map((department) => (
                                    <tr key={department.id}>
                                        <td>
                                            <button
                                                type="button"
                                                onClick={() => setSelectedDepartmentId(department.id)}
                                                style={{ padding: 0, border: 0, background: 'transparent', color: 'var(--color-primary-action)', font: 'inherit', fontWeight: 600, cursor: 'pointer' }}
                                            >
                                                {department.name}
                                            </button>
                                        </td>
                                        <td><span className="badge">{department.code}</span></td>
                                        <td>{department.employee_count ?? '—'}</td>
                                        <td>{department.team_count ?? '—'}</td>
                                        <td>
                                            <div style={{ display: 'flex', gap: 'var(--space-2)' }}>
                                                {canUpdate && <Button size="sm" variant="outline" onClick={() => startEdit(department)}>Edit</Button>}
                                                {canDelete && <Button size="sm" variant="outline" onClick={() => handleArchive(department)}>Archive</Button>}
                                            </div>
                                        </td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                )}
                {view === 'tree' && canViewTree && (
                    <div style={{ display: 'grid', gap: 'var(--space-3)' }}>
                        <p className="form-hint">
                            Explore departments, teams, and sub-teams. Select any unit to open its department profile.
                        </p>
                        <OrganizationalTree
                            onNodeSelect={(unit) => {
                                if (unit.department_id) setSelectedDepartmentId(unit.department_id);
                            }}
                        />
                    </div>
                )}
                {unitsQuery.isError && departments.length > 0 && (
                    <p role="status" className="form-hint" style={{ marginTop: 'var(--space-3)' }}>
                        {(unitsQuery.error as { statusCode?: number }).statusCode === 404
                            ? 'The API currently running is missing organizational routes. Restart the backend to load department heads, employee totals, and teams.'
                            : 'Employee and team totals are temporarily unavailable.'}
                    </p>
                )}
            </div>
        </div>
    );
};

export default DepartmentsPage;
