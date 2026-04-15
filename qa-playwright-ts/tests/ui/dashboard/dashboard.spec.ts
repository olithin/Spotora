import { test, expect } from '../../../src/fixtures';
import { CitySlugs } from '../../../src/constants/cities';

test.describe('Spotora Dashboard @ui @regression', () => {
  test('Dashboard shows hero actions for a city @smoke', async ({ dashboardPage }) => {
    await dashboardPage.open(CitySlugs.loutraki);

    await test.step('Assert primary hero CTAs', async () => {
      await expect(dashboardPage.heroExploreButton()).toBeVisible();
      await expect(dashboardPage.heroBuyLocalButton()).toBeVisible();
    });
  });
});
