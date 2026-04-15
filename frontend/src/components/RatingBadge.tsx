import './RatingBadge.css';

interface RatingBadgeProps {
  rating: number;
}

export default function RatingBadge({ rating }: RatingBadgeProps) {
  if (rating <= 0) return null;

  return (
    <span className="rating-badge neu-raised-sm">
      ★ {rating.toFixed(1)}
    </span>
  );
}
