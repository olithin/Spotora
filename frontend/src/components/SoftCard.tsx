import type { HTMLAttributes } from 'react';

interface SoftCardProps extends HTMLAttributes<HTMLDivElement> {
  hoverable?: boolean;
}

export default function SoftCard({
  hoverable = true,
  className = '',
  children,
  ...rest
}: SoftCardProps) {
  const cls = [hoverable ? 'neu-card' : 'neu-raised', className]
    .filter(Boolean)
    .join(' ');

  return (
    <div className={cls} {...rest}>
      {children}
    </div>
  );
}
