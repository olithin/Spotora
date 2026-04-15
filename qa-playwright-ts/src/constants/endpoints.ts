export const API = {
  AUTH: {
    LOGIN: '/api/auth/login',
    REGISTER: '/api/auth/register',
  },
  CITIES: {
    LIST: '/api/cities',
    BY_SLUG: (slug: string) => `/api/cities/${slug}`,
  },
  PLACES: {
    LIST: '/api/places',
    BY_ID: (id: string) => `/api/places/${id}`,
  },
  STAYS: {
    LIST: '/api/stays',
  },
  LOCAL_PRODUCTS: {
    LIST: '/api/local-products',
    BY_ID: (id: string) => `/api/local-products/${id}`,
  },
  FAVORITES: {
    CREATE: '/api/favorites',
    MY_LIST: '/api/me/favorites',
  },
  REVIEWS: {
    CREATE: '/api/reviews',
  },
} as const;
