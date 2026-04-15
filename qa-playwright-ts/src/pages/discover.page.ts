import type { Page } from '@playwright/test';
import { Routes } from '../constants/routes';
import { TestIds } from '../constants/testIds';

export class DiscoverPage {
  constructor(private readonly page: Page) {}

  async open(citySlug: string): Promise<void> {
    await this.page.goto(Routes.cityDiscover(citySlug));
  }

  /** Main page title ("Discover"). */
  titleHeading() {
    return this.page.getByRole('heading', { name: 'Discover' });
  }

  loading() {
    return this.page.getByTestId(TestIds.loadingState);
  }

  emptyState() {
    return this.page.getByTestId(TestIds.emptyState);
  }

  /** Shown when filters/search yield no places (Discover empty state). */
  noPlacesFoundHeading() {
    return this.page.getByRole('heading', { name: 'No places found' });
  }

  placeCards() {
    return this.page.locator('[data-testid^="place-card-"]');
  }
}
