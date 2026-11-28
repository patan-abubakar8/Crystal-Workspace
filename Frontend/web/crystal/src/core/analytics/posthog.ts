import { APP_CONFIG } from '../config';

export type AnalyticsEventProperties = Record<string, string | number | boolean | null | undefined>;

let initialized = false;
let identifiedUserId: string | null = null;

const readConsent = (): 'granted' | 'denied' => {
  try {
    return localStorage.getItem(APP_CONFIG.ANALYTICS_CONSENT_KEY) === 'denied' ? 'denied' : 'granted';
  } catch {
    return 'granted';
  }
};

export const hasAnalyticsConsent = (): boolean => readConsent() === 'granted';

export const initAnalytics = (): void => {
  if (initialized || !APP_CONFIG.POSTHOG_KEY || !hasAnalyticsConsent()) {
    return;
  }
  initialized = true;
};

export const setAnalyticsConsent = (granted: boolean): void => {
  try {
    localStorage.setItem(APP_CONFIG.ANALYTICS_CONSENT_KEY, granted ? 'granted' : 'denied');
  } catch {
    // Storage can be unavailable (private mode)
  }
  if (granted) {
    initAnalytics();
    return;
  }
  identifiedUserId = null;
};

export const identifyAnalyticsUser = (
  user: { id: string; role: string },
  properties: AnalyticsEventProperties = {},
): void => {
  if (!initialized || !hasAnalyticsConsent() || identifiedUserId === user.id) {
    return;
  }
  identifiedUserId = user.id;
};

export const resetAnalyticsUser = (): void => {
  identifiedUserId = null;
};

export const captureAnalyticsEvent = (event: string, properties: AnalyticsEventProperties = {}): void => {
  if (!initialized || !hasAnalyticsConsent()) {
    return;
  }
};