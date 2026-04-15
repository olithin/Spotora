import { test, expect } from '@playwright/test';
import { createApiClients } from '../../../src/fixtures';
import { parseJson } from '../../../src/utils/parseJson';
import { expectSuccessEnvelope } from '../../../src/assertions/apiEnvelope';
import type { ApiEnvelope, PagedResult, PlaceDto } from '../../../src/types';

test.describe('Spotora Places API @api @regression', () => {
  test('Get places by city slug @smoke', async ({ request }) => {
    const clients = createApiClients(request);
    const res = await clients.places.getAll({ citySlug: 'loutraki' });

    expect(res.status()).toBe(200);
    const body = await parseJson<ApiEnvelope<PagedResult<PlaceDto>>>(res);
    expectSuccessEnvelope(body);
    expect(body.data?.items?.length ?? 0).toBeGreaterThanOrEqual(1);
  });
});
