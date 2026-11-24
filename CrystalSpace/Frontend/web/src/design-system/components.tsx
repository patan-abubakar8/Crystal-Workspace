import React, { useEffect, useId, useRef, useState } from 'react';
import { AlertCircle, AlertTriangle, Check, ChevronLeft, ChevronRight, Info, LoaderCircle, Search, Star, X } from 'lucide-react';

type Size = 'sm' | 'md' | 'lg';

export type ButtonVariant = 'primary' | 'secondary' | 'outline' | 'ghost' | 'destructive';

export interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: ButtonVariant;
  size?: Size;
  leftIcon?: React.ReactNode;
  rightIcon?: React.ReactNode;
  loading?: boolean;
}

export interface CardProps extends React.HTMLAttributes<HTMLDivElement> {
  variant?: 'default' | 'outlined' | 'elevated';
}

export function Heading({
  level = 2,
  className = '',
  ...props
}: React.HTMLAttributes<HTMLHeadingElement> & { level?: 1 | 2 | 3 | 4 }) {
  const headingClassName = `ds-heading ds-heading--${level} ${className}`.trim();
  if (level === 1) return <h1 {...props} className={headingClassName} />;
  if (level === 2) return <h2 {...props} className={headingClassName} />;
  if (level === 3) return <h3 {...props} className={headingClassName} />;
  return <h4 {...props} className={headingClassName} />;
}

export function BodyText({ className = '', ...props }: React.HTMLAttributes<HTMLParagraphElement>) {
  return <p {...props} className={`ds-body-text ${className}`.trim()} />;
}

export function Caption({ className = '', ...props }: React.HTMLAttributes<HTMLSpanElement>) {
  return <span {...props} className={`ds-caption ${className}`.trim()} />;
}

export function TextLabel({ className = '', ...props }: React.LabelHTMLAttributes<HTMLLabelElement>) {
  return <label {...props} className={`ds-text-label ${className}`.trim()} />;
}

export function HelperText({ className = '', ...props }: React.HTMLAttributes<HTMLSpanElement>) {
  return <span {...props} className={`ds-helper-text ${className}`.trim()} />;
}

export function ErrorText({ className = '', ...props }: React.HTMLAttributes<HTMLSpanElement>) {
  return <span {...props} role="alert" className={`ds-error-text ${className}`.trim()} />;
}

export function Card({ variant = 'default', className = '', ...props }: CardProps) {
  return <div {...props} className={`ds-card ds-card--${variant} ${className}`.trim()} />;
}

export function Button({
  variant = 'primary',
  size = 'md',
  leftIcon,
  rightIcon,
  loading = false,
  className = '',
  children,
  disabled,
  ...props
}: ButtonProps) {
  return (
    <button
      {...props}
      className={`ds-button ds-button--${variant} ds-button--${size} ${className}`.trim()}
      disabled={disabled || loading}
      aria-busy={loading || undefined}
    >
      {loading ? <LoaderCircle className="ds-spinner" aria-hidden="true" /> : leftIcon}
      {children}
      {!loading && rightIcon}
    </button>
  );
}

export interface AvatarProps {
  name: string;
  src?: string;
  size?: Size;
  status?: 'online' | 'offline' | 'notification';
  variant?: 'default' | 'monochrome';
}

export function Avatar({ name, src, size = 'md', status, variant = 'default' }: AvatarProps) {
  const [imageFailed, setImageFailed] = useState(false);
  const initials = name.trim().split(/\s+/).slice(0, 2).map((part) => part[0]).join('').toUpperCase();

  return (
    <span className={`ds-avatar ds-avatar--${size} ${variant === 'monochrome' ? 'ds-avatar--monochrome' : ''}`} aria-label={name} role="img">
      {src && !imageFailed ? (
        <img src={src} alt="" onError={() => setImageFailed(true)} />
      ) : (
        initials || '?'
      )}
      {status && <span className={`ds-avatar__status ds-avatar__status--${status}`} />}
    </span>
  );
}

export type BadgeVariant = 'neutral' | 'primary' | 'success' | 'warning' | 'error' | 'info';

export function Badge({
  variant = 'neutral',
  children,
}: {
  variant?: BadgeVariant;
  children: React.ReactNode;
}) {
  return <span className={`ds-badge ds-badge--${variant}`}>{children}</span>;
}

