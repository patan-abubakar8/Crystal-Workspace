import React from 'react';
import { ArrowRight, Bell, Check, ChevronRight, Menu, Shield, SlidersHorizontal, UserRound, X } from 'lucide-react';
import { Avatar, Badge, Button, Checkbox, Dialog, SearchField, TextInput } from './components';

export interface AccountPanelItem {
  id: string;
  label: string;
  description?: string;
  icon?: React.ReactNode;
  onSelect: () => void;
}

export function AccountPanel({
  name,
  email,
  avatarSrc,
  items,
  onSignOut,
  presentation = 'panel',
}: {
  name: string;
  email: string;
  avatarSrc?: string;
  items: AccountPanelItem[];
  onSignOut?: () => void;
  presentation?: 'panel' | 'bottom-sheet';
}) {
  return (
    <section className={`ds-organism ds-account-panel ds-account-panel--${presentation}`} aria-label="Account">
      <header className="ds-account-panel__profile">
        <Avatar name={name} src={avatarSrc} size="lg" />
        <div><h2>{name}</h2><p>{email}</p></div>
      </header>
      <nav aria-label="Account settings">
        {items.map((item) => (
          <button type="button" key={item.id} onClick={item.onSelect}>
            {item.icon ?? <UserRound />}
            <span><strong>{item.label}</strong>{item.description && <small>{item.description}</small>}</span>
            <ChevronRight />
          </button>
        ))}
      </nav>
      {onSignOut && <Button variant="outline" onClick={onSignOut}>Sign out</Button>}
    </section>
  );
}

export interface FilterOption {
  id: string;
  label: string;
  checked: boolean;
}

export interface FilterSection {
  id: string;
  title: string;
  options: FilterOption[];
}

export function FilterPanel({
  sections,
  onChange,
  onApply,
  onReset,
}: {
  sections: FilterSection[];
  onChange: (sectionId: string, optionId: string, checked: boolean) => void;
  onApply: () => void;
  onReset: () => void;
}) {
  return (
    <section className="ds-organism ds-filter-panel" aria-label="Filters">
      <header><div><SlidersHorizontal /><h2>Filters</h2></div><Button variant="ghost" size="sm" onClick={onReset}>Reset</Button></header>
      {sections.map((section) => (
        <fieldset key={section.id}>
          <legend>{section.title}</legend>
          {section.options.map((option) => (
            <Checkbox key={option.id} label={option.label} checked={option.checked} onChange={(checked) => onChange(section.id, option.id, checked)} />
          ))}
        </fieldset>
      ))}
      <Button onClick={onApply}>Apply filters</Button>
    </section>
  );
}

export function ContentCard({
  title,
  description,
  image,
  category,
  metadata,
  status,
  orientation = 'vertical',
  action,
}: {
  title: string;
  description: string;
  image?: string;
  category?: string;
  metadata?: string;
  status?: string;
  orientation?: 'vertical' | 'horizontal';
  action?: { label: string; onClick: () => void };
}) {
  return (
    <article className={`ds-organism ds-content-card ds-content-card--${orientation}`}>
      {image ? <img src={image} alt="" /> : <div className="ds-content-card__placeholder"><UserRound /></div>}
      <div className="ds-content-card__content">
        {category && <Badge variant="primary">{category}</Badge>}
        <div className="ds-content-card__heading"><h2>{title}</h2>{status && <Badge variant="success">{status}</Badge>}</div>
        <p>{description}</p>
        {metadata && <small>{metadata}</small>}
        {action && <Button variant="outline" rightIcon={<ArrowRight />} onClick={action.onClick}>{action.label}</Button>}
      </div>
    </article>
  );
}

export interface OrderLine {
  id: string;
  title: string;
  detail?: string;
  quantity?: number;
  price: number;
}

export function OrderSummary({
  items,
  shipping = 0,
  tax = 0,
  discount = 0,
  currency = 'USD',
}: {
  items: OrderLine[];
  shipping?: number;
  tax?: number;
  discount?: number;
  currency?: string;
}) {
  const subtotal = items.reduce((sum, item) => sum + item.price * (item.quantity ?? 1), 0);
  const formatter = new Intl.NumberFormat(undefined, { style: 'currency', currency });
  return (
    <section className="ds-organism ds-order-summary" aria-label="Order summary">
      <h2>Order summary</h2>
      {items.map((item) => <div className="ds-order-summary__line" key={item.id}><span>{item.title}<small>{item.detail}{item.quantity && item.quantity > 1 ? ` · Qty ${item.quantity}` : ''}</small></span><strong>{formatter.format(item.price * (item.quantity ?? 1))}</strong></div>)}
      <div className="ds-order-summary__line"><span>Subtotal</span><strong>{formatter.format(subtotal)}</strong></div>
      <div className="ds-order-summary__line"><span>Shipping</span><strong>{formatter.format(shipping)}</strong></div>
      <div className="ds-order-summary__line"><span>Tax</span><strong>{formatter.format(tax)}</strong></div>
      {discount > 0 && <div className="ds-order-summary__line"><span>Discount</span><strong>-{formatter.format(discount)}</strong></div>}
      <div className="ds-order-summary__total"><span>Total</span><strong>{formatter.format(subtotal + shipping + tax - discount)}</strong></div>
    </section>
  );
}

