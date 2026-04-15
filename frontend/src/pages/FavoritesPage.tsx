import { useAuth, useApiData } from '../hooks';
import { favoriteService } from '../api';
import SectionHeader from '../components/SectionHeader';
import PlaceCard from '../components/PlaceCard';
import LoadingState from '../components/LoadingState';
import EmptyState from '../components/EmptyState';
import ErrorState from '../components/ErrorState';
import './FavoritesPage.css';

export default function FavoritesPage() {
  const { isAuthenticated } = useAuth();

  const { data: favorites, loading, error, refetch } = useApiData(
    () => favoriteService.getMine(),
    [isAuthenticated],
  );

  if (!isAuthenticated) {
    return (
      <EmptyState
        icon="♡"
        title="Sign in to see your favorites"
        message="Save places you love and find them here."
      />
    );
  }

  return (
    <div className="favorites-page">
      <SectionHeader title="Your Favorites" subtitle="Places you've saved" />

      {loading && <LoadingState />}
      {error && <ErrorState message={error} onRetry={refetch} />}
      {!loading && !error && (!favorites || favorites.length === 0) && (
        <EmptyState
          icon="♡"
          title="No favorites yet"
          message="Explore and save places you love."
        />
      )}

      <div className="favorites-page__grid">
        {favorites?.map((fav) => (
          <PlaceCard key={fav.id} place={fav.place} />
        ))}
      </div>
    </div>
  );
}
