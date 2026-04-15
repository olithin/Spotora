import { NavLink, useParams } from 'react-router-dom';
import { useAuth } from '../hooks';
import './Sidebar.css';

const NAV_ITEMS = [
  { to: '', label: 'Dashboard', icon: '◈', testId: 'nav-dashboard' },
  { to: '/discover', label: 'Discover', icon: '◉', testId: 'nav-discover' },
  { to: '/stay', label: 'Stay', icon: '⌂', testId: 'nav-stay' },
  { to: '/buy-local', label: 'Buy Local', icon: '⧫', testId: 'nav-buy-local' },
];

export default function Sidebar() {
  const { citySlug } = useParams();
  const { isAuthenticated, logout } = useAuth();
  const base = citySlug ? `/cities/${citySlug}` : '';

  return (
    <aside className="sidebar neu-raised" data-testid="sidebar">
      <div className="sidebar__logo">
        <span className="sidebar__logo-mark">S</span>
        <span className="sidebar__logo-text">Spotora</span>
      </div>

      <nav className="sidebar__nav">
        {NAV_ITEMS.map((item) => (
          <NavLink
            key={item.testId}
            to={`${base}${item.to}`}
            end={item.to === ''}
            className={({ isActive }) =>
              `neu-nav-item sidebar__link ${isActive ? 'neu-nav-item--active' : ''}`
            }
            data-testid={item.testId}
          >
            <span className="sidebar__icon">{item.icon}</span>
            {item.label}
          </NavLink>
        ))}

        <NavLink
          to="/business"
          className={({ isActive }) =>
            `neu-nav-item sidebar__link ${isActive ? 'neu-nav-item--active' : ''}`
          }
          data-testid="nav-business"
        >
          <span className="sidebar__icon">⬡</span>
          Business
        </NavLink>
      </nav>

      <div className="sidebar__bottom">
        {isAuthenticated ? (
          <>
            <NavLink
              to="/favorites"
              className={({ isActive }) =>
                `neu-nav-item sidebar__link ${isActive ? 'neu-nav-item--active' : ''}`
              }
              data-testid="nav-favorites"
            >
              <span className="sidebar__icon">♡</span>
              Favorites
            </NavLink>
            <button className="neu-nav-item sidebar__link" onClick={logout}>
              <span className="sidebar__icon">↗</span>
              Logout
            </button>
          </>
        ) : (
          <NavLink
            to="/login"
            className={({ isActive }) =>
              `neu-nav-item sidebar__link ${isActive ? 'neu-nav-item--active' : ''}`
            }
            data-testid="nav-login"
          >
            <span className="sidebar__icon">→</span>
            Sign In
          </NavLink>
        )}
      </div>
    </aside>
  );
}
