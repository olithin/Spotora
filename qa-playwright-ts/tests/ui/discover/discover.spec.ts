import { test, expect } from '../../../src/fixtures';
import { CitySlugs } from '../../../src/constants/cities';

test.describe('Spotora Discover @ui @regression', () => {
  test('Open Discover for current city @smoke', async ({ page, cityPage, sidebar, discoverPage }) => {
    await cityPage.openDashboard(CitySlugs.loutraki);

    await test.step('Navigate via sidebar', () => sidebar.goToDiscover());

    await test.step('Assert Discover route and heading', async () => {
      await expect(page).toHaveURL(new RegExp(`/cities/${CitySlugs.loutraki}/discover`));
      await expect(discoverPage.titleHeading()).toBeVisible();
    });
  });

  test('Discover shows graceful empty state after extreme search @regression', async ({
    discoverPage,
    searchBar,
  }) => {
    await discoverPage.open(CitySlugs.loutraki);

    await test.step('Wait for initial load to finish', async () => {
      await discoverPage.loading().waitFor({ state: 'hidden', timeout: 30_000 }).catch(() => {});
    });

    await test.step('Search for unlikely string', () => searchBar.search('__spotora_no_results_zz__'));

    await test.step('Assert empty state copy', async () => {
      await expect(discoverPage.noPlacesFoundHeading()).toBeVisible({ timeout: 15_000 });
      await expect(discoverPage.emptyState()).toBeVisible();
    });
  });
});
