/**
 * Central data-testid values shared by Spotora UI and automation.
 * Prefer importing from here instead of scattering string literals.
 */
export const TestIds = {
  sidebar: 'sidebar',
  navDashboard: 'nav-dashboard',
  navDiscover: 'nav-discover',
  navStay: 'nav-stay',
  navBuyLocal: 'nav-buy-local',
  navFavorites: 'nav-favorites',
  navLogin: 'nav-login',
  navBusiness: 'nav-business',
  citySwitcher: 'city-switcher',
  searchInput: 'search-input',
  loadingState: 'loading-state',
  emptyState: 'empty-state',
  errorState: 'error-state',
  loginEmail: 'login-email-input',
  loginPassword: 'login-password-input',
  loginSubmit: 'login-submit-button',
  heroExplore: 'hero-explore-button',
  heroBuyLocal: 'hero-buy-local-button',
} as const;

export function placeCardTestId(placeId: string): string {
  return `place-card-${placeId}`;
}

export function localProductCardTestId(productId: string): string {
  return `local-product-card-${productId}`;
}

export function stayCardTestId(stayId: string): string {
  return `stay-card-${stayId}`;
}
