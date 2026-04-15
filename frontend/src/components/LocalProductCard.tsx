import { useNavigate, useParams } from 'react-router-dom';
import type { LocalProductDto } from '../types';
import { truncate } from '../utils/format';
import { useCity } from '../hooks';
import VerifiedBadge from './VerifiedBadge';
import SoftButton from './SoftButton';
import SoftCard from './SoftCard';
import './LocalProductCard.css';

interface LocalProductCardProps {
  product: LocalProductDto;
  onRequestDetails?: () => void;
  onReservePickup?: () => void;
  onUnlockContact?: () => void;
}

export default function LocalProductCard({
  product,
  onRequestDetails,
  onReservePickup,
  onUnlockContact,
}: LocalProductCardProps) {
  const navigate = useNavigate();
  const { citySlug } = useParams();
  const { selectedCity } = useCity();
  const slug = citySlug ?? selectedCity?.slug;

  const handleCardClick = () => {
    if (slug) navigate(`/cities/${slug}/buy-local/${product.id}`);
  };

  return (
    <SoftCard
      className={`lp-card ${product.isVerified ? 'lp-card--verified' : ''}`}
      onClick={handleCardClick}
      data-testid={`local-product-card-${product.id}`}
    >
      {product.photoUrls.length > 0 && (
        <div className="lp-card__image-row">
          <img
            src={product.photoUrls[0]}
            alt={product.title}
            className="lp-card__image"
          />
        </div>
      )}

      <div className="lp-card__body">
        <div className="lp-card__header">
          <h3 className="lp-card__title">{product.title}</h3>
          <VerifiedBadge sellerType={product.sellerType} />
        </div>

        {product.description && (
          <p className="lp-card__description">
            {truncate(product.description, 100)}
          </p>
        )}

        <div className="lp-card__meta">
          {product.productCategory && (
            <span className="neu-chip lp-card__cat">{product.productCategory}</span>
          )}
          {product.priceText && (
            <span className="lp-card__price">{product.priceText}</span>
          )}
        </div>

        {product.approximateArea && (
          <p className="lp-card__area">
            📍 {product.approximateArea}
            {!product.isLocationExact && (
              <span className="lp-card__approx"> (approximate)</span>
            )}
          </p>
        )}

        <div className="lp-card__actions" onClick={(e) => e.stopPropagation()}>
          {onRequestDetails && (
            <SoftButton size="sm" onClick={onRequestDetails}>
              Request Details
            </SoftButton>
          )}
          {onReservePickup && (
            <SoftButton size="sm" onClick={onReservePickup}>
              Reserve Pickup
            </SoftButton>
          )}
          {!product.isContactAvailable && onUnlockContact && (
            <SoftButton variant="primary" size="sm" onClick={onUnlockContact}>
              Unlock Contact
            </SoftButton>
          )}
        </div>
      </div>
    </SoftCard>
  );
}