export interface TextInputProps extends Omit<React.InputHTMLAttributes<HTMLInputElement>, 'size' | 'prefix'> {
  label?: string;
  hint?: string;
  error?: string;
  leadingIcon?: React.ReactNode;
  trailingIcon?: React.ReactNode;
  prefix?: React.ReactNode;
  suffix?: React.ReactNode;
}

export function TextInput({
  label,
  hint,
  error,
  leadingIcon,
  trailingIcon,
  prefix,
  suffix,
  id,
  className = '',
  ...props
}: TextInputProps) {
  const generatedId = useId();
  const inputId = id ?? generatedId;
  const descriptionId = `${inputId}-description`;

  return (
    <div className={`ds-field ${className}`.trim()}>
      {label && <label className="ds-field__label" htmlFor={inputId}>{label}</label>}
      <span className={`ds-input-wrap ${leadingIcon ? 'has-leading' : ''} ${trailingIcon || error ? 'has-trailing' : ''} ${prefix ? 'has-prefix' : ''} ${suffix ? 'has-suffix' : ''}`}>
        {leadingIcon && <span className="ds-input__icon ds-input__icon--leading">{leadingIcon}</span>}
        {prefix && <span className="ds-input__affix ds-input__affix--prefix">{prefix}</span>}
        <input
          {...props}
          id={inputId}
          className="ds-input"
          aria-invalid={Boolean(error) || undefined}
          aria-describedby={hint || error ? descriptionId : undefined}
        />
        {suffix && <span className="ds-input__affix ds-input__affix--suffix">{suffix}</span>}
        {(trailingIcon || error) && (
          <span className="ds-input__icon ds-input__icon--trailing">
            {error ? <AlertCircle aria-hidden="true" /> : trailingIcon}
          </span>
        )}
      </span>
      {(hint || error) && (
        <span id={descriptionId} className={`ds-field__message ${error ? 'is-error' : ''}`}>
          {error || hint}
        </span>
      )}
    </div>
  );
}

export function CurrencyInput({
  value,
  onChange,
  currencySymbol = '$',
  ...props
}: Omit<TextInputProps, 'type' | 'value' | 'onChange' | 'prefix'> & {
  value: string;
  onChange: (value: string) => void;
  currencySymbol?: string;
}) {
  return (
    <TextInput
      {...props}
      type="text"
      inputMode="decimal"
      value={value}
      prefix={currencySymbol}
      onChange={(event) => {
        const nextValue = event.target.value;
        if (/^\d*\.?\d*$/.test(nextValue)) onChange(nextValue);
      }}
    />
  );
}

export function TextArea({
  label,
  hint,
  error,
  id,
  className = '',
  ...props
}: React.TextareaHTMLAttributes<HTMLTextAreaElement> & { label?: string; hint?: string; error?: string }) {
  const generatedId = useId();
  const inputId = id ?? generatedId;
  const descriptionId = `${inputId}-description`;
  return (
    <div className={`ds-field ${className}`.trim()}>
      {label && <label className="ds-field__label" htmlFor={inputId}>{label}</label>}
      <textarea
        {...props}
        id={inputId}
        className="ds-input ds-textarea"
        aria-invalid={Boolean(error) || undefined}
        aria-describedby={hint || error ? descriptionId : undefined}
      />
      {(hint || error) && <span id={descriptionId} className={`ds-field__message ${error ? 'is-error' : ''}`}>{error || hint}</span>}
    </div>
  );
}

export function Checkbox({
  label,
  checked,
  onChange,
  disabled,
}: {
  label: string;
  checked: boolean;
  onChange: (checked: boolean) => void;
  disabled?: boolean;
}) {
  return (
    <label className={`ds-check ${disabled ? 'is-disabled' : ''}`}>
      <input
        type="checkbox"
        checked={checked}
        disabled={disabled}
        onChange={(event) => onChange(event.target.checked)}
      />
      <span className="ds-check__box" aria-hidden="true">{checked && <Check />}</span>
      <span>{label}</span>
    </label>
  );
}

export function Radio({
  label,
  name,
  value,
  checked,
  onChange,
}: {
  label: string;
  name: string;
  value: string;
  checked: boolean;
  onChange: (value: string) => void;
}) {
  return (
    <label className="ds-check">
      <input type="radio" name={name} value={value} checked={checked} onChange={() => onChange(value)} />
      <span className="ds-radio__dot" aria-hidden="true" />
      <span>{label}</span>
    </label>
  );
}

