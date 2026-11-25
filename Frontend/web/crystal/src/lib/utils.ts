import { clsx, type ClassValue } from 'clsx'
import { twMerge } from 'tailwind-merge'

/**
 * Merges Tailwind classes safely.
 * Resolves conflicts (e.g. p-2 vs p-4 → p-4 wins) using tailwind-merge,
 * and handles conditional class logic via clsx.
 */
export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs))
}
