import { useParams, useNavigate } from 'react-router-dom';
import { useApiData, useAuth } from '../hooks';
import { placeService } from '../api';
import SectionHeader from '../components/SectionHeader';
import SoftButton from '../components/SoftButton';
import SoftCard from '../components/SoftCard';
import RatingBadge from '../components/RatingBadge';
import FavoriteButton from '../components/FavoriteButton';
import ReviewForm from '../components/ReviewForm';
import LoadingState from '../components/LoadingState';
import ErrorState from '../components/ErrorState';
import './PlaceDetailPage.css';

export default function PlaceDetailPage() {
  const { placeId } = useParams();
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();

  const { data: place, loading, error, refetch } = useApiData(
    () => placeService.getById(placeId!),
    [placeId],
  );

  if (loading) return <LoadingState />;
  if (error || !place) return <ErrorState message={error ?? 'Place not found'} onRetry={refetch} />;

  return (
    <div className="place-detail">
      <SoftButton size="sm" onClick={() => navigate(-1)}>
        ← Back
      </SoftButton>

      <SoftCard hoverable={false} className="place-detail__hero">
        <div className="place-detail__hero-top">
          <div>
            <h1 className="place-detail__name">{place.name}</h1>
            {place.address && <p className="place-detail__address">{place.address}</p>}
          </div>
          <div className="place-detail__hero-actions">
            <RatingBadge rating={place.averageRating ?? 0} />
            {place.priceLevel && (
              <span className="place-detail__price">{place.priceLevel}</span>
            )}
            {isAuthenticated && <FavoriteButton placeId={place.id} />}
          </div>
        </div>

        {place.description && (
          <p className="place-detail__description">{place.description}</p>
        )}

        {place.categories.length > 0 && (
          <div className="place-detail__tags">
            {place.categories.map((cat) => (
              <span key={cat} className="neu-chip">{cat}</span>
            ))}
          </div>
        )}
      </SoftCard>

      {place.openingHours.length > 0 && (
        <SoftCard hoverable={false} className="place-detail__section">
          <SectionHeader title="Opening Hours" />
          <div className="place-detail__hours">
            {place.openingHours.map((h, i) => (
              <div key={i} className="place-detail__hour-row">
                <span className="place-detail__day">{h.dayOfWeek}</span>
                <span>{h.isClosed ? 'Closed' : `${h.openTime ?? ''} – ${h.closeTime ?? ''}`}</span>
              </div>
            ))}
          </div>
        </SoftCard>
      )}

      {place.activePromotions.length > 0 && (
        <SoftCard hoverable={false} className="place-detail__section">
          <SectionHeader title="Active Promotions" />
          {place.activePromotions.map((promo) => (
            <div key={promo.id} className="place-detail__promo">
              <strong>{promo.title}</strong>
              {promo.description && <p>{promo.description}</p>}
              {promo.isSponsored && <span className="neu-chip">Sponsored</span>}
            </div>
          ))}
        </SoftCard>
      )}

      {place.reviews.length > 0 && (
        <SoftCard hoverable={false} className="place-detail__section">
          <SectionHeader title="Reviews" />
          <div className="place-detail__reviews">
            {place.reviews.map((review) => (
              <div key={review.id} className="place-detail__review">
                <span className="place-detail__review-rating">★ {review.rating}</span>
                <p>{review.comment}</p>
              </div>
            ))}
          </div>
        </SoftCard>
      )}

      {isAuthenticated && (
        <SoftCard hoverable={false} className="place-detail__section">
          <SectionHeader title="Leave a Review" />
          <ReviewForm placeId={place.id} />
        </SoftCard>
      )}
    </div>
  );
}
