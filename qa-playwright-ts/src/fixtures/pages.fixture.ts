import { test as base } from '@playwright/test';
import { LoginPage } from '../pages/login.page.js';
import { DashboardPage } from '../pages/dashboard.page.js';
import { DiscoverPage } from '../pages/discover.page.js';
import { StayPage } from '../pages/stay.page.js';
import { BuyLocalPage } from '../pages/buy-local.page.js';
import { FavoritesPage } from '../pages/favorites.page.js';
import { Sidebar } from '../components/sidebar.component.js';
import { CitySwitcher } from '../components/city-switcher.component.js';

type PageFixtures = {
  loginPage: LoginPage;
  dashboardPage: DashboardPage;
  discoverPage: DiscoverPage;
  stayPage: StayPage;
  buyLocalPage: BuyLocalPage;
  favoritesPage: FavoritesPage;
  sidebar: Sidebar;
  citySwitcher: CitySwitcher;
};

export const test = base.extend<PageFixtures>({
  loginPage: async ({ page }, use) => {
    await use(new LoginPage(page));
  },
  dashboardPage: async ({ page }, use) => {
    await use(new DashboardPage(page));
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
});
