import { test, expect } from '../../../src/fixtures';
import { CitySlugs } from '../../../src/constants/cities';

test.describe('Spotora multi-city navigation @ui @regression', () => {
  test('Open city dashboard by slug @smoke', async ({ page, cityPage }) => {
    await test.step('Navigate to Loutraki dashboard', () => cityPage.openDashboard(CitySlugs.loutraki));

    await test.step('Assert URL reflects slug', async () => {
      await expect(page).toHaveURL(new RegExp(`/cities/${CitySlugs.loutraki}(/|$)`));
    });
  });

  test('Switch between Loutraki and Kavala @smoke', async ({ page, cityPage, citySwitcher }) => {
    await cityPage.openDashboard(CitySlugs.loutraki);

    await test.step('Select Kavala in switcher', () => citySwitcher.selectBySlug(CitySlugs.kavala));

    await test.step('Assert URL updated to Kavala', async () => {
      await expect(page).toHaveURL(new RegExp(`/cities/${CitySlugs.kavala}(/|$)`));
    });

    await test.step('Select Loutraki again', () => citySwitcher.selectBySlug(CitySlugs.loutraki));

    await test.step('Assert URL back to Loutraki', async () => {
      await expect(page).toHaveURL(new RegExp(`/cities/${CitySlugs.loutraki}(/|$)`));
    });
  });
});
