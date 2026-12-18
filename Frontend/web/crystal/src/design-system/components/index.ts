/**
 * Crystal Workspace Design System Components
 * Main export for all design system components.
 */

// Core components
export { Button, buttonVariants } from './Button';
export type { ButtonProps } from './Button';

export { Card, CardHeader, CardTitle, CardDescription, CardContent, CardFooter } from './Card';
export type { CardProps, CardHeaderProps, CardTitleProps, CardDescriptionProps, CardContentProps, CardFooterProps } from './Card';

export { Input } from './Input';
export type { InputProps } from './Input';

export { Label } from './Label';

export { Badge, badgeVariants } from './Badge';
export type { BadgeProps } from './Badge';

export {
  Dialog,
  DialogPortal,
  DialogOverlay,
  DialogClose,
  DialogTrigger,
  DialogContent,
  DialogHeader,
  DialogFooter,
  DialogTitle,
  DialogDescription,
} from './Dialog';

export { Separator } from './Separator';
export type { SeparatorProps } from './Separator';

export { Avatar, AvatarImage, AvatarFallback } from './Avatar';

export { Textarea } from './Textarea';
export type { TextareaProps } from './Textarea';

export {
  Select,
  SelectGroup,
  SelectValue,
  SelectTrigger,
  SelectContent,
  SelectLabel,
  SelectItem,
  SelectSeparator,
  SelectScrollUpButton,
  SelectScrollDownButton,
  SelectField,
} from './Select';

export { TooltipProvider, Tooltip, TooltipTrigger, TooltipContent } from './Tooltip';

// Re-export utilities
export { cn } from '../utils';