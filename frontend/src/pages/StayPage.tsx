import { useParams } from 'react-router-dom';
import { useCity, useApiData } from '../hooks';
import { stayService } from '../api';
import SectionHeader from '../components/SectionHeader';
import StayCard from '../components/StayCard';
import LoadingState from '../components/LoadingState';
import EmptyState from '../components/EmptyState';
import ErrorState from '../components/ErrorState';
import './StayPage.css';

export default function StayPage() {
  const { selectedCity } = useCity();
  const { citySlug } = useParams();
  const slug = citySlug ?? selectedCity?.slug ?? '';

  const { data: stays, loading, error, refetch } = useApiData(
    () => stayService.getByCitySlug(slug),
    [slug],
  );

  return (
    <div className="stay-page">
      <SectionHeader
        title="Where to Stay"
        subtitle={`Accommodation in ${selectedCity?.name ?? 'your city'}`}
      />

      {loading && <LoadingState />}
      {error && <ErrorState message={error} onRetry={refetch} />}
      {!loading && !error && (!stays || stays.length === 0) && (
        <EmptyState
          icon="⌂"
          title="No stays found"
          message="There are no accommodation listings for this city yet."
        />
      )}

      <div className="stay-page__grid">
        {stays?.map((stay) => (
          <StayCard key={stay.id} stay={stay} />
        ))}
      </div>
    </div>
  );
}
