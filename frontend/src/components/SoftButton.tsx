import type { ButtonHTMLAttributes } from 'react';

interface SoftButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: 'default' | 'primary';
  size?: 'sm' | 'md' | 'lg';
}

export default function SoftButton({
  variant = 'default',
  size = 'md',
  className = '',
  children,
  ...rest
}: SoftButtonProps) {
  const cls = [
    'neu-btn',
    variant === 'primary' ? 'neu-btn--primary' : '',
    size === 'sm' ? 'neu-btn--sm' : size === 'lg' ? 'neu-btn--lg' : '',
    className,
  ]
    .filter(Boolean)
    .join(' ');

  return (
    <button className={cls} {...rest}>
      {children}
    </button>
  );
}