export function ConfirmationDialog({
  open,
  title,
  description,
  confirmLabel = 'Confirm',
  cancelLabel = 'Cancel',
  destructive = false,
  onConfirm,
  onCancel,
}: {
  open: boolean;
  title: string;
  description: string;
  confirmLabel?: string;
  cancelLabel?: string;
  destructive?: boolean;
  onConfirm: () => void;
  onCancel: () => void;
}) {
  return (
    <Dialog
      open={open}
      title={title}
      description={description}
      onClose={onCancel}
      actions={<><Button variant="outline" onClick={onCancel}>{cancelLabel}</Button><Button variant={destructive ? 'destructive' : 'primary'} onClick={onConfirm}>{confirmLabel}</Button></>}
    />
  );
}

export function SearchFilterToolbar({
  search,
  onSearchChange,
  onFilterClick,
  actions,
}: {
  search: string;
  onSearchChange: (value: string) => void;
  onFilterClick: () => void;
  actions?: React.ReactNode;
}) {
  return (
    <div className="ds-search-toolbar">
      <SearchField value={search} onChange={onSearchChange} />
      <Button variant="outline" leftIcon={<SlidersHorizontal />} onClick={onFilterClick}>Filters</Button>
      {actions}
    </div>
  );
}

export function SettingsItem({
  icon = <Shield />,
  title,
  description,
  action,
}: {
  icon?: React.ReactNode;
  title: string;
  description: string;
  action?: React.ReactNode;
}) {
  return <div className="ds-settings-item"><span>{icon}</span><div><strong>{title}</strong><p>{description}</p></div>{action}</div>;
}

export function NotificationCenter({
  count,
  children,
}: {
  count: number;
  children: React.ReactNode;
}) {
  return <section className="ds-notification-center"><header><h2>Notifications</h2><Badge variant="primary">{count}</Badge><Bell /></header><div>{children}</div></section>;
}

export function FilterDrawer({
  open,
  title = 'Filters',
  onClose,
  children,
  onApply,
}: {
  open: boolean;
  title?: string;
  onClose: () => void;
  children: React.ReactNode;
  onApply: () => void;
}) {
  return <Dialog open={open} title={title} onClose={onClose} actions={<><Button variant="outline" onClick={onClose}>Cancel</Button><Button onClick={onApply}>Apply filters</Button></>}><div className="ds-filter-drawer__content">{children}</div></Dialog>;
}

export function PriceRange({
  min,
  max,
  onMinChange,
  onMaxChange,
}: {
  min: string;
  max: string;
  onMinChange: (value: string) => void;
  onMaxChange: (value: string) => void;
}) {
  return <div className="ds-price-range"><TextInput type="number" label="Minimum price" min={0} value={min} onChange={(event) => onMinChange(event.target.value)} /><TextInput type="number" label="Maximum price" min={0} value={max} onChange={(event) => onMaxChange(event.target.value)} /></div>;
}

export function NotificationSettingsItem({ enabled, onChange }: { enabled: boolean; onChange: (enabled: boolean) => void }) {
  return <SettingsItem icon={<Bell />} title="Notifications" description={enabled ? 'Notifications are enabled.' : 'Notifications are paused.'} action={<button type="button" role="switch" aria-checked={enabled} onClick={() => onChange(!enabled)}><span className="ds-switch__thumb" /><span className="ds-visually-hidden">Toggle notifications</span></button>} />;
}

export function DialogAction({ label, onClick }: { label: string; onClick: () => void }) {
  return <Button variant="ghost" rightIcon={<ArrowRight />} onClick={onClick}>{label}</Button>;
}

export function FormSection({ title, description, children }: { title: string; description?: string; children: React.ReactNode }) {
  return <section className="ds-form-section"><header><h2>{title}</h2>{description && <p>{description}</p>}</header><div>{children}</div></section>;
}

