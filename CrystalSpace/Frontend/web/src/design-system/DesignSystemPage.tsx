import { createContext, useContext, useMemo, useState } from 'react';
import { ArrowRight, Bell, BriefcaseBusiness, Check, Copy, Search, Sparkles, Users } from 'lucide-react';
import {
  Avatar,
  Badge,
  Button,
  Calendar,
  Checkbox,
  Chip,
  Card,
  CurrencyInput,
  DatePicker,
  Dialog,
  Divider,
  DropdownMenu,
  EmptyState,
  FormField,
  MultiSelect,
  Pagination,
  Progress,
  Rating,
  Radio,
  SearchField,
  Select,
  SegmentedControl,
  Skeleton,
  StatusIndicator,
  Switch,
  Tabs,
  TextArea,
  TextLink,
  TextInput,
  Toast,
  Tooltip,
  Spinner,
} from './components';
import { colorFamilies, radiusTokens, shadowTokens, spacingTokens, typographyTokens } from './tokens';
import { AccountPanel, ContentCard, FilterPanel, OrderSummary } from './patterns';
import './showcase.css';

const navigation = [
  { id: 'overview', label: 'Overview', keywords: 'design system' },
  { id: 'foundations', label: 'Foundations', keywords: 'foundations tokens' },
  { id: 'colors', label: 'Colors', keywords: 'colors palette primary info success warning error neutral' },
  { id: 'typography', label: 'Typography', keywords: 'typography font heading body caption label' },
  { id: 'spacing', label: 'Spacing', keywords: 'spacing scale 4px' },
  { id: 'radius', label: 'Border radius', keywords: 'radius border rounded shape' },
  { id: 'shadows', label: 'Shadows', keywords: 'shadows elevation card dialog dropdown navigation' },
  { id: 'icons', label: 'Icons', keywords: 'icons sizes lucide' },
  { id: 'atoms', label: 'Atoms', keywords: 'atoms button avatar badge input checkbox radio switch select tooltip spinner progress skeleton divider' },
  { id: 'molecules', label: 'Molecules', keywords: 'molecules form field search tabs empty state pagination toast' },
  { id: 'organisms', label: 'Organisms', keywords: 'organisms account filter content card order summary navigation dialog' },
];
const ShowcaseSearchContext = createContext('');

function ExampleCard({
  title,
  code,
  children,
}: {
  title: string;
  code: string;
  children: React.ReactNode;
}) {
  const searchValue = useContext(ShowcaseSearchContext).trim().toLowerCase();
  const [copied, setCopied] = useState(false);
  const [copyError, setCopyError] = useState('');

  const copyCode = async () => {
    if (!navigator.clipboard?.writeText) {
      setCopyError('Clipboard access is unavailable in this browser context.');
      return;
    }
    try {
      await navigator.clipboard.writeText(code);
      setCopied(true);
      setCopyError('');
      window.setTimeout(() => setCopied(false), 1800);
    } catch {
      setCopyError('Could not copy the example. Check clipboard permissions and try again.');
    }
  };

  if (searchValue && !`${title} ${code}`.toLowerCase().includes(searchValue)) return null;

  return (
    <article className="ds-example">
      <header className="ds-example__header">
        <h3>{title}</h3>
        <button className="ds-copy-button" type="button" onClick={copyCode} aria-label={`Copy ${title} example`}>
          {copied ? <Check /> : <Copy />}{copied ? 'Copied' : 'Copy'}
        </button>
      </header>
      <div className="ds-example__preview">{children}</div>
      <pre className="ds-example__code"><code>{code}</code></pre>
      {copyError && <p className="ds-copy-error" role="status">{copyError}</p>}
    </article>
  );
}

