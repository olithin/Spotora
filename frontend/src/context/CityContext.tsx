import {
  createContext,
  useContext,
  useState,
  useCallback,
  useEffect,
  type ReactNode,
} from 'react';
import { cityService } from '../api';
import type { CityDto } from '../types';

interface CityContextValue {
  cities: CityDto[];
  selectedCity: CityDto | null;
  loading: boolean;
  error: string | null;
  selectCity: (slug: string) => void;
  refreshCities: () => Promise<CityDto[]>;
}

const CityContext = createContext<CityContextValue | null>(null);

const CITY_SLUG_KEY = 'selected_city_slug';

export function CityProvider({ children }: { children: ReactNode }) {
  const [cities, setCities] = useState<CityDto[]>([]);
  const [selectedCity, setSelectedCity] = useState<CityDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const refreshCities = useCallback(async (): Promise<CityDto[]> => {
    setLoading(true);
    setError(null);
    try {
      const res = await cityService.getAll();
      if (res.success) {
        setCities(res.data);
        return res.data;
      }
    } catch {
      setError('Failed to load cities');
    } finally {
      setLoading(false);
    }
    return [];
  }, []);

  useEffect(() => {
    refreshCities().then((loadedCities) => {
      if (!loadedCities || loadedCities.length === 0) return;

      const savedSlug = localStorage.getItem(CITY_SLUG_KEY);
      const match = loadedCities.find((c) => c.slug === savedSlug);
      setSelectedCity(match ?? loadedCities[0]);
    });
  }, [refreshCities]);

  const selectCity = useCallback(
    (slug: string) => {
      const city = cities.find((c) => c.slug === slug);
      if (city) {
        setSelectedCity(city);
        localStorage.setItem(CITY_SLUG_KEY, slug);
      }
    },
    [cities],
  );

  return (
    <CityContext.Provider
      value={{ cities, selectedCity, loading, error, selectCity, refreshCities }}
    >
      {children}
    </CityContext.Provider>
  );
}

export function useCity(): CityContextValue {
  const ctx = useContext(CityContext);
  if (!ctx) throw new Error('useCity must be used within CityProvider');
  return ctx;
}
