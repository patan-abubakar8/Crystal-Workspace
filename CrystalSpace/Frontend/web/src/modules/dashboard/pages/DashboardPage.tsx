import React from 'react';
import { useQuery } from '@tanstack/react-query';
import { Building2, CalendarCheck, ChevronRight, FolderKanban, UsersRound } from 'lucide-react';
import { employeeApi } from '../../employees/api/employeeApi';
import { dashboardApi } from '../api/dashboardApi';
import { queryKeys } from '../../../core/api/queryClient';
import type { NavigationTab } from '../../../layouts/Sidebar';
import { useAuth } from '../../auth/context/AuthContext';
import { WorkTimer } from '../../attendance/components/WorkTimer';
import { MonthlyHeatmap } from '../../attendance/components/MonthlyHeatmap';
import { MeetingsTimeline } from '../components/MeetingsTimeline';
import { OngoingProjectsCard } from '../components/OngoingProjectsCard';
import { EmployeeHeaderCard } from '../components/EmployeeHeaderCard';
import { RecentChatsCard } from '../components/RecentChatsCard';
import { RecentActivityNoticesCard } from '../components/RecentActivityNoticesCard';
import { ErrorBoundary } from '../../../core/ui/ErrorBoundary';

interface DashboardMetricCardProps {
  label: string;
  description: string;
  value?: number;
  isLoading: boolean;
  icon: React.ComponentType<{ size?: number }>;
  onClick: () => void;
}

const DashboardMetricCard: React.FC<DashboardMetricCardProps> = ({
  label,
  description,
  value,
  isLoading,
  icon: Icon,
  onClick,
}) => (
  <button
    type="button"
    className="card dashboard-metric-card"
    onClick={onClick}
    aria-label={`${label}: ${isLoading ? 'loading' : value?.toLocaleString() ?? 'unavailable'}. Open ${label.toLowerCase()}.`}
  >
    <span className="dashboard-metric-icon" aria-hidden="true"><Icon size={18} /></span>
    <span className="dashboard-metric-copy">
      <span className="dashboard-metric-label">{label}</span>
      <strong className="dashboard-metric-value">
        {isLoading ? <span className="dashboard-metric-skeleton" aria-label="Loading" /> : value?.toLocaleString() ?? '—'}
      </strong>
      <span className="dashboard-metric-description">{description}</span>
    </span>
    <ChevronRight className="dashboard-metric-arrow" size={16} aria-hidden="true" />
  </button>
);

interface DashboardPageProps {
  onNavigate: (tab: NavigationTab) => void;
  onOpenAddEmployee?: () => void;
  onOpenApplyLeave?: () => void;
}