export function Switch({
  label,
  checked,
  onChange,
  disabled,
}: {
  label: string;
  checked: boolean;
  onChange: (checked: boolean) => void;
  disabled?: boolean;
}) {
  return (
    <button
      type="button"
      className={`ds-switch ${checked ? 'is-checked' : ''}`}
      role="switch"
      aria-checked={checked}
      aria-label={label}
      disabled={disabled}
      onClick={() => onChange(!checked)}
    >
      <span />
    </button>
  );
}

export function Select({
  label,
  options,
  value,
  onChange,
}: {
  label: string;
  options: Array<{ value: string; label: string }>;
  value: string;
  onChange: (value: string) => void;
}) {
  const id = useId();
  return (
    <div className="ds-field">
      <label className="ds-field__label" htmlFor={id}>{label}</label>
      <select id={id} className="ds-input ds-select" value={value} onChange={(event) => onChange(event.target.value)}>
        {options.map((option) => <option key={option.value} value={option.value}>{option.label}</option>)}
      </select>
    </div>
  );
}

export function MultiSelect({
  label,
  options,
  value,
  onChange,
}: {
  label: string;
  options: Array<{ value: string; label: string }>;
  value: string[];
  onChange: (value: string[]) => void;
}) {
  const id = useId();
  const toggle = (item: string) => onChange(value.includes(item) ? value.filter((current) => current !== item) : [...value, item]);
  return (
    <fieldset className="ds-multi-select">
      <legend className="ds-field__label">{label}</legend>
      {options.map((option) => (
        <Checkbox key={option.value} label={option.label} checked={value.includes(option.value)} onChange={() => toggle(option.value)} />
      ))}
      <span className="ds-field__message" id={`${id}-count`}>{value.length} selected</span>
    </fieldset>
  );
}

