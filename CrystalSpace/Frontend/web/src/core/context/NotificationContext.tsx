import React, { createContext, useContext, useState, useCallback, useMemo } from 'react';
import { Toast as DesignToast } from '../../design-system';

export type NotificationType = 'success' | 'error' | 'warning' | 'info';

export interface NotificationItem {
  id: string;
  type: NotificationType;
  title: string;
  message?: string;
  actionLabel?: string;
  onAction?: () => void;
  duration?: number;
}

interface NotificationContextType {
  notifications: NotificationItem[];
  notify: (
    type: NotificationType,
    title: string,
    message?: string,
    duration?: number,
    actionLabel?: string,
    onAction?: () => void
  ) => void;
  success: (title: string, message?: string, actionLabel?: string, onAction?: () => void) => void;
  error: (title: string, message?: string, actionLabel?: string, onAction?: () => void) => void;
  info: (title: string, message?: string, actionLabel?: string, onAction?: () => void) => void;
  dismiss: (id: string) => void;
}

export interface ToastApi {
  showSuccess: (title: string, message?: string, actionLabel?: string, onAction?: () => void) => void;
  showError: (title: string, message?: string, actionLabel?: string, onAction?: () => void) => void;
  showInfo: (title: string, message?: string, actionLabel?: string, onAction?: () => void) => void;
  showWarning: (title: string, message?: string, actionLabel?: string, onAction?: () => void) => void;
}

const NotificationContext = createContext<NotificationContextType | undefined>(undefined);

export const NotificationProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [notifications, setNotifications] = useState<NotificationItem[]>([]);

  const dismiss = useCallback((id: string) => {
    setNotifications((prev) => prev.filter((item) => item.id !== id));
  }, []);

  const notify = useCallback(
    (
      type: NotificationType,
      title: string,
      message?: string,
      duration: number = 3200,
      actionLabel?: string,
      onAction?: () => void
    ) => {
      const id = `${Date.now()}-${Math.random().toString(36).substring(2, 7)}`;
      const newItem: NotificationItem = { id, type, title, message, duration, actionLabel, onAction };

      // Keep only current notification for ultra-clean pill presence
      setNotifications([newItem]);

      if (duration > 0) {
        setTimeout(() => {
          dismiss(id);
        }, duration);
      }
    },
    [dismiss]
  );

  const success = useCallback(
    (title: string, message?: string, actionLabel?: string, onAction?: () => void) =>
      notify('success', title, message, 3200, actionLabel, onAction),
    [notify]
  );
  const error = useCallback(
    (title: string, message?: string, actionLabel?: string, onAction?: () => void) =>
      notify('error', title, message, 3600, actionLabel, onAction),
    [notify]
  );
  const info = useCallback(
    (title: string, message?: string, actionLabel?: string, onAction?: () => void) =>
      notify('info', title, message, 3200, actionLabel, onAction),
    [notify]
  );

  return (
    <NotificationContext.Provider
      value={{ notifications, notify, success, error, info, dismiss }}
    >
      {children}
      {/* Toast Render Container: Sleek centered pill matching reference */}
      <div id="toast-container" className="toast-container">
        {notifications.map((n) => {
          return (
            <DesignToast
              key={n.id}
              title={n.title}
              description={n.message}
              variant={n.type}
              actionLabel={n.actionLabel}
              onAction={() => {
                n.onAction?.();
                dismiss(n.id);
              }}
              onDismiss={() => dismiss(n.id)}
            />
          );
        })}
      </div>
    </NotificationContext.Provider>
  );
};

export const useNotification = (): NotificationContextType => {
  const context = useContext(NotificationContext);
  if (!context) {
    throw new Error('useNotification must be used within a NotificationProvider');
  }
  return context;
};

export const useToast = (): ToastApi => {
  const context = useNotification();
  const showWarning = useCallback(
    (title: string, message?: string, actionLabel?: string, onAction?: () => void) =>
      context.notify('warning', title, message, 3200, actionLabel, onAction),
    [context.notify]
  );

  return useMemo(
    () => ({
      showSuccess: context.success,
      showError: context.error,
      showInfo: context.info,
      showWarning,
    }),
    [context.success, context.error, context.info, showWarning]
  );
};
