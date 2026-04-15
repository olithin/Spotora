import { useState, useMemo } from 'react';
import { useParams } from 'react-router-dom';
import { useCity, useApiData } from '../hooks';
import { placeService } from '../api';
import SectionHeader from '../components/SectionHeader';
import SearchBar from '../components/SearchBar';
import FilterChips from '../components/FilterChips';
import PlaceCard from '../components/PlaceCard';
import LoadingState from '../components/LoadingState';
import EmptyState from '../components/EmptyState';
import ErrorState from '../components/ErrorState';
import './DiscoverPage.css';

const PRICE_FILTERS = [
  { value: 'Budget', label: 'Budget' },
  { value: 'Moderate', label: 'Moderate' },
  { value: 'Expensive', label: 'Expensive' },
  { value: 'Luxury', label: 'Luxury' },
];

const RATING_FILTERS = [
  { value: '3', label: '3+ ★' },
  { value: '4', label: '4+ ★' },
  { value: '4.5', label: '4.5+ ★' },
];

export default function DiscoverPage() {
  const { selectedCity } = useCity();
  const { citySlug } = useParams();
  const slug = citySlug ?? selectedCity?.slug ?? '';

  const { data: places, loading, error, refetch } = useApiData(
    () => placeService.getByCitySlug(slug),
    [slug],
  );

  const [search, setSearch] = useState('');
  const [categoryFilter, setCategoryFilter] = useState('');
  const [priceFilter, setPriceFilter] = useState('');
  const [ratingFilter, setRatingFilter] = useState('');

  const categories = useMemo(() => {
    if (!places) return [];
    const seen = new Set<string>();
    const result: { value: string; label: string }[] = [];
    for (const p of places) {
      for (const c of p.categories) {
        if (!seen.has(c)) {
          seen.add(c);
          result.push({ value: c, label: c });
        }
      }
    }
    return result;
  }, [places]);

  const filtered = useMemo(() => {
    if (!places) return [];
    return places.filter((p) => {
      if (search && !p.name.toLowerCase().includes(search.toLowerCase())) return false;
      if (categoryFilter && !p.categories.includes(categoryFilter)) return false;
      if (priceFilter && p.priceLevel !== priceFilter) return false;
      if (ratingFilter && (p.averageRating ?? 0) < Number(ratingFilter)) return false;
      return true;
    });
  }, [places, search, categoryFilter, priceFilter, ratingFilter]);

  return (
    <div className="discover-page">
      <SectionHeader
        title="Discover"
        subtitle={`Explore places in ${selectedCity?.name ?? 'your city'}`}
      />

      <div className="discover-page__filters">
        <SearchBar placeholder="Search places..." onSearch={setSearch} />

        <div className="discover-page__chips">
          {categories.length > 0 && (
            <FilterChips
              options={categories}
              selected={categoryFilter}
              onSelect={setCategoryFilter}
              testIdPrefix="filter-category"
            />
          )}
          <FilterChips
            options={PRICE_FILTERS}
            selected={priceFilter}
            onSelect={setPriceFilter}
            testIdPrefix="filter-price"
          />
          <FilterChips
            options={RATING_FILTERS}
            selected={ratingFilter}
            onSelect={setRatingFilter}
            testIdPrefix="filter-rating"
          />
        </div>
      </div>

      {loading && <LoadingState />}
      {error && <ErrorState message={error} onRetry={refetch} />}
      {!loading && !error && filtered.length === 0 && (
        <EmptyState
          title="No places found"
          message="Try adjusting your filters or search."
        />
      )}

      <div className="discover-page__grid">
        {filtered.map((place) => (
          <PlaceCard key={place.id} place={place} />
        ))}
      </div>
    </div>
  );
}
