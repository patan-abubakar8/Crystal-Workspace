import React from 'react';

type ButtonVariant = 'primary' | 'secondary' | 'outline';
type ButtonSize = 'small' | 'medium';

export interface CardProps extends React.HTMLAttributes<HTMLDivElement> {
  children: React.ReactNode;
}

export const Card: React.FC<CardProps> = ({ children, className = '', style, ...props }) => (
  <div
    className={['card', className].filter(Boolean).join(' ')}
    style={style}
    {...props}
  >
    {children}
  </div>
);

export interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: ButtonVariant;
  size?: ButtonSize;
}

export const Button: React.FC<ButtonProps> = ({
  children,
  className = '',
  variant = 'primary',
  size = 'medium',
  style,
  ...props
}) => {
  const variantClass = {
    primary: 'btn-primary',
    secondary: 'btn-secondary',
    outline: 'btn-outline',
  }[variant];

  const sizeClass = {
    small: 'btn-sm',
    medium: '',
  }[size];

  return (
    <button
      type={props.type ?? 'button'}
      className={['btn', variantClass, sizeClass, className].filter(Boolean).join(' ')}
      style={style}
      {...props}
    >
      {children}
    </button>
  );
};
