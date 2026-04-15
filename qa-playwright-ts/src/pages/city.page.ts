import type { Page } from '@playwright/test';
import { Routes } from '../constants/routes';

/**
 * City-scoped navigation helpers (Spotora routes under /cities/:slug).
 * Dashboard is the default landing for a city.
 */
export class CityPage {
  constructor(private readonly page: Page) {}

  async openDashboard(citySlug: string): Promise<void> {
    await this.page.goto(Routes.cityDashboard(citySlug));
  }

  async openDiscover(citySlug: string): Promise<void> {
    await this.page.goto(Routes.cityDiscover(citySlug));
  }

  async openStay(citySlug: string): Promise<void> {
    await this.page.goto(Routes.cityStay(citySlug));
  }

  async openBuyLocal(citySlug: string): Promise<void> {
    await this.page.goto(Routes.cityBuyLocal(citySlug));
  }
}
