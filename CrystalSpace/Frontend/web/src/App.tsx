import React, { useState } from 'react';
import { QueryClientProvider } from '@tanstack/react-query';
import { queryClient } from './core/api/queryClient';
import { ThemeProvider } from './core/context/ThemeContext';
import { NotificationProvider } from './core/context/NotificationContext';
import { AuthProvider, useAuth } from './modules/auth/context/AuthContext';
import { LoginPage } from './modules/auth/pages/LoginPage';
import { ForgotPasswordPage } from './modules/auth/pages/ForgotPasswordPage';
import { AppLayout } from './layouts/AppLayout';
import type { NavigationTab } from './layouts/Sidebar';
import { DashboardPage } from './modules/dashboard/pages/DashboardPage';
import { EmployeesPage } from './modules/employees/pages/EmployeesPage';
import DepartmentsPage from './modules/departments/pages/DepartmentsPage';
import { LeavesPage } from './modules/leaves/pages/LeavesPage';
import { AttendancePage } from './modules/attendance/pages/AttendancePage';
import { RolesPage } from './modules/roles/pages/RolesPage';
import { ModulePlaceholderPage } from './modules/shared/pages/ModulePlaceholderPage';
import { ProjectsPage } from './modules/projects/pages/ProjectsPage';
import { TasksPage } from './modules/tasks/pages/TasksPage';
import { PermissionProvider } from './core/context/PermissionContext';
import { captureAnalyticsEvent, identifyAnalyticsUser } from './core/analytics/posthog';
import { DesignSystemPage } from './design-system/DesignSystemPage';

const MainAppContent: React.FC = () => {
  const { isAuthenticated, isLoading, user } = useAuth();
  const [currentTab, setCurrentTab] = useState<NavigationTab>(() =>
    window.location.pathname === '/design-system' ? 'design-system' : 'dashboard',
  );
  const [authView, setAuthView] = useState<'login' | 'forgot'>(() => {
    return window.location.hash === '#forgot' ? 'forgot' : 'login';
  });

  React.useEffect(() => {
    const handleHash = () => {
      setAuthView(window.location.hash === '#forgot' ? 'forgot' : 'login');
    };
    window.addEventListener('hashchange', handleHash);
    return () => window.removeEventListener('hashchange', handleHash);
  }, []);

  // Modal triggers across pages
  const [isAddEmployeeOpen, setIsAddEmployeeOpen] = useState(false);
  const [isApplyLeaveOpen, setIsApplyLeaveOpen] = useState(false);

  const handleTabChange = (tab: NavigationTab) => {
    setCurrentTab(tab);
    if (tab === 'design-system' && window.location.pathname !== '/design-system') {
      window.history.pushState({}, '', '/design-system');
    } else if (tab !== 'design-system' && window.location.pathname === '/design-system') {
      window.history.pushState({}, '', '/');
    }
  };

  React.useEffect(() => {
    const handlePopState = () => {
      setCurrentTab(window.location.pathname === '/design-system' ? 'design-system' : 'dashboard');
    };
    window.addEventListener('popstate', handlePopState);
    return () => window.removeEventListener('popstate', handlePopState);
  }, []);

  // Keep PostHog replays tied to the signed-in person across reloads.
  React.useEffect(() => {
    if (user) {
      identifyAnalyticsUser(user);
    }
  }, [user]);

  // Section changes are the main journey step inside the app shell.
  React.useEffect(() => {
    if (isAuthenticated) {
      captureAnalyticsEvent('screen_viewed', { screen: currentTab });
    }
  }, [currentTab, isAuthenticated]);

  if (isLoading) {
    return (
      <div
        style={{
          minHeight: '100vh',
          display: 'flex',
          flexDirection: 'column',
          alignItems: 'center',
          justifyContent: 'center',
          gap: 'var(--space-4)',
          backgroundColor: 'var(--bg-app)',
          color: 'var(--text-secondary)',
        }}
      >
        <div
          style={{
            width: '40px',
            height: '40px',
            borderRadius: '8px',
            border: '3px solid var(--border-default)',
            borderTopColor: 'var(--color-primary-action)',
            animation: 'spin 1s linear infinite',
          }}
        />
        <style>{`@keyframes spin { 0% { transform: rotate(0deg); } 100% { transform: rotate(360deg); } }`}</style>
        <div style={{ fontWeight: 400, fontSize: '0.9375rem' }}>Initializing CrystalSpace...</div>
      </div>
    );
  }

  if (!isAuthenticated) {
    if (authView === 'forgot') {
      return (
        <ForgotPasswordPage
          onBackToLogin={() => {
            window.location.hash = '#login';
            setAuthView('login');
          }}
        />
      );
    }

    return (
      <LoginPage
        onNavigateToForgot={() => {
          window.location.hash = '#forgot';
          setAuthView('forgot');
        }}
      />
    );
  }

  return (
    <AppLayout currentTab={currentTab} onTabChange={handleTabChange}>
      {currentTab === 'design-system' && <DesignSystemPage />}
      {currentTab === 'dashboard' && (
        <DashboardPage
          onNavigate={setCurrentTab}
          onOpenAddEmployee={() => setIsAddEmployeeOpen(true)}
          onOpenApplyLeave={() => setIsApplyLeaveOpen(true)}
        />
      )}

      {currentTab === 'employees' && (
        <EmployeesPage
          isAddModalOpen={isAddEmployeeOpen}
          onCloseAddModal={() => setIsAddEmployeeOpen(false)}
        />
      )}

      {currentTab === 'departments' && <DepartmentsPage />}

      {currentTab === 'leaves' && (
        <LeavesPage
          isApplyModalOpen={isApplyLeaveOpen}
          onCloseApplyModal={() => setIsApplyLeaveOpen(false)}
        />
      )}

      {currentTab === 'attendance' && <AttendancePage />}

      {currentTab === 'roles' && <RolesPage />}

      {currentTab === 'projects' && <ProjectsPage />}
      {currentTab === 'tasks' && <TasksPage />}

      {/* Menu entries whose modules are not built yet render a placeholder */}
      {!(['dashboard', 'employees', 'departments', 'leaves', 'attendance', 'roles', 'projects', 'tasks', 'design-system'] as NavigationTab[]).includes(currentTab) && (
        <ModulePlaceholderPage tab={currentTab} />
      )}
    </AppLayout>
  );
};

export const App: React.FC = () => {
  return (
    <QueryClientProvider client={queryClient}>
      <ThemeProvider>
        <NotificationProvider>
          <AuthProvider>
            <PermissionProvider>
              <MainAppContent />
            </PermissionProvider>
          </AuthProvider>
        </NotificationProvider>
      </ThemeProvider>
    </QueryClientProvider>
  );
};

export default App;
