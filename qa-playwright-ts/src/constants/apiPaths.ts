/** REST paths relative to API_BASE_URL (no trailing slash on base). */
export const ApiPaths = {
  authLogin: '/api/auth/login',
  authRegister: '/api/auth/register',
  cities: '/api/cities',
  cityBySlug: (slug: string) => `/api/cities/${encodeURIComponent(slug)}`,
  places: '/api/places',
  placeById: (id: string) => `/api/places/${id}`,
  stays: '/api/stays',
  localProducts: '/api/local-products',
  localProductById: (id: string) => `/api/local-products/${encodeURIComponent(id)}`,
  favorites: '/api/favorites',
  myFavorites: '/api/me/favorites',
  reviews: '/api/reviews',
} as const;
