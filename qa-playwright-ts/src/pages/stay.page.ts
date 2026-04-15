import type { Page } from '@playwright/test';
import { Routes } from '../constants/routes';
import { TestIds } from '../constants/testIds';

export class StayPage {
  constructor(private readonly page: Page) {}

  async open(citySlug: string): Promise<void> {
    await this.page.goto(Routes.cityStay(citySlug));
  }

  heading() {
    return this.page.getByRole('heading', { name: 'Where to Stay' });
  }

  loading() {
    return this.page.getByTestId(TestIds.loadingState);
  }

  emptyState() {
    return this.page.getByTestId(TestIds.emptyState);
  }

  stayCards() {
    return this.page.locator('[data-testid^="stay-card-"]');
  }
}