export function Calendar({
  value,
  onChange,
  minDate,
  maxDate,
  disabledDates = [],
  label = 'Choose a date',
}: {
  value?: Date;
  onChange: (date: Date) => void;
  minDate?: Date;
  maxDate?: Date;
  disabledDates?: Date[];
  label?: string;
}) {
  const [today] = useState(() => new Date());
  const [month, setMonth] = useState(() => new Date(value?.getFullYear() ?? today.getFullYear(), value?.getMonth() ?? today.getMonth(), 1));
  const [focusedDate, setFocusedDate] = useState(() => value ?? today);
  const calendarRef = useRef<HTMLDivElement>(null);
  const firstDay = new Date(month.getFullYear(), month.getMonth(), 1);
  const startOffset = (firstDay.getDay() + 6) % 7;
  const dates = Array.from({ length: 42 }, (_, index) => new Date(month.getFullYear(), month.getMonth(), index - startOffset + 1));
  const weekDays = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
  const dateIsEqual = (left: Date, right: Date) => left.toDateString() === right.toDateString();
  const dateKey = (date: Date) => `${date.getFullYear()}-${date.getMonth()}-${date.getDate()}`;
  const setDisplayedMonth = (nextMonth: Date) => {
    setMonth(new Date(nextMonth.getFullYear(), nextMonth.getMonth(), 1));
    setFocusedDate(new Date(nextMonth.getFullYear(), nextMonth.getMonth(), 1));
  };
  const moveFocus = (event: React.KeyboardEvent<HTMLButtonElement>, date: Date) => {
    const offsets: Record<string, number> = { ArrowLeft: -1, ArrowRight: 1, ArrowUp: -7, ArrowDown: 7 };
    const offset = offsets[event.key];
    if (offset === undefined) return;
    event.preventDefault();
    const nextDate = new Date(date.getFullYear(), date.getMonth(), date.getDate() + offset);
    if (nextDate.getMonth() !== month.getMonth()) setMonth(new Date(nextDate.getFullYear(), nextDate.getMonth(), 1));
    setFocusedDate(nextDate);
    window.requestAnimationFrame(() => calendarRef.current?.querySelector<HTMLButtonElement>(`[data-date="${dateKey(nextDate)}"]`)?.focus());
  };
  const monthLabel = month.toLocaleDateString(undefined, { month: 'long', year: 'numeric' });

  return (
    <div className="ds-calendar" aria-label={label} ref={calendarRef}>
      <div className="ds-calendar__header">
        <button type="button" className="ds-icon-button" aria-label="Previous month" onClick={() => setDisplayedMonth(new Date(month.getFullYear(), month.getMonth() - 1, 1))}><ChevronLeft /></button>
        <div className="ds-calendar__selectors">
          <label>
            <span className="ds-visually-hidden">Month</span>
            <select aria-label="Month" value={month.getMonth()} onChange={(event) => setDisplayedMonth(new Date(month.getFullYear(), Number(event.target.value), 1))}>
              {Array.from({ length: 12 }, (_, index) => <option value={index} key={index}>{new Date(2020, index, 1).toLocaleDateString(undefined, { month: 'long' })}</option>)}
            </select>
          </label>
          <label>
            <span className="ds-visually-hidden">Year</span>
            <select aria-label="Year" value={month.getFullYear()} onChange={(event) => setDisplayedMonth(new Date(Number(event.target.value), month.getMonth(), 1))}>
              {Array.from({ length: 101 }, (_, index) => month.getFullYear() - 50 + index).map((year) => <option value={year} key={year}>{year}</option>)}
            </select>
          </label>
        </div>
        <button type="button" className="ds-icon-button" aria-label="Next month" onClick={() => setDisplayedMonth(new Date(month.getFullYear(), month.getMonth() + 1, 1))}><ChevronRight /></button>
      </div>
      <div className="ds-calendar__grid" role="grid" aria-label={monthLabel}>
        {weekDays.map((day) => <span className="ds-calendar__weekday" role="columnheader" key={day}>{day}</span>)}
        {dates.map((date) => {
          const outOfMonth = date.getMonth() !== month.getMonth();
          const disabled = (minDate && date < new Date(minDate.getFullYear(), minDate.getMonth(), minDate.getDate()))
            || (maxDate && date > new Date(maxDate.getFullYear(), maxDate.getMonth(), maxDate.getDate()))
            || disabledDates.some((disabledDate) => dateIsEqual(date, disabledDate));
          return (
            <button
              type="button"
              role="gridcell"
              key={date.toISOString()}
              data-date={dateKey(date)}
              className={`ds-calendar__day ${outOfMonth ? 'is-outside' : ''} ${value && dateIsEqual(value, date) ? 'is-selected' : ''} ${dateIsEqual(today, date) ? 'is-today' : ''}`}
              disabled={Boolean(disabled)}
              aria-label={date.toLocaleDateString()}
              aria-pressed={Boolean(value && dateIsEqual(value, date))}
              tabIndex={dateIsEqual(focusedDate, date) ? 0 : -1}
              onKeyDown={(event) => moveFocus(event, date)}
              onClick={() => { setFocusedDate(date); onChange(date); }}
            >
              {date.getDate()}
            </button>
          );
        })}
      </div>
    </div>
  );
}

export function DatePicker({
  label,
  value,
  onChange,
  min,
  max,
}: {
  label: string;
  value: Date | undefined;
  onChange: (date: Date | undefined) => void;
  min?: Date;
  max?: Date;
}) {
  const toDateValue = (date: Date | undefined) => date ? `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}` : '';
  return (
    <TextInput
      label={label}
      type="date"
      value={toDateValue(value)}
      min={toDateValue(min)}
      max={toDateValue(max)}
      onChange={(event) => {
        const [year, month, day] = event.target.value.split('-').map(Number);
        onChange(event.target.value ? new Date(year, month - 1, day) : undefined);
      }}
    />
  );
}

export interface DropdownItem {
  id: string;
  label: string;
  icon?: React.ReactNode;
  disabled?: boolean;
  onSelect: () => void;
}

