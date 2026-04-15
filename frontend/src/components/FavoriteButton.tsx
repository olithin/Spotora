import { useState } from 'react';
import { favoriteService } from '../api';
import './FavoriteButton.css';

interface FavoriteButtonProps {
  placeId: string;
}

export default function FavoriteButton({ placeId }: FavoriteButtonProps) {
  const [saved, setSaved] = useState(false);
  const [submitting, setSubmitting] = useState(false);

  const handleToggle = async (e: React.MouseEvent) => {
    e.stopPropagation();
    if (submitting || saved) return;

    setSubmitting(true);
    try {
      await favoriteService.create({ placeId });
      setSaved(true);
    } catch {
      alert('Could not save favorite. Please try again.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <button
      className={`fav-btn neu-btn--sm ${saved ? 'fav-btn--saved' : ''}`}
      onClick={handleToggle}
      disabled={submitting}
      aria-label={saved ? 'Saved to favorites' : 'Save to favorites'}
      data-testid={`favorite-btn-${placeId}`}
    >
      {saved ? '♥' : '♡'}
    </button>
  );
}
