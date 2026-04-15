import { useNavigate, useParams } from 'react-router-dom';
import type { PlaceDto } from '../types';
import { truncate } from '../utils/format';
import { useCity, useAuth } from '../hooks';
import RatingBadge from './RatingBadge';
import FavoriteButton from './FavoriteButton';
import SoftCard from './SoftCard';
import './PlaceCard.css';

interface PlaceCardProps {
  place: PlaceDto;
}

export default function PlaceCard({ place }: PlaceCardProps) {
  const navigate = useNavigate();
  const { citySlug } = useParams();
  const { selectedCity } = useCity();
  const { isAuthenticated } = useAuth();
  const slug = citySlug ?? selectedCity?.slug;

  const handleClick = () => {
    if (slug) navigate(`/cities/${slug}/places/${place.id}`);
  };

  return (
    <SoftCard
      className="place-card"
      onClick={handleClick}
      data-testid={`place-card-${place.id}`}
    >
      <div className="place-card__header">
        <h3 className="place-card__name">{place.name}</h3>
        <div className="place-card__header-right">
          <RatingBadge rating={place.averageRating ?? 0} />
          {isAuthenticated && <FavoriteButton placeId={place.id} />}
        </div>
      </div>

      {place.description && (
        <p className="place-card__description">
          {truncate(place.description, 120)}
        </p>
      )}

      <div className="place-card__meta">
        {place.address && <span className="place-card__address">{place.address}</span>}
        {place.priceLevel && (
          <span className="place-card__price">{place.priceLevel}</span>
        )}
      </div>

      {place.categories.length > 0 && (
        <div className="place-card__tags">
          {place.categories.slice(0, 3).map((cat) => (
            <span key={cat} className="neu-chip place-card__tag">
              {cat}
            </span>
          ))}
        </div>
      )}

      {place.isFeatured && (
        <span className="place-card__featured">Featured</span>
      )}
    </SoftCard>
  );
}
