import { useParams, useNavigate } from 'react-router-dom';
import { useApiData, useAuth } from '../hooks';
import { localProductService, leadService } from '../api';
import SectionHeader from '../components/SectionHeader';
import SoftButton from '../components/SoftButton';
import SoftCard from '../components/SoftCard';
import VerifiedBadge from '../components/VerifiedBadge';
import LoadingState from '../components/LoadingState';
import ErrorState from '../components/ErrorState';
import './LocalProductDetailPage.css';

export default function LocalProductDetailPage() {
  const { productId } = useParams();
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();

  const { data: product, loading, error, refetch } = useApiData(
    () => localProductService.getById(productId!),
    [productId],
  );

  if (loading) return <LoadingState />;
  if (error || !product)
    return <ErrorState message={error ?? 'Product not found'} onRetry={refetch} />;

  const handleRequestDetails = () => {
    if (!isAuthenticated) { alert('Please sign in to request details.'); return; }
    leadService
      .createLead({ localProductListingId: product.id, contactMethod: 'platform', notes: null })
      .then(() => alert('Request sent! The seller will be notified.'))
      .catch(() => alert('Something went wrong. Please try again.'));
  };

  const handleReservePickup = () => {
    if (!isAuthenticated) { alert('Please sign in to reserve a pickup.'); return; }
    leadService
      .createReservation({ localProductListingId: product.id, requestedDate: new Date().toISOString(), requestedQuantity: 1, notes: null })
      .then(() => alert('Reservation request submitted!'))
      .catch(() => alert('Something went wrong. Please try again.'));
  };

  const handleUnlockContact = () => {
    if (!isAuthenticated) { alert('Please sign in to unlock contact info.'); return; }
    leadService
      .createContactReveal({ localProductListingId: product.id, revealType: 'phone' })
      .then(() => alert('Contact information unlocked!'))
      .catch(() => alert('Something went wrong. Please try again.'));
  };

  return (
    <div className="lp-detail">
      <SoftButton size="sm" onClick={() => navigate(-1)}>
        ← Back
      </SoftButton>

      {product.photoUrls.length > 0 && (
        <div className="lp-detail__gallery">
          {product.photoUrls.map((url, i) => (
            <img key={i} src={url} alt={`${product.title} photo ${i + 1}`} className="lp-detail__photo" />
          ))}
        </div>
      )}

      <SoftCard hoverable={false} className="lp-detail__main">
        <div className="lp-detail__top">
          <div>
            <h1 className="lp-detail__title">{product.title}</h1>
            <VerifiedBadge sellerType={product.sellerType} />
          </div>
          {product.priceText && (
            <span className="lp-detail__price">{product.priceText}</span>
          )}
        </div>

        {product.description && (
          <p className="lp-detail__description">{product.description}</p>
        )}

        {product.productCategory && (
          <span className="neu-chip">{product.productCategory}</span>
        )}

        {product.approximateArea && (
          <p className="lp-detail__area">
            📍 {product.approximateArea}
            {!product.isLocationExact && <span className="lp-detail__approx"> (approximate location)</span>}
          </p>
        )}

        {product.availabilityNotes && (
          <p className="lp-detail__avail">{product.availabilityNotes}</p>
        )}
      </SoftCard>

      {product.isContactAvailable && (product.contactPhone || product.whatsApp || product.facebookUrl || product.instagramUrl) && (
        <SoftCard hoverable={false} className="lp-detail__section">
          <SectionHeader title="Contact" />
          <div className="lp-detail__contacts">
            {product.contactPhone && <span>📞 {product.contactPhone}</span>}
            {product.whatsApp && <span>💬 {product.whatsApp}</span>}
            {product.facebookUrl && (
              <SoftButton size="sm" onClick={() => window.open(product.facebookUrl!, '_blank')}>
                Facebook
              </SoftButton>
            )}
            {product.instagramUrl && (
              <SoftButton size="sm" onClick={() => window.open(product.instagramUrl!, '_blank')}>
                Instagram
              </SoftButton>
            )}
          </div>
        </SoftCard>
      )}

      <div className="lp-detail__actions">
        {product.requiresLeadRequest && (
          <SoftButton onClick={handleRequestDetails}>Request Details</SoftButton>
        )}
        <SoftButton onClick={handleReservePickup}>Reserve Pickup</SoftButton>
        {!product.isContactAvailable && (
          <SoftButton variant="primary" onClick={handleUnlockContact}>
            Unlock Contact
          </SoftButton>
        )}
      </div>
    </div>
  );
}
