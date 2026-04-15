/** City-scoped and global UI routes for Spotora. */
export const Routes = {
  login: () => '/login',
  favorites: () => '/favorites',
  cityDashboard: (citySlug: string) => `/cities/${citySlug}`,
  cityDiscover: (citySlug: string) => `/cities/${citySlug}/discover`,
  cityStay: (citySlug: string) => `/cities/${citySlug}/stay`,
  cityBuyLocal: (citySlug: string) => `/cities/${citySlug}/buy-local`,
} as const;
