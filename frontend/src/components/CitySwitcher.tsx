import { useCity } from '../hooks';
import './CitySwitcher.css';

export default function CitySwitcher() {
  const { cities, selectedCity, selectCity, loading } = useCity();

  if (loading || cities.length === 0) return null;

  return (
    <div className="city-switcher" data-testid="city-switcher">
      <select
        className="city-switcher__select neu-input"
        value={selectedCity?.slug ?? ''}
        onChange={(e) => selectCity(e.target.value)}
        aria-label="Select city"
      >
        {cities.map((c) => (
          <option key={c.slug} value={c.slug}>
            {c.name}
          </option>
        ))}
      </select>
    </div>
  );
}