export function DropdownMenu({
  trigger,
  items,
  label = 'Open menu',
}: {
  trigger: React.ReactNode;
  items: DropdownItem[];
  label?: string;
}) {
  const [open, setOpen] = useState(false);
  const menuRef = useRef<HTMLDivElement>(null);
  const triggerRef = useRef<HTMLButtonElement>(null);
  const menuId = useId();

  useEffect(() => {
    if (!open) return;
    const closeOnOutsideClick = (event: PointerEvent) => {
      if (event.target instanceof Node && !menuRef.current?.contains(event.target)) setOpen(false);
    };
    document.addEventListener('pointerdown', closeOnOutsideClick);
    return () => document.removeEventListener('pointerdown', closeOnOutsideClick);
  }, [open]);

  useEffect(() => {
    if (open) menuRef.current?.querySelector<HTMLButtonElement>('[role="menuitem"]:not(:disabled)')?.focus();
  }, [open]);

  return (
    <div className="ds-dropdown" ref={menuRef}>
      <button
        ref={triggerRef}
        className="ds-dropdown__trigger"
        type="button"
        aria-label={label}
        aria-haspopup="menu"
        aria-expanded={open}
        onClick={() => setOpen((current) => !current)}
        onKeyDown={(event) => {
          if (event.key === 'ArrowDown' && !open) {
            event.preventDefault();
            setOpen(true);
          }
        }}
      >
        {trigger}
      </button>
      {open && (
        <div className="ds-dropdown__menu" id={menuId} role="menu" aria-label={label}>
          {items.map((item) => (
            <button
              key={item.id}
              type="button"
              role="menuitem"
              disabled={item.disabled}
              onClick={() => { item.onSelect(); setOpen(false); triggerRef.current?.focus(); }}
              onKeyDown={(event) => {
                if (event.key === 'Escape') {
                  setOpen(false);
                  triggerRef.current?.focus();
                  return;
                }
                if (!['ArrowDown', 'ArrowUp', 'Home', 'End'].includes(event.key)) return;
                event.preventDefault();
                const menuItems = Array.from(menuRef.current?.querySelectorAll<HTMLButtonElement>('[role="menuitem"]:not(:disabled)') ?? []);
                const currentIndex = menuItems.indexOf(event.currentTarget);
                const nextIndex = event.key === 'Home'
                  ? 0
                  : event.key === 'End'
                    ? menuItems.length - 1
                    : (currentIndex + (event.key === 'ArrowDown' ? 1 : -1) + menuItems.length) % menuItems.length;
                menuItems[nextIndex]?.focus();
              }}
            >
              {item.icon}{item.label}
            </button>
          ))}
        </div>
      )}
    </div>
  );
}

export function Dialog({
  open,
  title,
  description,
  children,
  onClose,
  actions,
}: {
  open: boolean;
  title: string;
  description?: string;
  children?: React.ReactNode;
  onClose: () => void;
  actions?: React.ReactNode;
}) {
  const closeRef = useRef<HTMLButtonElement>(null);
  const dialogRef = useRef<HTMLDivElement>(null);
  const onCloseRef = useRef(onClose);
  const titleId = useId();
  const descriptionId = useId();

  useEffect(() => {
    onCloseRef.current = onClose;
  }, [onClose]);

  useEffect(() => {
    if (!open) return;
    const previouslyFocused = document.activeElement instanceof HTMLElement ? document.activeElement : null;
    closeRef.current?.focus();
    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        event.stopPropagation();
        onCloseRef.current();
        return;
      }
      if (event.key !== 'Tab') return;
      const focusable = dialogRef.current?.querySelectorAll<HTMLElement>('button:not(:disabled), input:not(:disabled), select:not(:disabled), textarea:not(:disabled), a[href], [tabindex="0"]');
      if (!focusable?.length) return;
      const first = focusable[0];
      const last = focusable[focusable.length - 1];
      if (event.shiftKey && document.activeElement === first) {
        event.preventDefault();
        last.focus();
      } else if (!event.shiftKey && document.activeElement === last) {
        event.preventDefault();
        first.focus();
      }
    };
    document.addEventListener('keydown', handleKeyDown);
    return () => {
      document.removeEventListener('keydown', handleKeyDown);
      previouslyFocused?.focus();
    };
  }, [open]);

  if (!open) return null;
  return (
    <div className="ds-dialog-backdrop" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose(); }}>
      <div ref={dialogRef} className="ds-dialog" role="dialog" aria-modal="true" aria-labelledby={titleId} aria-describedby={description ? descriptionId : undefined}>
        <header><div><h2 id={titleId}>{title}</h2>{description && <p id={descriptionId}>{description}</p>}</div><button ref={closeRef} type="button" className="ds-icon-button" aria-label="Close dialog" onClick={onClose}><X /></button></header>
        {children && <div className="ds-dialog__body">{children}</div>}
        {actions && <footer>{actions}</footer>}
      </div>
    </div>
  );
}

