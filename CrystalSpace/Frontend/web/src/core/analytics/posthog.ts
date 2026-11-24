import posthog from 'posthog-js';
import { APP_CONFIG } from '../config';

/**
 * PostHog Session Replay wiring.
 *
 * The browser only talks to PostHog when a project token is configured
 * (VITE_POSTHOG_KEY) and the user has not opted out of analytics. Opting out
 * (setAnalyticsConsent(false)) stops recording, stops capturing and clears the
 * PostHog identity; opting back in resumes both.
 */

let initialized = false;
let identifiedUserId: string | null = null;

export type AnalyticsEventProperties = Record<string, string | number | boolean | null | undefined>;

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

  posthog.init(APP_CONFIG.POSTHOG_KEY, {
    api_host: APP_CONFIG.POSTHOG_HOST,
    person_profiles: 'identified_only',
    respect_dnt: true,
    session_recording: {
      // Employee data is sensitive: mask every input, and let screens opt out
      // with the standard PostHog `ph-no-capture` class or `data-ph-mask`.
      maskAllInputs: true,
      maskTextSelector: '[data-ph-mask]',
      blockSelector: '.ph-no-capture',
    },
  });

  initialized = true;
};

export const setAnalyticsConsent = (granted: boolean): void => {
  try {
    localStorage.setItem(APP_CONFIG.ANALYTICS_CONSENT_KEY, granted ? 'granted' : 'denied');
  } catch {
    // Storage can be unavailable (private mode); analytics stays off in that case.
  }

  if (granted) {
    initAnalytics();
    if (initialized) {
      posthog.opt_in_capturing();
      posthog.startSessionRecording();
    }
    return;
  }

  if (initialized) {
    posthog.stopSessionRecording();
    posthog.opt_out_capturing();
    posthog.reset();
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

  posthog.identify(user.id, { role: user.role, ...properties });
  identifiedUserId = user.id;
};

export const resetAnalyticsUser = (): void => {
  identifiedUserId = null;
  if (initialized) {
    posthog.reset();
  }
};

export const captureAnalyticsEvent = (event: string, properties: AnalyticsEventProperties = {}): void => {
  if (!initialized || !hasAnalyticsConsent()) {
    return;
  }

  posthog.capture(event, properties);
};
