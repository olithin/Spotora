import { useState, useMemo } from 'react';
import { useParams } from 'react-router-dom';
import { useCity, useApiData, useAuth } from '../hooks';
import { localProductService, leadService } from '../api';
import SectionHeader from '../components/SectionHeader';
import SearchBar from '../components/SearchBar';
import FilterChips from '../components/FilterChips';
import LocalProductCard from '../components/LocalProductCard';
import LoadingState from '../components/LoadingState';
import EmptyState from '../components/EmptyState';
import ErrorState from '../components/ErrorState';
import './BuyLocalPage.css';

const SELLER_TYPE_FILTERS = [
  { value: 'VerifiedBusiness', label: 'Verified' },
  { value: 'LocalSeller', label: 'Local Seller' },
  { value: 'CommunityRecommendation', label: 'Community' },
];

export default function BuyLocalPage() {
  const { selectedCity } = useCity();
  const { isAuthenticated } = useAuth();
  const { citySlug } = useParams();
  const slug = citySlug ?? selectedCity?.slug ?? '';

  const { data: products, loading, error, refetch } = useApiData(
    () => localProductService.getByCitySlug(slug),
    [slug],
  );

  const [search, setSearch] = useState('');
  const [sellerFilter, setSellerFilter] = useState('');

  const filtered = useMemo(() => {
    if (!products) return [];
    return products.filter((p) => {
      if (search && !p.title.toLowerCase().includes(search.toLowerCase())) return false;
      if (sellerFilter && p.sellerType !== sellerFilter) return false;
      return true;
    });
  }, [products, search, sellerFilter]);

  const handleRequestDetails = (productId: string) => {
    if (!isAuthenticated) {
      alert('Please sign in to request details.');
      return;
    }
    leadService
      .createLead({
        localProductListingId: productId,
        contactMethod: 'platform',
        notes: null,
      })
      .then(() => alert('Request sent! The seller will be notified.'))
      .catch(() => alert('Something went wrong. Please try again.'));
  };

  const handleReservePickup = (productId: string) => {
    if (!isAuthenticated) {
      alert('Please sign in to reserve a pickup.');
      return;
    }
    leadService
      .createReservation({
        localProductListingId: productId,
        requestedDate: new Date().toISOString(),
        requestedQuantity: 1,
        notes: null,
      })
      .then(() => alert('Reservation request submitted!'))
      .catch(() => alert('Something went wrong. Please try again.'));
  };

  const handleUnlockContact = (productId: string) => {
    if (!isAuthenticated) {
      alert('Please sign in to unlock contact info.');
      return;
    }
    leadService
      .createContactReveal({
        localProductListingId: productId,
        revealType: 'phone',
      })
      .then(() => alert('Contact information unlocked!'))
      .catch(() => alert('Something went wrong. Please try again.'));
  };

  return (
    <div className="buylocal-page">
      <SectionHeader
        title="Buy Local"
        subtitle={`Support local producers in ${selectedCity?.name ?? 'your city'}`}
      />

      <div className="buylocal-page__filters">
        <SearchBar placeholder="Search products..." onSearch={setSearch} />
        <FilterChips
          options={SELLER_TYPE_FILTERS}
          selected={sellerFilter}
          onSelect={setSellerFilter}
        />
      </div>

      {loading && <LoadingState />}
      {error && <ErrorState message={error} onRetry={refetch} />}
      {!loading && !error && filtered.length === 0 && (
        <EmptyState
          icon="⧫"
          title="No local products found"
          message="There are no listings for this city yet."
        />
      )}

      <div className="buylocal-page__grid">
        {filtered.map((product) => (
          <LocalProductCard
            key={product.id}
            product={product}
            onRequestDetails={() => handleRequestDetails(product.id)}
            onReservePickup={() => handleReservePickup(product.id)}
            onUnlockContact={() => handleUnlockContact(product.id)}
          />
        ))}
      </div>
    </div>
  );
}