export const DashboardPage: React.FC<DashboardPageProps> = ({
  onNavigate,
}) => {
  const { user } = useAuth();

  const statsQuery = useQuery({
    queryKey: queryKeys.dashboard.stats,
    queryFn: dashboardApi.getStats,
  });

  // Fetch employee record to display personalized profile data
  const { data: employees } = useQuery({
    queryKey: queryKeys.employees.list(),
    queryFn: () => employeeApi.list(),
  });

  const userRole = user?.role || 'Employee';

  // Match the logged in user with their employee profile record
  const currentEmployee = React.useMemo(() => {
    if (!employees || !user?.email) return undefined;
    return employees.find((e) => e.email?.toLowerCase() === user.email.toLowerCase());
  }, [employees, user?.email]);

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-6)', width: '100%' }}>
      <header className="dashboard-page-header">
        <div>
          <h1 className="page-title">Activity</h1>
          <p className="page-subtitle">A clear view of your people, departments, and work.</p>
        </div>
        <span className="dashboard-overview-label">Workspace overview</span>
      </header>

      <section aria-label="Workforce overview">
        <div className="dashboard-metrics-grid">
          <DashboardMetricCard
            label="Employees"
            description="People in your organization"
            value={statsQuery.data?.total_employees}
            isLoading={statsQuery.isLoading}
            icon={UsersRound}
            onClick={() => onNavigate('employees')}
          />
          <DashboardMetricCard
            label="Departments"
            description="Organizational departments"
            value={statsQuery.data?.total_departments}
            isLoading={statsQuery.isLoading}
            icon={Building2}
            onClick={() => onNavigate('departments')}
          />
          <DashboardMetricCard
            label="Active leaves"
            description="Currently active leave requests"
            value={statsQuery.data?.active_leaves}
            isLoading={statsQuery.isLoading}
            icon={CalendarCheck}
            onClick={() => onNavigate('leaves')}
          />
          <DashboardMetricCard
            label="Projects"
            description="Projects across your workspace"
            value={statsQuery.data?.total_projects}
            isLoading={statsQuery.isLoading}
            icon={FolderKanban}
            onClick={() => onNavigate('projects')}
          />
        </div>
        {statsQuery.isError && (
          <div className="dashboard-metrics-error" role="alert">
            <span>Workspace metrics are unavailable. {statsQuery.error instanceof Error ? statsQuery.error.message : 'Please try again.'}</span>
            <button type="button" onClick={() => statsQuery.refetch()}>Retry</button>
          </div>
        )}
      </section>

      {/* 
        ROW 1: Items 4 & 3
        - Item 4: My small info (avatar, name, designation, and role)
        - Item 3: My device info + Raise Issue Ticket button (with interactive modal)
      */}
      <ErrorBoundary fallbackTitle="Employee header unavailable">
        <EmployeeHeaderCard
          userEmail={user?.email}
          userRole={userRole}
          employee={currentEmployee}
        />
      </ErrorBoundary>

      {/* 
        MAIN COCKPIT GRID (Responsive 2-Column Layout)
        - Left: Projects (5) -> Meetings (6) -> Activity & Notices (8)
        - Right: Clock/Punch (1) -> 1-Month Heatmap (2) -> Recent Chats (7)
      */}
      <div className="employee-dashboard-grid">
        {/* LEFT COLUMN (60%): Work, Schedule & Company Pulse */}
        <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-6)', minWidth: 0 }}>
          {/* Item 5: Ongoing Projects */}
          <ErrorBoundary fallbackTitle="Ongoing Projects unavailable">
            <OngoingProjectsCard />
          </ErrorBoundary>

          {/* Item 6: Meeting Schedule (Weekly timeline & join links) */}
          <ErrorBoundary fallbackTitle="Meeting Schedule unavailable">
            <MeetingsTimeline />
          </ErrorBoundary>

          {/* Item 8: Recent Activity and Notices (Company notices + personal activity) */}
          <ErrorBoundary fallbackTitle="Recent Activity and Notices unavailable">
            <RecentActivityNoticesCard />
          </ErrorBoundary>
        </div>

        {/* RIGHT COLUMN (40%): Daily Cockpit, Attendance & Communications */}
        <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-6)', minWidth: 0 }}>
          {/* Item 1: Clock to punch in and punch out (with live circular timer & Office/Remote mode) */}
          <ErrorBoundary fallbackTitle="Work Timer unavailable">
            <WorkTimer onOpenTracker={() => onNavigate('attendance')} />
          </ErrorBoundary>

          {/* Item 2: Heat map of attendance (1 month compact GitHub matrix) */}
          <ErrorBoundary fallbackTitle="Attendance Heatmap unavailable">
            <MonthlyHeatmap compact={true} initialMonths={1} showAdminControls={false} />
          </ErrorBoundary>

          {/* Item 7: Recent Chats (Show 5 chats + 'View more in Chats' button & drawer) */}
          <ErrorBoundary fallbackTitle="Recent Chats unavailable">
            <RecentChatsCard onOpenChatsPage={() => onNavigate('dashboard')} />
          </ErrorBoundary>
        </div>
      </div>
    </div>
  );
};
