import { useNavigate, useParams } from 'react-router-dom';
import SoftButton from './SoftButton';
import { useCity } from '../hooks';
import './HeroPanel.css';

export default function HeroPanel() {
  const { selectedCity } = useCity();
  const { citySlug } = useParams();
  const navigate = useNavigate();
  const slug = citySlug ?? selectedCity?.slug;

  return (
    <div className="hero-panel neu-panel">
      <div className="hero-panel__content">
        <h1 className="hero-panel__title">
          Explore {selectedCity?.name ?? 'your city'}
        </h1>
        <p className="hero-panel__description">
          {selectedCity?.description ??
            'Discover the best local spots, stays, and artisanal products.'}
        </p>
        <div className="hero-panel__actions">
          <SoftButton
            variant="primary"
            size="lg"
            data-testid="hero-explore-button"
            onClick={() => slug && navigate(`/cities/${slug}/discover`)}
          >
            Explore Places
          </SoftButton>
          <SoftButton
            size="lg"
            data-testid="hero-buy-local-button"
            onClick={() => slug && navigate(`/cities/${slug}/buy-local`)}
          >
            Buy Local
          </SoftButton>
        </div>
      </div>

      {/* Decorative gradient blobs */}
      <div className="hero-panel__blob hero-panel__blob--1" />
      <div className="hero-panel__blob hero-panel__blob--2" />
    </div>
  );
}