export function StatusIndicator({
  status,
  label,
}: {
  status: 'online' | 'offline' | 'busy' | 'away';
  label: string;
}) {
  return <span className={`ds-status ds-status--${status}`}><i />{label}</span>;
}

export function Chip({ children, onRemove }: { children: React.ReactNode; onRemove?: () => void }) {
  return <span className="ds-chip">{children}{onRemove && <button type="button" aria-label={`Remove ${String(children)}`} onClick={onRemove}><X /></button>}</span>;
}

export function Rating({
  value,
  max = 5,
  onChange,
  label = 'Rating',
}: {
  value: number;
  max?: number;
  onChange?: (value: number) => void;
  label?: string;
}) {
  return (
    <div className="ds-rating" role={onChange ? 'group' : 'img'} aria-label={`${label}: ${value} of ${max}`}>
      {Array.from({ length: max }, (_, index) => {
        const rating = index + 1;
        return onChange ? (
          <button type="button" key={rating} aria-label={`${rating} of ${max}`} aria-pressed={rating <= value} onClick={() => onChange(rating)} className={rating <= value ? 'is-filled' : ''}><Star /></button>
        ) : <span key={rating} aria-hidden="true" className={rating <= value ? 'is-filled' : ''}><Star /></span>;
      })}
    </div>
  );
}

export function TextLink({ href, children, ...props }: React.AnchorHTMLAttributes<HTMLAnchorElement>) {
  return <a className="ds-link" href={href} {...props}>{children}</a>;
}

export function Tooltip({ label, children }: { label: string; children: React.ReactNode }) {
  return <span className="ds-tooltip" tabIndex={0} aria-label={label}>{children}<span role="tooltip">{label}</span></span>;
}

export function Spinner({ label = 'Loading' }: { label?: string }) {
  return <LoaderCircle className="ds-spinner" role="status" aria-label={label} />;
}

export function Progress({ value, label }: { value: number; label?: string }) {
  const normalized = Math.min(100, Math.max(0, value));
  return (
    <div className="ds-progress-wrap">
      {label && <span>{label}</span>}
      <div className="ds-progress" role="progressbar" aria-valuenow={normalized} aria-valuemin={0} aria-valuemax={100}>
        <span style={{ width: `${normalized}%` }} />
      </div>
    </div>
  );
}

export function Skeleton({ width = '100%', height = 16, rounded = false }: { width?: string; height?: number; rounded?: boolean }) {
  return <span className={`ds-skeleton ${rounded ? 'is-rounded' : ''}`} style={{ width, height }} aria-hidden="true" />;
}

export function Divider({ label }: { label?: string }) {
  return <div className={`ds-divider ${label ? 'has-label' : ''}`} role="separator">{label && <span>{label}</span>}</div>;
}

export function SearchField({
  value,
  onChange,
  placeholder = 'Search',
  label = 'Search',
}: {
  value: string;
  onChange: (value: string) => void;
  placeholder?: string;
  label?: string;
}) {
  return (
    <div className="ds-search">
      <Search aria-hidden="true" />
      <input aria-label={label} value={value} onChange={(event) => onChange(event.target.value)} placeholder={placeholder} />
      {value && <button type="button" aria-label="Clear search" onClick={() => onChange('')}><X /></button>}
    </div>
  );
}

export interface TabItem {
  id: string;
  label: string;
  disabled?: boolean;
  count?: number;
  icon?: React.ReactNode;
}

export function Tabs({
  tabs,
  activeId,
  onChange,
  ariaLabel = 'Showcase tabs',
  variant = 'default',
  className = '',
}: {
  tabs: TabItem[];
  activeId: string;
  onChange: (id: string) => void;
  ariaLabel?: string;
  variant?: 'default' | 'monochrome';
  className?: string;
}) {
  const tabIds = useId();
  return (
    <div className={`ds-tabs ${variant === 'monochrome' ? 'ds-tabs--monochrome' : ''} ${className}`.trim()} role="tablist" aria-label={ariaLabel}>
      {tabs.map((tab) => (
        <button
          key={tab.id}
          id={`${tabIds}-${tab.id}`}
          type="button"
          role="tab"
          aria-selected={activeId === tab.id}
          tabIndex={activeId === tab.id ? 0 : -1}
          disabled={tab.disabled}
          onClick={() => onChange(tab.id)}
          onKeyDown={(event) => {
            if (event.key !== 'ArrowRight' && event.key !== 'ArrowLeft') return;
            event.preventDefault();
            const enabledTabs = Array.from(event.currentTarget.parentElement?.querySelectorAll<HTMLButtonElement>('[role="tab"]:not(:disabled)') ?? []);
            const currentIndex = enabledTabs.indexOf(event.currentTarget);
            const direction = event.key === 'ArrowRight' ? 1 : -1;
            const nextIndex = (currentIndex + direction + enabledTabs.length) % enabledTabs.length;
            enabledTabs[nextIndex]?.focus();
            enabledTabs[nextIndex]?.click();
          }}
        >
          {tab.icon}{tab.label}{tab.count !== undefined && <span className="ds-tab__count">{tab.count}</span>}
        </button>
      ))}
    </div>
  );
}

