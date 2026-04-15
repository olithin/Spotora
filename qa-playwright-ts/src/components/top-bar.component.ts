import type { Page } from '@playwright/test';

export class TopBar {
  constructor(private readonly page: Page) {}

  root() {
    return this.page.getByRole('banner');
  }

  menuToggle() {
    return this.page.getByRole('button', { name: 'Toggle menu' });
  }

  cityLabel() {
    return this.page.locator('.topbar__city-label');
  }
}
