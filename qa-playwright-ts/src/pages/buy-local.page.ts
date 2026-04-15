import type { Page } from '@playwright/test';
import { Routes } from '../constants/routes';
import { TestIds } from '../constants/testIds';

export class BuyLocalPage {
  constructor(private readonly page: Page) {}

  async open(citySlug: string): Promise<void> {
    await this.page.goto(Routes.cityBuyLocal(citySlug));
  }

  heading() {
    return this.page.getByRole('heading', { name: 'Buy Local' });
  }

  loading() {
    return this.page.getByTestId(TestIds.loadingState);
  }

  emptyState() {
    return this.page.getByTestId(TestIds.emptyState);
  }

  productCards() {
    return this.page.locator('[data-testid^="local-product-card-"]');
  }
}
