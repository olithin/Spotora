const DAY_NAMES = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];

export function dayName(dayOfWeek: number): string {
  return DAY_NAMES[dayOfWeek] ?? `Day ${dayOfWeek}`;
}

export function priceLevelLabel(level: number): string {
  if (level <= 1) return '$';
  if (level === 2) return '$$';
  if (level === 3) return '$$$';
  return '$$$$';
}

export function stayTypeLabel(type: string): string {
  const map: Record<string, string> = {
    Hotel: 'Hotel',
    Apartment: 'Apartment',
    Studio: 'Studio',
    Villa: 'Villa',
    Hostel: 'Hostel',
  };
  return map[type] ?? type;
}

export function sellerTypeLabel(type: string): string {
  const map: Record<string, string> = {
    VerifiedBusiness: 'Verified Business',
    LocalSeller: 'Local Seller',
    CommunityRecommendation: 'Community Tip',
  };
  return map[type] ?? type;
}

export function truncate(text: string, maxLength: number): string {
  if (text.length <= maxLength) return text;
  return text.slice(0, maxLength).trimEnd() + '...';
}