export function FilterChip({ label, onRemove }: { label: string; onRemove: () => void }) {
  return <button className="ds-filter-chip" type="button" onClick={onRemove}>{label}<X aria-hidden="true" /></button>;
}

export function PageHeader({ title, description, breadcrumbs, actions }: { title: string; description?: string; breadcrumbs?: string[]; actions?: React.ReactNode }) {
  return <header className="ds-page-header">{breadcrumbs && <nav aria-label="Breadcrumbs">{breadcrumbs.map((crumb, index) => <React.Fragment key={`${crumb}-${index}`}>{index > 0 && <ChevronRight />}{crumb}</React.Fragment>)}</nav>}<div><div><h1>{title}</h1>{description && <p>{description}</p>}</div>{actions}</div></header>;
}

export function DialogTypeIcon({ type }: { type: 'update' | 'delete' }) {
  return <span className={`ds-dialog-type-icon ds-dialog-type-icon--${type}`}>{type === 'delete' ? <Check /> : <Bell />}</span>;
}

export interface NavigationItem {
  id: string;
  label: string;
  icon: React.ReactNode;
  badge?: number;
}

export function MobileBottomNavigation({
  items,
  activeId,
  onChange,
}: {
  items: NavigationItem[];
  activeId: string;
  onChange: (id: string) => void;
}) {
  return (
    <nav className="ds-bottom-navigation" aria-label="Primary navigation">
      {items.map((item) => (
        <button type="button" key={item.id} aria-current={activeId === item.id ? 'page' : undefined} onClick={() => onChange(item.id)}>
          <span className="ds-bottom-navigation__icon">{item.icon}{item.badge !== undefined && <span className="ds-bottom-navigation__badge">{item.badge}</span>}</span>
          <span>{item.label}</span>
        </button>
      ))}
    </nav>
  );
}

export function DesktopTopNavigation({
  items,
  activeId,
  onChange,
}: {
  items: NavigationItem[];
  activeId: string;
  onChange: (id: string) => void;
}) {
  return (
    <nav className="ds-top-navigation" aria-label="Primary navigation">
      {items.map((item) => (
        <button type="button" key={item.id} aria-current={activeId === item.id ? 'page' : undefined} onClick={() => onChange(item.id)}>
          {item.icon}{item.label}{item.badge !== undefined && <Badge variant="primary">{item.badge}</Badge>}
        </button>
      ))}
    </nav>
  );
}

export interface DataColumn<Row> {
  id: string;
  header: string;
  render: (row: Row) => React.ReactNode;
}

export function DataTable<Row extends { id: string | number }>({
  columns,
  rows,
  caption,
  emptyMessage = 'No data to display.',
}: {
  columns: DataColumn<Row>[];
  rows: Row[];
  caption: string;
  emptyMessage?: string;
}) {
  return (
    <div className="ds-data-table-wrap">
      <table className="ds-data-table">
        <caption>{caption}</caption>
        <thead><tr>{columns.map((column) => <th scope="col" key={column.id}>{column.header}</th>)}</tr></thead>
        <tbody>
          {rows.length ? rows.map((row) => <tr key={row.id}>{columns.map((column) => <td key={column.id}>{column.render(row)}</td>)}</tr>) : <tr><td colSpan={columns.length}>{emptyMessage}</td></tr>}
        </tbody>
      </table>
    </div>
  );
}

export function ModalFooter({ children }: { children: React.ReactNode }) {
  return <footer className="ds-modal-footer">{children}</footer>;
}

export function CardCollection({ children, label }: { children: React.ReactNode; label: string }) {
  return <section className="ds-card-collection" aria-label={label}>{children}</section>;
}

export function SidebarNavigation({
  title,
  items,
  activeId,
  onChange,
}: {
  title?: string;
  items: NavigationItem[];
  activeId: string;
  onChange: (id: string) => void;
}) {
  return (
    <nav className="ds-sidebar-navigation" aria-label={title ?? 'Sidebar navigation'}>
      {title && <span>{title}</span>}
      {items.map((item) => (
        <button type="button" key={item.id} aria-current={activeId === item.id ? 'page' : undefined} onClick={() => onChange(item.id)}>
          {item.icon}{item.label}{item.badge !== undefined && <Badge variant="neutral">{item.badge}</Badge>}
        </button>
      ))}
    </nav>
  );
}

export function MobileTopBar({
  title,
  onMenu,
  actions,
}: {
  title: string;
  onMenu: () => void;
  actions?: React.ReactNode;
}) {
  return <header className="ds-mobile-topbar"><button type="button" aria-label="Open navigation" onClick={onMenu}><Menu aria-hidden="true" /></button><strong>{title}</strong><div>{actions}</div></header>;
}
