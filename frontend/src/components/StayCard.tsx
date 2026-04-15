import type { StayDto } from '../types';
import { stayTypeLabel } from '../utils/format';
import RatingBadge from './RatingBadge';
import SoftButton from './SoftButton';
import SoftCard from './SoftCard';
import './StayCard.css';

interface StayCardProps {
  stay: StayDto;
}

export default function StayCard({ stay }: StayCardProps) {
  const priceRange =
    stay.priceFrom != null && stay.priceTo != null
      ? `€${stay.priceFrom} – €${stay.priceTo}`
      : stay.priceFrom != null
        ? `From €${stay.priceFrom}`
        : null;

  return (
    <SoftCard className="stay-card" data-testid={`stay-card-${stay.id}`}>
      <div className="stay-card__header">
        <h3 className="stay-card__name">{stay.placeName}</h3>
        <span className="stay-card__type neu-chip">{stayTypeLabel(stay.stayType)}</span>
      </div>

      <div className="stay-card__meta">
        {priceRange && <span className="stay-card__price">{priceRange}</span>}
        <RatingBadge rating={stay.averageRating ?? 0} />
      </div>

      {stay.placeAddress && (
        <p className="stay-card__address">{stay.placeAddress}</p>
      )}

      <div className="stay-card__actions">
        {stay.bookingUrl && (
          <SoftButton
            variant="primary"
            size="sm"
            onClick={() => window.open(stay.bookingUrl!, '_blank')}
          >
            Book Now
          </SoftButton>
        )}
        {stay.hasAvailabilityInfo && (
          <SoftButton size="sm">Check Availability</SoftButton>
        )}
      </div>
    </SoftCard>
  );
}
