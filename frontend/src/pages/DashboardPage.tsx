import { useNavigate, useParams } from 'react-router-dom';
import { useCity, useApiData } from '../hooks';
import { placeService, stayService, localProductService } from '../api';
import HeroPanel from '../components/HeroPanel';
import SectionHeader from '../components/SectionHeader';
import StatRing from '../components/StatRing';
import SoftCard from '../components/SoftCard';
import SoftButton from '../components/SoftButton';
import LoadingState from '../components/LoadingState';
import './DashboardPage.css';

export default function DashboardPage() {
  const { selectedCity } = useCity();
  const { citySlug } = useParams();
  const navigate = useNavigate();
  const slug = citySlug ?? selectedCity?.slug ?? '';

  const { data: places, loading: loadingPlaces } = useApiData(
    () => placeService.getByCitySlug(slug),
    [slug],
  );
  const { data: stays, loading: loadingStays } = useApiData(
    () => stayService.getByCitySlug(slug),
    [slug],
  );
  const { data: products, loading: loadingProducts } = useApiData(
    () => localProductService.getByCitySlug(slug),
    [slug],
  );

  const loading = loadingPlaces || loadingStays || loadingProducts;

  return (
    <div className="dashboard">
      <HeroPanel />

      {loading ? (
        <LoadingState message="Loading city overview..." />
      ) : (
        <>
          <section className="dashboard__stats">
            <SectionHeader title="City Overview" subtitle={`What's in ${selectedCity?.name ?? 'this city'}`} />
            <div className="dashboard__stats-grid">
              <StatRing icon="◉" label="Places" value={places?.length ?? 0} />
              <StatRing icon="⌂" label="Stays" value={stays?.length ?? 0} />
              <StatRing icon="⧫" label="Local Products" value={products?.length ?? 0} />
            </div>
          </section>

          <section className="dashboard__modules">
            <SectionHeader title="Quick Access" />
            <div className="dashboard__modules-grid">
              <SoftCard
                className="dashboard__module"
                onClick={() => navigate(`/cities/${slug}/discover`)}
              >
                <span className="dashboard__module-icon">◉</span>
                <h3>Discover</h3>
                <p>Explore restaurants, beaches, and attractions</p>
              </SoftCard>

              <SoftCard
                className="dashboard__module"
                onClick={() => navigate(`/cities/${slug}/stay`)}
              >
                <span className="dashboard__module-icon">⌂</span>
                <h3>Stay</h3>
                <p>Hotels, apartments, and studios</p>
              </SoftCard>

              <SoftCard
                className="dashboard__module"
                onClick={() => navigate(`/cities/${slug}/buy-local`)}
              >
                <span className="dashboard__module-icon">⧫</span>
                <h3>Buy Local</h3>
                <p>Olive oil, honey, bakeries, and more</p>
              </SoftCard>

              <SoftCard
                className="dashboard__module"
                onClick={() => navigate('/favorites')}
              >
                <span className="dashboard__module-icon">♡</span>
                <h3>Favorites</h3>
                <p>Your saved spots and recommendations</p>
              </SoftCard>
            </div>
          </section>

          <section className="dashboard__cta">
            <SoftCard hoverable={false} className="dashboard__cta-card">
              <div className="dashboard__cta-content">
                <h3>Are you a local business?</h3>
                <p>List your products and reach tourists visiting {selectedCity?.name ?? 'your city'}.</p>
                <SoftButton
                  variant="primary"
                  onClick={() => navigate('/business')}
                >
                  Learn More
                </SoftButton>
              </div>
              <div className="dashboard__cta-blob" />
            </SoftCard>
          </section>
        </>
      )}
    </div>
  );
}
