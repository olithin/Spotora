import './StatRing.css';

interface StatRingProps {
  label: string;
  value: string | number;
  icon: string;
}

export default function StatRing({ label, value, icon }: StatRingProps) {
  return (
    <div className="stat-ring neu-raised">
      <span className="stat-ring__icon">{icon}</span>
      <span className="stat-ring__value">{value}</span>
      <span className="stat-ring__label">{label}</span>
    </div>
  );
}
