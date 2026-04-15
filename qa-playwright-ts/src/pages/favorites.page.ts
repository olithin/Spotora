import type { Page } from '@playwright/test';
import { Routes } from '../constants/routes';
import { TestIds } from '../constants/testIds';

export class FavoritesPage {
  constructor(private readonly page: Page) {}

  async open(): Promise<void> {
    await this.page.goto(Routes.favorites());
  }

  heading() {
    return this.page.getByRole('heading', { name: 'Your Favorites' });
  }

  emptyState() {
    return this.page.getByTestId(TestIds.emptyState);
  }

  loading() {
    return this.page.getByTestId(TestIds.loadingState);
  }
}
