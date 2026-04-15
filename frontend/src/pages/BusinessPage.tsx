import SectionHeader from '../components/SectionHeader';
import SoftCard from '../components/SoftCard';
import SoftButton from '../components/SoftButton';
import './BusinessPage.css';

const PLANS = [
  {
    name: 'Starter',
    features: ['Basic listing', 'Up to 3 photos', 'Community visibility'],
    highlighted: false,
  },
  {
    name: 'Growth',
    features: [
      'Verified badge',
      'Up to 10 photos',
      'Featured placement',
      'Priority in search',
      'Lead notifications',
    ],
    highlighted: true,
  },
  {
    name: 'Premium',
    features: [
      'Everything in Growth',
      'Sponsored promotion',
      'Analytics dashboard',
      'Affiliate link support',
      'Dedicated account manager',
    ],
    highlighted: false,
  },
];

export default function BusinessPage() {
  return (
    <div className="business-page">
      <SectionHeader
        title="For Business"
        subtitle="Grow your local business with Spotora"
      />

      <div className="business-page__intro neu-panel">
        <h2>Reach tourists visiting Greek resort towns</h2>
        <p>
          List your products, get verified, and connect with visitors looking for
          authentic local experiences. From olive oil to handmade goods — put your
          business on the map.
        </p>
      </div>

      <div className="business-page__plans">
        {PLANS.map((plan) => (
          <SoftCard
            key={plan.name}
            className={`business-page__plan ${plan.highlighted ? 'business-page__plan--highlight' : ''}`}
            hoverable={false}
          >
            <h3 className="business-page__plan-name">{plan.name}</h3>
            <ul className="business-page__plan-features">
              {plan.features.map((f) => (
                <li key={f}>✓ {f}</li>
              ))}
            </ul>
            <SoftButton variant={plan.highlighted ? 'primary' : 'default'}>
              {plan.highlighted ? 'Get Started' : 'Learn More'}
            </SoftButton>
          </SoftCard>
        ))}
      </div>

      <div className="business-page__stats">
        <SoftCard hoverable={false} className="business-page__stat">
          <span className="business-page__stat-value">500+</span>
          <span className="business-page__stat-label">Active Listings</span>
        </SoftCard>
        <SoftCard hoverable={false} className="business-page__stat">
          <span className="business-page__stat-value">12K</span>
          <span className="business-page__stat-label">Monthly Visitors</span>
        </SoftCard>
        <SoftCard hoverable={false} className="business-page__stat">
          <span className="business-page__stat-value">89%</span>
          <span className="business-page__stat-label">Satisfaction Rate</span>
        </SoftCard>
      </div>
    </div>
  );
}
