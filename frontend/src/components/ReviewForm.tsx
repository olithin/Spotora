import { useState } from 'react';
import { reviewService } from '../api';
import SoftButton from './SoftButton';
import './ReviewForm.css';

interface ReviewFormProps {
  placeId: string;
}

export default function ReviewForm({ placeId }: ReviewFormProps) {
  const [rating, setRating] = useState(0);
  const [hoverRating, setHoverRating] = useState(0);
  const [comment, setComment] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [submitted, setSubmitted] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (rating === 0) { setError('Please select a rating.'); return; }
    if (!comment.trim()) { setError('Please write a comment.'); return; }

    setError('');
    setSubmitting(true);
    try {
      await reviewService.create({ placeId, rating, comment: comment.trim() });
      setSubmitted(true);
    } catch {
      setError('Failed to submit review. Please try again.');
    } finally {
      setSubmitting(false);
    }
  };

  if (submitted) {
    return (
      <div className="review-form__success" data-testid="review-success">
        ✓ Thank you for your review!
      </div>
    );
  }

  return (
    <form className="review-form" onSubmit={handleSubmit} data-testid="review-form">
      <div className="review-form__stars">
        {[1, 2, 3, 4, 5].map((star) => (
          <button
            key={star}
            type="button"
            className={`review-form__star ${star <= (hoverRating || rating) ? 'review-form__star--active' : ''}`}
            onClick={() => setRating(star)}
            onMouseEnter={() => setHoverRating(star)}
            onMouseLeave={() => setHoverRating(0)}
            data-testid={`review-star-${star}`}
          >
            ★
          </button>
        ))}
      </div>

      <textarea
        className="neu-input review-form__textarea"
        placeholder="Share your experience..."
        value={comment}
        onChange={(e) => setComment(e.target.value)}
        rows={3}
        data-testid="review-comment-input"
      />

      {error && <p className="review-form__error">{error}</p>}

      <SoftButton
        type="submit"
        variant="primary"
        size="sm"
        disabled={submitting}
        data-testid="review-submit-button"
      >
        {submitting ? 'Submitting...' : 'Submit Review'}
      </SoftButton>
    </form>
  );
}
