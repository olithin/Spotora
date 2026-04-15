import { useState } from 'react';

interface SearchBarProps {
  placeholder?: string;
  onSearch?: (query: string) => void;
}

export default function SearchBar({
  placeholder = 'Search places, stays, products...',
  onSearch,
}: SearchBarProps) {
  const [query, setQuery] = useState('');

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value;
    setQuery(value);
    onSearch?.(value);
  };

  return (
    <input
      type="text"
      className="neu-input"
      placeholder={placeholder}
      value={query}
      onChange={handleChange}
      data-testid="search-input"
      aria-label="Search"
    />
  );
}
