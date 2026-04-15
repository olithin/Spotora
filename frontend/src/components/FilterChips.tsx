import './FilterChips.css';

interface FilterOption {
  value: string;
  label: string;
}

interface FilterChipsProps {
  options: FilterOption[];
  selected: string;
  onSelect: (value: string) => void;
  testIdPrefix?: string;
}

export default function FilterChips({
  options,
  selected,
  onSelect,
  testIdPrefix,
}: FilterChipsProps) {
  return (
    <div className="filter-chips">
      {options.map((opt) => (
        <button
          key={opt.value}
          className={`neu-chip ${selected === opt.value ? 'neu-chip--active' : ''}`}
          onClick={() => onSelect(opt.value === selected ? '' : opt.value)}
          data-testid={testIdPrefix ? `${testIdPrefix}-${opt.value}` : undefined}
        >
          {opt.label}
        </button>
      ))}
    </div>
  );
}