export function DesignSystemPage() {
  const [query, setQuery] = useState('');
  const [checkbox, setCheckbox] = useState(true);
  const [radio, setRadio] = useState('team');
  const [enabled, setEnabled] = useState(true);
  const [selectValue, setSelectValue] = useState('active');
  const [tab, setTab] = useState('profile');
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(2);
  const [notice, setNotice] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [selectedDate, setSelectedDate] = useState<Date>();
  const [today] = useState(() => new Date());
  const [copyFeedback, setCopyFeedback] = useState('');
  const [organismFilters, setOrganismFilters] = useState({ active: true, pending: false });
  const [multiSelected, setMultiSelected] = useState<string[]>(['design']);
  const [rating, setRating] = useState(4);
  const [dateField, setDateField] = useState<Date>();
  const [currencyValue, setCurrencyValue] = useState('129.60');
  const [segmented, setSegmented] = useState('cards');
  const [showChip, setShowChip] = useState(true);

  const visibleNavigation = useMemo(() => {
    const normalized = query.trim().toLowerCase();
    if (!normalized) return navigation;
    return navigation.filter((item) => `${item.label} ${item.keywords}`.toLowerCase().includes(normalized));
  }, [query]);

  const scrollTo = (id: string) => {
    document.getElementById(`ds-${id}`)?.scrollIntoView({ behavior: 'smooth', block: 'start' });
  };

  const readToken = (token: string) => getComputedStyle(document.documentElement).getPropertyValue(token).trim();
  const copyText = async (value: string, label: string) => {
    if (!navigator.clipboard?.writeText) {
      setCopyFeedback('Clipboard access is unavailable in this browser context.');
      return;
    }
    try {
      await navigator.clipboard.writeText(value);
      setCopyFeedback(`${label} copied.`);
    } catch {
      setCopyFeedback(`Could not copy ${label}. Check clipboard permissions and try again.`);
    }
  };

  return (
    <div className="ds-showcase">
      <aside className="ds-showcase__sidebar" aria-label="Design system sections">
        <a className="ds-showcase__brand" href="#ds-overview" onClick={(event) => { event.preventDefault(); scrollTo('overview'); }}>
          <span><Sparkles /></span>
          <span>Design system<small>CrystalSpace UI</small></span>
        </a>
        <label className="ds-showcase__nav-search">
          <Search aria-hidden="true" />
          <input value={query} onChange={(event) => setQuery(event.target.value)} placeholder="Find a component" aria-label="Find a design system section" />
        </label>
        <nav>
          {visibleNavigation.map((item) => (
            <button type="button" key={item.id} onClick={() => scrollTo(item.id)}>{item.label}</button>
          ))}
          {!visibleNavigation.length && <p className="ds-showcase__no-results">No matching sections.</p>}
        </nav>
        <p className="ds-showcase__version">Design foundations · v1</p>
      </aside>

      <ShowcaseSearchContext.Provider value={query}>
      <main className="ds-showcase__main">
        <header className="ds-showcase__page-heading">
          <div>
            <p className="ds-eyebrow">FOUNDATIONS & COMPONENTS</p>
            <h1>Design system</h1>
            <p>A shared, accessible UI foundation for consistent product experiences.</p>
          </div>
          <Badge variant="success">Ready to explore</Badge>
        </header>

        <section className="ds-section ds-overview" id="ds-overview">
          <div className="ds-overview__copy">
            <span className="ds-overview__icon"><Sparkles /></span>
            <div>
              <p className="ds-eyebrow">CRYSTALSPACE UI</p>
              <h2>Design with clarity.</h2>
              <p>Reusable tokens and accessible components, designed to work together while existing product flows remain intact.</p>
              <Button rightIcon={<ArrowRight />} onClick={() => scrollTo('foundations')}>Explore foundations</Button>
            </div>
          </div>
          <div className="ds-overview__stats">
            <div><strong>5</strong><span>semantic color families</span></div>
            <div><strong>4px</strong><span>base spacing unit</span></div>
            <div><strong>WCAG</strong><span>accessible patterns</span></div>
          </div>
        </section>

        <section className="ds-section" id="ds-foundations">
          <div className="ds-section__heading"><p className="ds-eyebrow">01 · FOUNDATIONS</p><h2>Design tokens</h2><p>Consistent visual choices exposed as CSS custom properties.</p></div>

          <div className="ds-panel" id="ds-colors">
            <h3>Colors</h3>
            <p className="ds-muted">Select a swatch to copy its resolved value.</p>
            <div className="ds-color-groups">
              {colorFamilies.map((family) => (
                <div className="ds-color-family" key={family.prefix}>
                  <h4>{family.name}</h4>
                  <div className="ds-color-swatches">
                    {family.shades.map((shade) => {
                      const suffix = family.prefix === 'neutral' ? shade : shade === 'main' ? '' : `-${shade}`;
                      const token = `--ds-color-${family.prefix}${suffix ? `-${suffix}` : ''}`;
                      const color = readToken(token);
                      return (
                        <button
                          key={shade}
                          className="ds-color-swatch"
                          type="button"
                          title={`Copy ${token}`}
                          onClick={() => { void copyText(color, token); }}
                        >
                          <span style={{ backgroundColor: `var(${token})` }} />
                          <strong>{shade}</strong>
                          <small>{color.toUpperCase()}</small>
                        </button>
                      );
                    })}
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="ds-panel" id="ds-typography">
            <h3>Typography</h3>
            <div className="ds-type-list">
              {typographyTokens.map(([label, token]) => (
                <div className="ds-type-row" key={token}>
                  <span>{label}<small>{token}</small></span>
                  <strong style={{ fontSize: `var(${token})` }}>CrystalSpace people, better connected.</strong>
                </div>
              ))}
            </div>
          </div>

          <div className="ds-foundation-grid">
            <div className="ds-panel" id="ds-spacing">
              <h3>Spacing · 4px base</h3>
              <div className="ds-scale-list">
                {spacingTokens.map((step) => {
                  const token = `--ds-space-${step}`;
                  return <div key={step}><code>{token}</code><span style={{ width: `var(${token})` }} /><small>{readToken(token) || '0'}</small></div>;
                })}
              </div>
            </div>
            <div className="ds-panel" id="ds-radius">
              <h3>Border radius</h3>
              <div className="ds-radius-list">
                {radiusTokens.map((step) => <div key={step}><span style={{ borderRadius: `var(--ds-radius-${step})` }} /><code>{step === 'full' ? step : `--ds-radius-${step}`}</code></div>)}
              </div>
            </div>
            <div className="ds-panel" id="ds-shadows">
              <h3>Elevation</h3>
              <div className="ds-shadow-list">
                {shadowTokens.map(([label, token]) => <div key={token} style={{ boxShadow: `var(${token})` }}>{label}<code>{token}</code></div>)}
              </div>
            </div>
            <div className="ds-panel ds-foundation-details">
              <h3>More foundations</h3>
              <p><strong>Font:</strong> DM Sans with system fallback</p>
              <p><strong>Breakpoints:</strong> 640, 768, 1024, 1280px</p>
              <p><strong>Motion:</strong> 120 / 200 / 300ms with reduced-motion support</p>
              <p><strong>Elevation:</strong> card, dialog, dropdown, navigation</p>
              <p><strong>Focus:</strong> semantic green ring on keyboard focus</p>
            </div>
          </div>
          <div className="ds-panel" id="ds-icons">
            <h3>Icons</h3>
            <p className="ds-muted">Use the installed Lucide icon set with shared sizing tokens.</p>
            <div className="ds-icon-reference">
              <span><Search style={{ width: 'var(--ds-icon-sm)', height: 'var(--ds-icon-sm)' }} />16px · compact</span>
              <span><Users style={{ width: 'var(--ds-icon-md)', height: 'var(--ds-icon-md)' }} />20px · default</span>
              <span><Bell style={{ width: 'var(--ds-icon-lg)', height: 'var(--ds-icon-lg)' }} />24px · prominent</span>
            </div>
          </div>
        </section>

        <section className="ds-section" id="ds-atoms">
          <div className="ds-section__heading"><p className="ds-eyebrow">02 · ATOMS</p><h2>Building blocks</h2><p>Individual components with variants, states and keyboard support.</p></div>
          <div className="ds-example-grid">
            <ExampleCard title="Buttons" code={'<Button variant="primary" size="md">Save changes</Button>'}>
              <div className="ds-preview-row">
                <Button size="sm">Small</Button><Button>Primary</Button><Button variant="secondary">Secondary</Button>
                <Button variant="outline">Outlined</Button><Button variant="ghost">Ghost</Button><Button variant="destructive">Delete</Button>
                <Button loading>Saving</Button>
              </div>
            </ExampleCard>
            <ExampleCard title="Card and currency input" code={'<Card variant="elevated">...</Card>\n<CurrencyInput value={amount} onChange={setAmount} />'}>
              <Card variant="elevated"><strong>Quarterly team plan</strong><p className="ds-muted">Shared component card with token-based radius and elevation.</p></Card>
              <CurrencyInput label="Monthly price" value={currencyValue} onChange={setCurrencyValue} />
            </ExampleCard>
            <ExampleCard title="Avatars and status" code={'<Avatar name="Ava Green" size="md" status="online" />'}>
              <div className="ds-preview-row"><Avatar name="Ava Green" size="sm" /><Avatar name="Jordan Lee" status="online" /><Avatar name="Morgan Chen" size="lg" status="notification" /><StatusIndicator status="online" label="Available" /></div>
            </ExampleCard>
            <ExampleCard title="Badges" code={'<Badge variant="success">Active</Badge>'}>
              <div className="ds-preview-row">{(['neutral', 'primary', 'success', 'warning', 'error', 'info'] as const).map((tone) => <Badge key={tone} variant={tone}>{tone}</Badge>)}</div>
            </ExampleCard>
            <ExampleCard title="Inputs" code={'<TextInput label="Work email" type="email" placeholder="you@company.com" />'}>
              <div className="ds-preview-grid"><TextInput label="Work email" type="email" placeholder="you@company.com" /><TextInput label="Validation" value="invalid" readOnly error="Enter a valid email address." /></div>
            </ExampleCard>
            <ExampleCard title="Selection controls" code={'<Checkbox label="Subscribe to updates" checked={checked} onChange={setChecked} />'}>
              <div className="ds-preview-grid"><Checkbox label="Email me product updates" checked={checkbox} onChange={setCheckbox} /><Radio name="team" value="team" label="Team workspace" checked={radio === 'team'} onChange={setRadio} /><Radio name="team" value="personal" label="Personal workspace" checked={radio === 'personal'} onChange={setRadio} /><span className="ds-inline-control"><Switch label="Enable notifications" checked={enabled} onChange={setEnabled} /> Notifications</span></div>
            </ExampleCard>
            <ExampleCard title="Select, tooltip and status" code={'<Select label="Status" options={options} value={value} onChange={setValue} />'}>
              <div className="ds-preview-row"><Select label="Status" options={[{ value: 'active', label: 'Active' }, { value: 'pending', label: 'Pending' }]} value={selectValue} onChange={setSelectValue} /><Tooltip label="Helpful context"><Button variant="outline">Hover or focus</Button></Tooltip><Progress value={65} label="Setup progress" /></div>
            </ExampleCard>
            <ExampleCard title="Dropdown menu" code={'<DropdownMenu trigger={<span>Actions</span>} items={items} />'}>
              <DropdownMenu
                label="More component actions"
                trigger={<>Actions <ArrowRight size={14} /></>}
                items={[
                  { id: 'edit', label: 'Edit details', onSelect: () => setCopyFeedback('Edit action selected.') },
                  { id: 'share', label: 'Share component', onSelect: () => setCopyFeedback('Share action selected.') },
                ]}
              />
            </ExampleCard>
            <ExampleCard title="Calendar" code={'<Calendar value={date} onChange={setDate} minDate={new Date()} />'}>
              <Calendar value={selectedDate} onChange={setSelectedDate} minDate={today} />
            </ExampleCard>
            <ExampleCard title="Skeleton and divider" code={'<Skeleton width="160px" height={18} />'}>
              <div className="ds-preview-grid"><Skeleton width="180px" height={18} /><Skeleton width="60%" height={14} /><Divider label="OR" /></div>
            </ExampleCard>
            <ExampleCard title="Text area, multi-select and date input" code={'<TextArea label="Description" />\n<MultiSelect label="Teams" options={options} value={selected} onChange={setSelected} />'}>
              <TextArea label="Description" placeholder="Share a few details..." rows={2} />
              <MultiSelect
                label="Departments"
                options={[{ value: 'design', label: 'Design' }, { value: 'engineering', label: 'Engineering' }, { value: 'people', label: 'People operations' }]}
                value={multiSelected}
                onChange={setMultiSelected}
              />
              <DatePicker label="Start date" value={dateField} onChange={setDateField} />
            </ExampleCard>
            <ExampleCard title="Rating, chip, link and spinner" code={'<Rating value={rating} onChange={setRating} />\n<Chip onRemove={remove}>Design</Chip>'}>
              <div className="ds-preview-row">
                <Rating value={rating} onChange={setRating} />
                {showChip ? <Chip onRemove={() => setShowChip(false)}>Design</Chip> : <Button size="sm" variant="outline" onClick={() => setShowChip(true)}>Restore chip</Button>}
                <TextLink href="#ds-foundations">View foundations</TextLink>
                <Spinner label="Loading example" />
              </div>
            </ExampleCard>
            <ExampleCard title="Segmented control" code={'<SegmentedControl options={options} value={layout} onChange={setLayout} label="Layout" />'}>
              <SegmentedControl
                label="Department layout"
                value={segmented}
                onChange={setSegmented}
                options={[{ value: 'cards', label: 'Cards' }, { value: 'list', label: 'List' }, { value: 'tree', label: 'Tree', disabled: true }]}
              />
            </ExampleCard>
          </div>
        </section>

        <section className="ds-section" id="ds-molecules">
          <div className="ds-section__heading"><p className="ds-eyebrow">03 · MOLECULES</p><h2>Composed patterns</h2><p>Useful combinations of atoms for common product interactions.</p></div>
          <div className="ds-example-grid">
            <ExampleCard title="Search field" code={'<SearchField value={query} onChange={setQuery} />'}>
              <SearchField value={search} onChange={setSearch} placeholder="Search people and teams" />
            </ExampleCard>
            <ExampleCard title="Form field" code={'<FormField label="Team name" hint="Visible to your workspace">...</FormField>'}>
              <FormField label="Team name" hint="Visible to members of your workspace"><TextInput placeholder="e.g. Product team" /></FormField>
            </ExampleCard>
            <ExampleCard title="Tabs" code={'<Tabs tabs={tabs} activeId={activeTab} onChange={setActiveTab} />'}>
              <Tabs tabs={[{ id: 'profile', label: 'Profile' }, { id: 'security', label: 'Security' }, { id: 'activity', label: 'Activity', count: 4 }]} activeId={tab} onChange={setTab} />
              <p className="ds-tab-preview">{tab === 'profile' ? 'Manage personal details and preferences.' : tab === 'security' ? 'Review sign-in and security settings.' : 'Recent workspace activity.'}</p>
            </ExampleCard>
            <ExampleCard title="Empty state" code={'<EmptyState title="No members yet" description="Invite someone to get started." />'}>
              <EmptyState icon={<Users />} title="No results found" description="Try a different search or clear your filters." action={<Button variant="outline">Clear filters</Button>} />
            </ExampleCard>
            <ExampleCard title="Pagination" code={'<Pagination page={page} totalPages={8} onChange={setPage} />'}>
              <Pagination page={page} totalPages={8} onChange={setPage} />
            </ExampleCard>
            <ExampleCard title="Notification" code={'<Toast variant="success" title="Changes saved" onDismiss={dismiss} />'}>
              {notice ? <Toast title="Changes saved" description="Your workspace settings are up to date." onDismiss={() => setNotice(false)} /> : <Button variant="outline" onClick={() => setNotice(true)}>Show notification</Button>}
            </ExampleCard>
            <ExampleCard title="Accessible dialog" code={'<Dialog open={open} title="Confirm changes" onClose={close}>...</Dialog>'}>
              <Button variant="outline" onClick={() => setDialogOpen(true)}>Open dialog</Button>
              <Dialog
                open={dialogOpen}
                title="Save your changes?"
                description="Your updated preferences will apply to your workspace."
                onClose={() => setDialogOpen(false)}
                actions={<><Button variant="outline" onClick={() => setDialogOpen(false)}>Cancel</Button><Button onClick={() => setDialogOpen(false)}>Save changes</Button></>}
              />
            </ExampleCard>
          </div>
        </section>

        <section className="ds-section" id="ds-organisms">
          <div className="ds-section__heading"><p className="ds-eyebrow">04 · ORGANISMS</p><h2>Interface sections</h2><p>Composable patterns for building complete product experiences.</p></div>
          <div className="ds-organism-grid">
            <AccountPanel
              name="Alex Morgan"
              email="alex@crystalspace.com"
              items={[
                { id: 'profile', label: 'Profile settings', icon: <Users />, onSelect: () => setCopyFeedback('Profile settings selected.') },
                { id: 'notifications', label: 'Notifications', icon: <Bell />, onSelect: () => setCopyFeedback('Notification settings selected.') },
                { id: 'privacy', label: 'Privacy and security', icon: <BriefcaseBusiness />, onSelect: () => setCopyFeedback('Privacy settings selected.') },
              ]}
            />
            <FilterPanel
              sections={[{ id: 'members', title: 'Member status', options: [
                { id: 'active', label: 'Active members', checked: organismFilters.active },
                { id: 'pending', label: 'Pending invites', checked: organismFilters.pending },
              ] }]}
              onChange={(_sectionId, optionId, checked) => setOrganismFilters((current) => ({ ...current, [optionId]: checked }))}
              onApply={() => setCopyFeedback('Member filters applied.')}
              onReset={() => setOrganismFilters({ active: false, pending: false })}
            />
            <ContentCard
              title="Build a stronger team"
              description="Bring your people, workflows and insights together in one place."
              category="PEOPLE OPERATIONS"
              metadata="CrystalSpace · Team management"
              orientation="vertical"
              action={{ label: 'View team', onClick: () => setCopyFeedback('Team card action selected.') }}
            />
            <div className="ds-organism-card">
              <p className="ds-eyebrow">ORDER SUMMARY</p>
              <OrderSummary
                currency="USD"
                items={[{ id: 'plan', title: 'Team plan', detail: '12 seats', quantity: 1, price: 120 }]}
                tax={9.6}
              />
              <Button className="ds-full-width" onClick={() => setCopyFeedback('Checkout action selected.')}>Continue</Button>
            </div>
          </div>
          <p className="ds-copy-feedback" aria-live="polite">{copyFeedback}</p>
          <div className="ds-implementation-note">
            <strong>Integration approach</strong>
            <span>These components are opt-in. Existing product pages and business workflows remain unchanged and can adopt the system incrementally.</span>
          </div>
        </section>

        <footer className="ds-showcase__footer"><span>CrystalSpace Design System</span><span>Built on shared tokens and accessible React components</span></footer>
      </main>
      </ShowcaseSearchContext.Provider>
    </div>
  );
}

export default DesignSystemPage;
