import { test as base } from '@playwright/test';
import type { APIRequestContext } from '@playwright/test';
import { env, requireTestCredentials } from '../config/env';
import {
  AuthApiClient,
  CitiesApiClient,
  FavoritesApiClient,
  LocalProductsApiClient,
  PlacesApiClient,
  ReviewsApiClient,
  StaysApiClient,
} from '../api-clients';
import {
  BuyLocalPage,
  CityPage,
  DashboardPage,
  DiscoverPage,
  FavoritesPage,
  LoginPage,
  StayPage,
} from '../pages';
import { CitySwitcher, SearchBar, Sidebar } from '../components';
import { parseJson } from '../utils/parseJson';
import type { ApiEnvelope, AuthResponseBody } from '../types';

type AppFixtures = {
  loginPage: LoginPage;
  dashboardPage: DashboardPage;
  cityPage: CityPage;
  discoverPage: DiscoverPage;
  stayPage: StayPage;
  buyLocalPage: BuyLocalPage;
  favoritesPage: FavoritesPage;
  sidebar: Sidebar;
  citySwitcher: CitySwitcher;
  searchBar: SearchBar;
  /** Authenticated API context (Bearer from login). Dispose after test. */
  authorizedApiContext: APIRequestContext;
};

export const test = base.extend<AppFixtures>({
  loginPage: async ({ page }, use) => {
    await use(new LoginPage(page));
  },
  dashboardPage: async ({ page }, use) => {
    await use(new DashboardPage(page));
  },
  cityPage: async ({ page }, use) => {
    await use(new CityPage(page));
  },
  discoverPage: async ({ page }, use) => {
    await use(new DiscoverPage(page));
  },
  stayPage: async ({ page }, use) => {
    await use(new StayPage(page));
  },
  buyLocalPage: async ({ page }, use) => {
    await use(new BuyLocalPage(page));
  },
  favoritesPage: async ({ page }, use) => {
    await use(new FavoritesPage(page));
  },
  sidebar: async ({ page }, use) => {
    await use(new Sidebar(page));
  },
  citySwitcher: async ({ page }, use) => {
    await use(new CitySwitcher(page));
  },
  searchBar: async ({ page }, use) => {
    await use(new SearchBar(page));
  },
  /** Logs in via public API once, then provides a disposable context with Bearer set. */
  authorizedApiContext: async ({ playwright }, use) => {
    const { email, password } = requireTestCredentials();
    const anon = await playwright.request.newContext({
      baseURL: env.apiBaseURL,
      extraHTTPHeaders: { Accept: 'application/json' },
    });
    const authClient = new AuthApiClient(anon);
    const loginRes = await authClient.login({ email, password });
    if (!loginRes.ok()) {
      await anon.dispose();
      throw new Error(`Login failed for API fixture: HTTP ${loginRes.status()}`);
    }
    const body = await parseJson<ApiEnvelope<AuthResponseBody>>(loginRes);
    const token = body.data?.token;
    if (!token) {
      await anon.dispose();
      throw new Error('Login response missing token for API fixture.');
    }
    await anon.dispose();

    const ctx = await playwright.request.newContext({
      baseURL: env.apiBaseURL,
      extraHTTPHeaders: {
        Accept: 'application/json',
        Authorization: `Bearer ${token}`,
      },
    });
    await use(ctx);
    await ctx.dispose();
  },
});

export { expect } from '@playwright/test';

/**
 * Typed API clients for one Playwright `APIRequestContext`.
 * Authorization is whatever the context was created with (anonymous or Bearer).
 */
export function createApiClients(request: APIRequestContext) {
  return {
    auth: new AuthApiClient(request),
    cities: new CitiesApiClient(request),
    places: new PlacesApiClient(request),
    stays: new StaysApiClient(request),
    localProducts: new LocalProductsApiClient(request),
    favorites: new FavoritesApiClient(request),
    reviews: new ReviewsApiClient(request),
  };
}
