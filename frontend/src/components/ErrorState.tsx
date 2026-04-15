import SoftButton from './SoftButton';
import './StateDisplay.css';

interface ErrorStateProps {
  message?: string;
  onRetry?: () => void;
}

export default function ErrorState({
  message = 'Something went wrong.',
  onRetry,
}: ErrorStateProps) {
  return (
    <div className="state-display" data-testid="error-state">
      <span className="state-display__icon state-display__icon--error">⚠</span>
      <p className="state-display__text">{message}</p>
      {onRetry && (
        <SoftButton size="sm" onClick={onRetry}>
          Try Again
        </SoftButton>
      )}
    </div>
  );
}
