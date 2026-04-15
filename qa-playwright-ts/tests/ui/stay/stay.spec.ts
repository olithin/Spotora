import { test, expect } from '../../../src/fixtures';
import { CitySlugs } from '../../../src/constants/cities';

test.describe('Spotora Stay @ui @regression', () => {
  test('Open Stay page for a city @smoke', async ({ page, cityPage, sidebar }) => {
    await cityPage.openDashboard(CitySlugs.kavala);

    await test.step('Navigate via sidebar', () => sidebar.goToStay());

    await test.step('Assert Stay route and heading', async () => {
      await expect(page).toHaveURL(new RegExp(`/cities/${CitySlugs.kavala}/stay`));
      await expect(page.getByRole('heading', { name: 'Where to Stay' })).toBeVisible();
    });
  });
});
