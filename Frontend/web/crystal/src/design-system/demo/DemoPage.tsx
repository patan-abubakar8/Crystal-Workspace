/**
 * Design System Demo Page
 * Demonstrates all components and tokens in action.
 * This is for development/testing purposes only.
 */

'use client';

import { useState } from 'react';
import {
  Button,
  Card,
  CardHeader,
  CardTitle,
  CardDescription,
  CardContent,
  CardFooter,
  Input,
  Label,
  Badge,
  Dialog,
  DialogTrigger,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
  DialogFooter,
  Avatar,
  AvatarImage,
  AvatarFallback,
  SelectField,
  Textarea,
  Tooltip,
  TooltipTrigger,
  TooltipContent,
  Separator,
  cn,
  tokens,
  textStyles,
  layout,
} from '@/design-system';

import { Mail, Check, HelpCircle, Users, Building2, Gem } from 'lucide-react';

function DesignSystemDemo() {
  const [dialogOpen, setDialogOpen] = useState(false);
  const [selectValue, setSelectValue] = useState('');
  const [inputValue, setInputValue] = useState('');
  const [textareaValue, setTextareaValue] = useState('');

  return (
    <div className={cn(layout.container, 'py-8')}>
      <div className="space-y-8">
        {/* Header */}
        <div className="space-y-2">
          <h1 className={textStyles.heading.h1}>Design System Demo</h1>
          <p className={textStyles.body.base}>Showcasing all components, tokens, and utilities.</p>
        </div>

        {/* Colors */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Color Tokens</h2>
          <Card variant="default" padding="md">
            <CardContent className="space-y-4">
              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Background Colors</h3>
                <div className="flex flex-wrap gap-2">
                  {[
                    { name: 'bg-base', class: 'bg-bg-base' },
                    { name: 'bg-surface', class: 'bg-bg-surface' },
                    { name: 'bg-sidebar', class: 'bg-bg-sidebar' },
                    { name: 'bg-card', class: 'bg-bg-card' },
                    { name: 'bg-card-hover', class: 'bg-bg-card-hover' },
                  ].map((color) => (
                    <div
                      key={color.name}
                      className={cn(
                        color.class,
                        'border border-border rounded-lg p-4 min-w-[120px] text-center text-xs'
                      )}
                    >
                      <div className="mb-1 font-medium">{color.name}</div>
                      <div className="text-text-soft">CSS Variable</div>
                    </div>
                  ))}
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Text Colors</h3>
                <div className="flex flex-wrap gap-2">
                  {[
                    { name: 'text-strong', class: 'text-text-strong' },
                    { name: 'text-sub', class: 'text-text-sub' },
                    { name: 'text-soft', class: 'text-text-soft' },
                    { name: 'text-disabled', class: 'text-text-disabled' },
                  ].map((color) => (
                    <div
                      key={color.name}
                      className={cn(
                        color.class,
                        'bg-bg-surface border border-border rounded-lg px-4 py-2 min-w-[120px] text-center text-xs'
                      )}
                    >
                      <div className="mb-1 font-medium">{color.name}</div>
                    </div>
                  ))}
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Status Colors</h3>
                <div className="flex flex-wrap gap-2">
                  {[
                    { name: 'Success', variant: 'success' as const },
                    { name: 'Warning', variant: 'warning' as const },
                    { name: 'Info', variant: 'info' as const },
                    { name: 'Destructive', variant: 'destructive' as const },
                    { name: 'Muted', variant: 'muted' as const },
                  ].map((status) => (
                    <Badge key={status.name} variant={status.variant} dot>
                      {status.name}
                    </Badge>
                  ))}
                </div>
              </div>
            </CardContent>
          </Card>
        </section>

        {/* Typography */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Typography</h2>
          <Card variant="default" padding="md">
            <CardContent className="space-y-4">
              <div className={textStyles.heading.h1}>Heading 1 (text-3xl)</div>
              <div className={textStyles.heading.h2}>Heading 2 (text-2xl)</div>
              <div className={textStyles.heading.h3}>Heading 3 (text-xl)</div>
              <div className={textStyles.heading.h4}>Heading 4 (text-lg)</div>

              <Separator className="my-4" />

              <div className={textStyles.body.lg}>Body Large (text-lg)</div>
              <div className={textStyles.body.base}>Body Base (text-base)</div>
              <div className={textStyles.body.sm}>Body Small (text-sm)</div>
              <div className={textStyles.body.xs}>Body Extra Small (text-xs)</div>

              <Separator className="my-4" />

              <div className={textStyles.label.lg}>Label Large (text-sm)</div>
              <div className={textStyles.label.base}>Label Base (text-xs)</div>
              <div className={textStyles.label.sm}>Label Small (11px)</div>

              <Separator className="my-4" />

              <div className={textStyles.meta.base}>Metadata (text-xs, muted)</div>
              <div className={textStyles.eyebrow}>Eyebrow (10px, uppercase)</div>
              <div className={textStyles.price}>$29.99</div>
            </CardContent>
          </Card>
        </section>

        {/* Buttons */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Buttons</h2>
          <Card variant="default" padding="md">
            <CardContent className="space-y-4">
              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Variants</h3>
                <div className="flex flex-wrap gap-2">
                  <Button variant="primary">Primary</Button>
                  <Button variant="secondary">Secondary</Button>
                  <Button variant="outline">Outline</Button>
                  <Button variant="ghost">Ghost</Button>
                  <Button variant="destructive">Destructive</Button>
                  <Button variant="link">Link</Button>
                  <Button variant="success">Success</Button>
                  <Button variant="warning">Warning</Button>
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Sizes</h3>
                <div className="flex items-center gap-2">
                  <Button size="sm">Small</Button>
                  <Button size="md">Medium</Button>
                  <Button size="lg">Large</Button>
                  <Button size="xl">Extra Large</Button>
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>States</h3>
                <div className="flex flex-wrap gap-2">
                  <Button>Default</Button>
                  <Button disabled>Disabled</Button>
                  <Button loading>Loading</Button>
                  <Button asChild>
                    <a href="#" className="text-text-strong">As Child</a>
                  </Button>
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Icon Buttons</h3>
                <div className="flex items-center gap-2">
                  <Button size="iconSm" variant="ghost" aria-label="Settings">
                    <Gem className="size-4" />
                  </Button>
                  <Button size="icon" variant="ghost" aria-label="Settings">
                    <Gem className="size-4" />
                  </Button>
                  <Button size="iconLg" variant="ghost" aria-label="Settings">
                    <Gem className="size-5" />
                  </Button>
                </div>
              </div>
            </CardContent>
          </Card>
        </section>

        {/* Cards */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Cards</h2>
          <div className={cn(layout.threeCol)}>
            {[
              { variant: 'default', title: 'Default' },
              { variant: 'elevated', title: 'Elevated' },
              { variant: 'outlined', title: 'Outlined' },
              { variant: 'filled', title: 'Filled' },
              { variant: 'interactive', title: 'Interactive' },
            ].map(({ variant, title }) => (
              <Card key={variant} variant={variant as any} padding="md">
                <CardHeader>
                  <CardTitle size="sm">{title} Card</CardTitle>
                  <CardDescription>Variant: {variant}</CardDescription>
                </CardHeader>
                <CardContent>
                  <p className={textStyles.body.sm}>
                    This is a {variant} card with consistent styling across the design system.
                  </p>
                </CardContent>
                <CardFooter>
                  <Button variant="outline" size="sm">Action</Button>
                </CardFooter>
              </Card>
            ))}
          </div>
        </section>

        {/* Form Components */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Form Components</h2>
          <Card variant="default" padding="md">
            <CardContent className="space-y-4">
              <div className={cn(layout.form)}>
                <Input
                  label="Email"
                  placeholder="you@example.com"
                  type="email"
                  value={inputValue}
                  onChange={(e) => setInputValue(e.target.value)}
                  leftIcon={<Mail className="size-4" />}
                  helperText="We'll never share your email"
                />
                <Input
                  label="With Error"
                  placeholder="Enter something"
                  value={inputValue}
                  onChange={(e) => setInputValue(e.target.value)}
                  error="This field is required"
                />
              </div>

              <Separator className="my-4" />

              <Textarea
                label="Description"
                placeholder="Enter a description..."
                value={textareaValue}
                onChange={(e) => setTextareaValue(e.target.value)}
                rows={3}
                helperText="Maximum 500 characters"
              />

              <Separator className="my-4" />

              <SelectField
                label="Department"
                placeholder="Select a department"
                options={[
                  { value: 'engineering', label: 'Engineering' },
                  { value: 'hr', label: 'Human Resources' },
                  { value: 'sales', label: 'Sales' },
                  { value: 'marketing', label: 'Marketing' },
                  { value: 'finance', label: 'Finance' },
                ]}
                value={selectValue}
                onValueChange={setSelectValue}
              />
            </CardContent>
          </Card>
        </section>

        {/* Badges */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Badges</h2>
          <Card variant="default" padding="md">
            <CardContent className="space-y-4">
              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Standard Variants</h3>
                <div className="flex flex-wrap gap-2">
                  <Badge variant="default">Default</Badge>
                  <Badge variant="secondary">Secondary</Badge>
                  <Badge variant="destructive">Destructive</Badge>
                  <Badge variant="outline">Outline</Badge>
                  <Badge variant="success">Success</Badge>
                  <Badge variant="warning">Warning</Badge>
                  <Badge variant="info">Info</Badge>
                  <Badge variant="muted">Muted</Badge>
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Status Variants (with dots)</h3>
                <div className="flex flex-wrap gap-2">
                  <Badge variant="active" dot>Active</Badge>
                  <Badge variant="confirmed" dot>Confirmed</Badge>
                  <Badge variant="onboarding" dot>Onboarding</Badge>
                  <Badge variant="probation" dot>Probation</Badge>
                  <Badge variant="inactive" dot>Inactive</Badge>
                  <Badge variant="notice" dot>Notice Period</Badge>
                  <Badge variant="suspended" dot>Suspended</Badge>
                  <Badge variant="terminated" dot>Terminated</Badge>
                  <Badge variant="archived" dot>Archived</Badge>
                  <Badge variant="exited" dot>Exited</Badge>
                  <Badge variant="draft" dot>Draft</Badge>
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Sizes</h3>
                <div className="flex items-center gap-2">
                  <Badge size="sm" variant="default">Small</Badge>
                  <Badge size="md" variant="default">Medium</Badge>
                  <Badge size="lg" variant="default">Large</Badge>
                </div>
              </div>
            </CardContent>
          </Card>
        </section>

        {/* Avatars */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Avatars</h2>
          <Card variant="default" padding="md">
            <CardContent className="space-y-4">
              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Sizes</h3>
                <div className="flex items-center gap-4">
                  <Avatar size="xs"><AvatarFallback>AB</AvatarFallback></Avatar>
                  <Avatar size="sm"><AvatarFallback>AB</AvatarFallback></Avatar>
                  <Avatar size="md"><AvatarFallback>AB</AvatarFallback></Avatar>
                  <Avatar size="lg"><AvatarFallback>AB</AvatarFallback></Avatar>
                  <Avatar size="xl"><AvatarFallback>AB</AvatarFallback></Avatar>
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>With Image Fallback</h3>
                <div className="flex items-center gap-4">
                  <Avatar size="md">
                    <AvatarImage src="https://api.dicebear.com/7.x/avataaars/svg?seed=John" alt="John" />
                    <AvatarFallback>JD</AvatarFallback>
                  </Avatar>
                  <Avatar size="md">
                    <AvatarImage src="https://api.dicebear.com/7.x/avataaars/svg?seed=Jane" alt="Jane" />
                    <AvatarFallback>JS</AvatarFallback>
                  </Avatar>
                  <Avatar size="md">
                    <AvatarFallback>NA</AvatarFallback>
                  </Avatar>
                </div>
              </div>
            </CardContent>
          </Card>
        </section>

        {/* Dialog */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Dialog</h2>
          <Card variant="default" padding="md">
            <CardContent>
              <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
                <DialogTrigger asChild>
                  <Button variant="outline">Open Dialog (lg)</Button>
                </DialogTrigger>
                <DialogContent size="lg">
                  <DialogHeader>
                    <DialogTitle>Confirm Action</DialogTitle>
                    <DialogDescription>
                      Are you sure you want to proceed? This action cannot be undone.
                    </DialogDescription>
                  </DialogHeader>
                  <DialogFooter>
                    <Button variant="outline" onClick={() => setDialogOpen(false)}>Cancel</Button>
                    <Button variant="destructive" onClick={() => setDialogOpen(false)}>Confirm</Button>
                  </DialogFooter>
                </DialogContent>
              </Dialog>
            </CardContent>
          </Card>
        </section>

        {/* Tooltip */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Tooltip</h2>
          <Card variant="default" padding="md">
            <CardContent className="flex items-center gap-4">
              <Tooltip>
                <TooltipTrigger asChild>
                  <Button variant="ghost" size="icon" aria-label="Help">
                    <HelpCircle className="size-4" />
                  </Button>
                </TooltipTrigger>
                <TooltipContent>This is a helpful tooltip with information</TooltipContent>
              </Tooltip>

              <Tooltip>
                <TooltipTrigger asChild>
                  <Button variant="outline" size="sm">Hover me</Button>
                </TooltipTrigger>
                <TooltipContent variant="inline">Inline styled tooltip</TooltipContent>
              </Tooltip>
            </CardContent>
          </Card>
        </section>

        {/* Separator */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Separators</h2>
          <Card variant="default" padding="md">
            <CardContent className="space-y-4">
              <div className="flex items-center gap-4">
                <span className={textStyles.body.sm}>Before</span>
                <Separator variant="default" className="flex-1" />
                <span className={textStyles.body.sm}>After</span>
              </div>

              <div className="flex items-center gap-4">
                <span className={textStyles.body.sm}>Before</span>
                <Separator variant="dashed" className="flex-1" />
                <span className={textStyles.body.sm}>After</span>
              </div>

              <div className="flex items-center gap-4">
                <span className={textStyles.body.sm}>Before</span>
                <Separator variant="subtle" className="flex-1" />
                <span className={textStyles.body.sm}>After</span>
              </div>

              <div className="flex items-center gap-4 h-20">
                <span className={textStyles.body.sm}>Top</span>
                <Separator orientation="vertical" variant="default" className="h-full" />
                <span className={textStyles.body.sm}>Bottom</span>
              </div>
            </CardContent>
          </Card>
        </section>

        {/* Layout Utilities */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Layout Utilities</h2>
          <Card variant="default" padding="md">
            <CardContent className="space-y-4">
              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>KPI Grid</h3>
                <div className={cn(layout.kpi)}>
                  {[1, 2, 3, 4].map((i) => (
                    <div key={i} className="rounded-xl border border-border bg-bg-card p-4">
                      <div className={textStyles.label.base}>Metric {i}</div>
                      <div className={cn(textStyles.heading.h3, 'mt-1')}>1,234</div>
                      <div className={textStyles.meta.base}>+12% from last month</div>
                    </div>
                  ))}
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Dashboard Grid</h3>
                <div className={cn(layout.dashboard)}>
                  {[1, 2, 3].map((i) => (
                    <Card key={i} variant="interactive" padding="md">
                      <CardTitle size="sm">Widget {i}</CardTitle>
                      <CardContent className={textStyles.body.sm}>Dashboard widget content</CardContent>
                    </Card>
                  ))}
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Two Column Layout</h3>
                <div className={cn(layout.twoCol)}>
                  <Card variant="default" padding="md">
                    <CardTitle size="sm">Left Column</CardTitle>
                    <CardContent className={textStyles.body.sm}>Content for left column</CardContent>
                  </Card>
                  <Card variant="default" padding="md">
                    <CardTitle size="sm">Right Column</CardTitle>
                    <CardContent className={textStyles.body.sm}>Content for right column</CardContent>
                  </Card>
                </div>
              </div>
            </CardContent>
          </Card>
        </section>

        {/* Token Reference */}
        <section>
          <h2 className={cn(textStyles.heading.h3, 'mb-4')}>Token Reference</h2>
          <Card variant="default" padding="md">
            <CardContent className="space-y-4">
              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Spacing Scale</h3>
                <div className="grid grid-cols-2 gap-2 text-xs">
                  {Object.entries(tokens.spacing).map(([key, value]) => (
                    <div key={key} className="font-mono">
                      <span className="text-text-strong">{key}:</span>{' '}
                      <span className="text-text-sub">{value}</span>
                    </div>
                  ))}
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Border Radius Scale</h3>
                <div className="grid grid-cols-2 gap-2 text-xs">
                  {Object.entries(tokens.borderRadius).map(([key, value]) => (
                    <div key={key} className="font-mono">
                      <span className="text-text-strong">{key}:</span>{' '}
                      <span className="text-text-sub">{value}</span>
                    </div>
                  ))}
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Shadow Scale</h3>
                <div className="grid grid-cols-2 gap-2 text-xs">
                  {Object.entries(tokens.shadows).map(([key, value]) => (
                    <div key={key} className="font-mono">
                      <span className="text-text-strong">{key}:</span>{' '}
                      <span className="text-text-sub">{value}</span>
                    </div>
                  ))}
                </div>
              </div>

              <Separator className="my-4" />

              <div>
                <h3 className={cn(textStyles.label.base, 'mb-3')}>Component Tokens</h3>
                <div className="grid grid-cols-2 gap-2 text-xs">
                  {Object.entries(tokens.components.button.height).map(([key, value]) => (
                    <div key={key} className="font-mono">
                      <span className="text-text-strong">button.height.{key}:</span>{' '}
                      <span className="text-text-sub">{value}</span>
                    </div>
                  ))}
                </div>
              </div>
            </CardContent>
          </Card>
        </section>
      </div>
    </div>
  );
}

export { DesignSystemDemo };