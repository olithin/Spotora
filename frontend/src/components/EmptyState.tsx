import './StateDisplay.css';

interface EmptyStateProps {
  icon?: string;
  title?: string;
  message?: string;
}

export default function EmptyState({
  icon = '◇',
  title = 'Nothing here yet',
  message = 'Check back later or try a different city.',
}: EmptyStateProps) {
  return (
    <div className="state-display" data-testid="empty-state">
      <span className="state-display__icon">{icon}</span>
      <h3 className="state-display__title">{title}</h3>
      <p className="state-display__text">{message}</p>
    </div>
  );
}
