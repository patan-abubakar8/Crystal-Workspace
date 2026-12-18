import React, { createContext, useContext, useCallback, useMemo } from 'react';
import { toast } from 'sonner';

export type NotificationType = 'success' | 'error' | 'warning' | 'info';

interface NotificationContextType {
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
}

const NotificationContext = createContext<NotificationContextType | undefined>(undefined);

export const NotificationProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const notify = useCallback(
        (
            type: NotificationType,
            title: string,
            message?: string,
            duration: number = 4000,
            actionLabel?: string,
            onAction?: () => void
        ) => {
            const options = {
                duration,
                action: actionLabel && onAction ? { label: actionLabel, onClick: onAction } : undefined,
                className: type === 'error' ? 'border-destructive' : '',
            };

            // Combine title + message into a single string to keep toast single-line
            const label = message ? `${title} — ${message}` : title

            if (type === 'success') {
                toast.success(label, options);
            } else if (type === 'error') {
                toast.error(label, options);
            } else if (type === 'warning') {
                toast.warning(label, options);
            } else {
                toast.info(label, options);
            }
        },
        []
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

    const value = useMemo(() => ({ notify, success, error, info }), [notify, success, error, info]);

    return <NotificationContext.Provider value={value}>{children}</NotificationContext.Provider>;
};

export const useNotification = (): NotificationContextType => {
    const context = useContext(NotificationContext);
    if (!context) {
        throw new Error('useNotification must be used within a NotificationProvider');
    }
    return context;
};
