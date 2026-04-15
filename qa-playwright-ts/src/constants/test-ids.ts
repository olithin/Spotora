export const TID = {
  // Sidebar navigation
  SIDEBAR: 'sidebar',
  NAV_DASHBOARD: 'nav-dashboard',
  NAV_DISCOVER: 'nav-discover',
  NAV_STAY: 'nav-stay',
  NAV_BUY_LOCAL: 'nav-buy-local',
  NAV_BUSINESS: 'nav-business',
  NAV_FAVORITES: 'nav-favorites',
  NAV_LOGIN: 'nav-login',

  // Login page
  LOGIN_EMAIL: 'login-email-input',
  LOGIN_PASSWORD: 'login-password-input',
  LOGIN_SUBMIT: 'login-submit-button',

  // Register page
  REGISTER_EMAIL: 'register-email-input',
  REGISTER_PASSWORD: 'register-password-input',
  REGISTER_CONFIRM_PASSWORD: 'register-confirm-password-input',
  REGISTER_SUBMIT: 'register-submit-button',

  // City switcher
  CITY_SWITCHER: 'city-switcher',

  // Search
  SEARCH_INPUT: 'search-input',

  // Hero panel
  HERO_EXPLORE_BTN: 'hero-explore-button',
  HERO_BUY_LOCAL_BTN: 'hero-buy-local-button',

  // State components
  LOADING: 'loading-state',
  EMPTY: 'empty-state',
  ERROR: 'error-state',

  // Review form
  REVIEW_FORM: 'review-form',
  REVIEW_STAR: (n: number) => `review-star-${n}`,
  REVIEW_COMMENT: 'review-comment-input',
  REVIEW_SUBMIT: 'review-submit-button',
  REVIEW_SUCCESS: 'review-success',

  // Dynamic cards
  PLACE_CARD: (id: string) => `place-card-${id}`,
  STAY_CARD: (id: string) => `stay-card-${id}`,
  LOCAL_PRODUCT_CARD: (id: string) => `local-product-card-${id}`,
  FAVORITE_BTN: (placeId: string) => `favorite-btn-${placeId}`,

  // Filter chips (DiscoverPage uses these prefixes)
  FILTER_PRICE: (value: string) => `filter-price-${value}`,
  FILTER_RATING: (value: string) => `filter-rating-${value}`,
} as const;
