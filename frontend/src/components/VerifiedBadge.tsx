import './VerifiedBadge.css';

interface VerifiedBadgeProps {
  sellerType: string;
}

export default function VerifiedBadge({ sellerType }: VerifiedBadgeProps) {
  if (sellerType === 'VerifiedBusiness') {
    return <span className="verified-badge verified-badge--verified">✓ Verified</span>;
  }
  if (sellerType === 'CommunityRecommendation') {
    return (
      <span className="verified-badge verified-badge--community">♦ Community</span>
    );
  }
  return <span className="verified-badge verified-badge--local">● Local</span>;
}
