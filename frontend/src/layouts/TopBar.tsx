import { useCity } from '../hooks';
import CitySwitcher from '../components/CitySwitcher';
import SearchBar from '../components/SearchBar';
import './TopBar.css';

interface TopBarProps {
  onMenuToggle?: () => void;
}

export default function TopBar({ onMenuToggle }: TopBarProps) {
  const { selectedCity } = useCity();

  return (
    <header className="topbar neu-raised-sm">
      <button
        className="topbar__menu-btn"
        onClick={onMenuToggle}
        aria-label="Toggle menu"
      >
        ☰
      </button>

      <div className="topbar__left">
        <CitySwitcher />
      </div>

      <div className="topbar__center">
        <SearchBar />
      </div>

      <div className="topbar__right">
        {selectedCity && (
          <span className="topbar__city-label">
            📍 {selectedCity.name}, {selectedCity.country}
          </span>
        )}
      </div>
    </header>
  );
}
