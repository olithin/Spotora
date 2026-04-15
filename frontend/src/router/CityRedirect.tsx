import { Navigate } from 'react-router-dom';
import { useCity } from '../hooks';
import LoadingState from '../components/LoadingState';

/**
 * Redirects `/` to `/cities/{selectedCitySlug}` once cities are loaded.
 */
export default function CityRedirect() {
  const { selectedCity, loading } = useCity();

  if (loading) return <LoadingState message="Finding your city..." />;

  if (selectedCity) {
    return <Navigate to={`/cities/${selectedCity.slug}`} replace />;
  }

  return <LoadingState message="No cities available." />;
}