export function SegmentedControl({
  options,
  value,
  onChange,
  label,
}: {
  options: Array<{ value: string; label: string; disabled?: boolean }>;
  value: string;
  onChange: (value: string) => void;
  label: string;
}) {
  return (
    <div className="ds-segmented" role="group" aria-label={label}>
      {options.map((option) => (
        <button key={option.value} type="button" disabled={option.disabled} aria-pressed={value === option.value} onClick={() => onChange(option.value)}>
          {option.label}
        </button>
      ))}
    </div>
  );
}

export function FormField({
  label,
  hint,
  error,
  children,
}: {
  label: string;
  hint?: string;
  error?: string;
  children: React.ReactElement<React.InputHTMLAttributes<HTMLInputElement>>;
}) {
  const id = useId();
  const controlId = children.props.id ?? id;
  const message = error || hint;
  return (
    <div className="ds-field">
      <label className="ds-field__label" htmlFor={controlId}>{label}</label>
      {React.cloneElement(children, {
        id: controlId,
        'aria-describedby': message ? `${id}-description` : children.props['aria-describedby'],
        'aria-invalid': error ? true : children.props['aria-invalid'],
      })}
      {message && <span id={`${id}-description`} className={`ds-field__message ${error ? 'is-error' : ''}`}>{message}</span>}
    </div>
  );
}

export function EmptyState({
  icon,
  title,
  description,
  action,
}: {
  icon?: React.ReactNode;
  title: string;
  description: string;
  action?: React.ReactNode;
}) {
  return (
    <div className="ds-empty">
      {icon && <div className="ds-empty__icon">{icon}</div>}
      <h3>{title}</h3>
      <p>{description}</p>
      {action}
    </div>
  );
}

export function Pagination({
  page,
  totalPages,
  onChange,
}: {
  page: number;
  totalPages: number;
  onChange: (page: number) => void;
}) {
  return (
    <nav className="ds-pagination" aria-label="Pagination">
      <Button variant="outline" size="sm" aria-label="Previous page" disabled={page <= 1} onClick={() => onChange(page - 1)}>
        <ChevronLeft />
      </Button>
      <span>Page {page} of {totalPages}</span>
      <Button variant="outline" size="sm" aria-label="Next page" disabled={page >= totalPages} onClick={() => onChange(page + 1)}>
        <ChevronRight />
      </Button>
    </nav>
  );
}

export function Toast({
  title,
  description,
  variant = 'success',
  onDismiss,
  action,
  actionLabel,
  onAction,
}: {
  title: string;
  description?: string;
  variant?: 'success' | 'error' | 'warning' | 'info' | 'loading';
  onDismiss?: () => void;
  action?: React.ReactNode;
  actionLabel?: string;
  onAction?: () => void;
}) {
  return (
    <div className={`ds-toast ds-toast--${variant}`} role={variant === 'error' ? 'alert' : 'status'}>
      <span className="ds-toast__mark" aria-hidden="true">
        {variant === 'success' ? <Check /> : variant === 'warning' ? <AlertTriangle /> : variant === 'info' ? <Info /> : variant === 'loading' ? <LoaderCircle className="ds-spinner" /> : <AlertCircle />}
      </span>
      <span className="ds-toast__copy"><strong>{title}</strong>{description && <span>{description}</span>}</span>
      {actionLabel && <Button variant="ghost" size="sm" onClick={onAction}>{actionLabel}</Button>}
      {action}
      {onDismiss && <button className="ds-icon-button" type="button" aria-label="Dismiss notification" onClick={onDismiss}><X /></button>}
    </div>
  );
}
