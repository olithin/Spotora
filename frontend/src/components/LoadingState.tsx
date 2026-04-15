import './StateDisplay.css';

interface LoadingStateProps {
  message?: string;
}

export default function LoadingState({ message = 'Loading...' }: LoadingStateProps) {
  return (
    <div className="state-display" data-testid="loading-state">
      <div className="state-display__spinner" />
      <p className="state-display__text">{message}</p>
    </div>
  );
}
