import type { Page } from '@playwright/test';

/**
 * Reusable filter chip interactions (Discover uses test ids; Buy Local uses labels only).
 */
export class FilterPanel {
  constructor(private readonly page: Page) {}

  categoryChip(value: string) {
    return this.page.getByTestId(`filter-category-${value}`);
  }

  priceChip(label: string) {
    return this.page.getByTestId(`filter-price-${label}`);
  }

  sellerTypeButton(name: string | RegExp) {
    return this.page.getByRole('button', { name });
  }
}
