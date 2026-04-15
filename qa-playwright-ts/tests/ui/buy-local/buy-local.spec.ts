import { test, expect } from '../../../src/fixtures';
import { CitySlugs } from '../../../src/constants/cities';

test.describe('Spotora Buy Local @ui @buylocal @regression', () => {
  test('Open Buy Local page for a city @smoke', async ({ page, cityPage, sidebar }) => {
    await cityPage.openDashboard(CitySlugs.loutraki);

    await test.step('Navigate via sidebar', () => sidebar.goToBuyLocal());

    await test.step('Assert Buy Local route and heading', async () => {
      await expect(page).toHaveURL(new RegExp(`/cities/${CitySlugs.loutraki}/buy-local`));
      await expect(page.getByRole('heading', { name: 'Buy Local' })).toBeVisible();
    });
  });
});
