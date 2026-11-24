import React from 'react';
import { useTheme } from '../core/context/ThemeContext';
import { useAuth } from '../modules/auth/context/AuthContext';
import { Moon, Sun, Search, Bell, ArrowLeft, Lock, Sparkles } from 'lucide-react';
import type { NavigationTab } from './Sidebar';

interface NavbarProps {
  currentTab: NavigationTab;
  onBack?: () => void;
  onOpenNotifications?: () => void;
}

export const Navbar: React.FC<NavbarProps> = ({ currentTab, onBack, onOpenNotifications }) => {
  const { theme, toggleTheme } = useTheme();
  const { user } = useAuth();

  const tabLabels: Partial<Record<NavigationTab, string>> = {
    dashboard: 'dashboard',
    employees: 'employees',
    departments: 'departments',
    projects: 'projects',
    tasks: 'tasks',
    'daily-logs': 'daily logs',
    attendance: 'attendance',
    leaves: 'leaves & permissions',
    calendar: 'calendar',
    chats: 'chats',
    meetings: 'meetings',
    documents: 'documents',
    support: 'support tickets',
    announcements: 'announcements',
    roles: 'roles & permissions',
    workflows: 'approval workflows',
    'audit-logs': 'audit logs',
    'org-settings': 'org settings',
  };

  const currentLabel = tabLabels[currentTab] ?? currentTab;

  return (
    <header
      style={{
        height: '46px',
        backgroundColor: 'transparent',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'space-between',
        padding: '0 0.5rem 0.5rem 0.25rem',
        width: '100%',
        boxSizing: 'border-box',
        zIndex: 50,
      }}
    >
      {/* Left section: back arrow + current title + domain pill */}
      <div style={{ display: 'flex', alignItems: 'center', gap: '0.85rem' }}>
        <button
          type="button"
          onClick={onBack}
          style={{
            background: 'none',
            border: 'none',
            cursor: onBack ? 'pointer' : 'default',
            display: 'flex',
            alignItems: 'center',
            gap: '0.45rem',
            color: 'var(--text-primary)',
            padding: '0.25rem 0.4rem',
            borderRadius: '6px',
          }}
          title={onBack ? 'Go back' : undefined}
        >
          <ArrowLeft size={16} style={{ color: 'var(--text-secondary)' }} />
          <span style={{ fontSize: '0.9375rem', fontWeight: 500, textTransform: 'lowercase' }}>
            {currentLabel}
          </span>
        </button>

        {/* Workspace subdomain pill */}
        <div
          style={{
            display: 'inline-flex',
            alignItems: 'center',
            gap: '0.35rem',
            padding: '0.2rem 0.65rem',
            borderRadius: '9999px',
            backgroundColor: 'var(--bg-surface-elevated)',
            border: '1px solid var(--border-subtle)',
            fontSize: '0.75rem',
            color: 'var(--text-secondary)',
          }}
        >
          <Lock size={11} style={{ opacity: 0.6 }} />
          <span>crystalspace.app</span>
        </div>
      </div>

      {/* Center: Live / Demo status badge */}
      <div
        style={{
          display: 'flex',
          alignItems: 'center',
          gap: '0.45rem',
          padding: '0.25rem 0.8rem',
          borderRadius: '9999px',
          backgroundColor: 'rgba(197, 235, 0, 0.12)',
          border: '1px solid rgba(197, 235, 0, 0.28)',
          fontSize: '0.75rem',
          fontWeight: 500,
          color: 'var(--accent-text)',
          cursor: 'pointer',
        }}
      >
        <Sparkles size={13} style={{ color: 'var(--color-accent-deep)' }} />
        <span>crystal workspace</span>
      </div>

      {/* Right controls: search, theme, notifications, user avatar */}
      <div style={{ display: 'flex', alignItems: 'center', gap: '0.75rem' }}>
        {/* Search */}
        <div style={{ position: 'relative', display: 'flex', alignItems: 'center' }}>
          <Search
            size={14}
            style={{
              position: 'absolute',
              left: '0.75rem',
              color: 'var(--text-tertiary)',
              pointerEvents: 'none',
            }}
          />
          <input
            id="navbar-search"
            type="text"
            placeholder="search..."
            style={{
              padding: '0.4rem 2rem 0.4rem 2.1rem',
              fontSize: '0.8125rem',
              backgroundColor: 'var(--bg-surface-elevated)',
              border: '1px solid var(--border-subtle)',
              borderRadius: '9999px',
              color: 'var(--text-primary)',
              width: '180px',
              outline: 'none',
              transition: 'all 0.2s ease',
              textTransform: 'lowercase',
            }}
            onFocus={(e) => {
              e.currentTarget.style.width = '240px';
              e.currentTarget.style.borderColor = 'var(--border-default)';
            }}
            onBlur={(e) => {
              e.currentTarget.style.width = '180px';
              e.currentTarget.style.borderColor = 'var(--border-subtle)';
            }}
          />
        </div>

        {/* Theme switcher */}
        <button
          type="button"
          onClick={toggleTheme}
          style={{
            width: '32px',
            height: '32px',
            borderRadius: '50%',
            border: '1px solid var(--border-subtle)',
            backgroundColor: 'var(--bg-surface-elevated)',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            cursor: 'pointer',
            color: 'var(--text-secondary)',
          }}
          title={`Switch to ${theme === 'dark' ? 'light' : 'dark'} mode`}
          aria-label="Toggle theme"
        >
          {theme === 'dark' ? <Sun size={15} /> : <Moon size={15} />}
        </button>

        {/* Notifications */}
        <button
          type="button"
          onClick={onOpenNotifications}
          style={{
            position: 'relative',
            width: '32px',
            height: '32px',
            borderRadius: '50%',
            border: '1px solid var(--border-subtle)',
            backgroundColor: 'var(--bg-surface-elevated)',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            cursor: 'pointer',
            color: 'var(--text-secondary)',
          }}
          title="Notifications"
          aria-label="Notifications"
        >
          <Bell size={15} />
          <span
            style={{
              position: 'absolute',
              top: '7px',
              right: '7px',
              width: '6px',
              height: '6px',
              borderRadius: '50%',
              backgroundColor: 'var(--color-primary-action)',
            }}
          />
        </button>

        {/* User avatar circle */}
        <div
          style={{
            width: '32px',
            height: '32px',
            borderRadius: '50%',
            background: 'var(--color-primary-gradient)',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            color: '#171b00',
            fontWeight: 600,
            fontSize: '0.75rem',
            cursor: 'pointer',
            border: '1px solid var(--border-subtle)',
          }}
          title={user?.email}
        >
          {user?.email?.charAt(0).toLowerCase() ?? 'u'}
        </div>
      </div>
    </header>
  );
};
