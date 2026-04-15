import { test, expect } from '@playwright/test';
import { createApiClients } from '../../../src/fixtures';
import { parseJson } from '../../../src/utils/parseJson';
import { expectSuccessEnvelope } from '../../../src/assertions/apiEnvelope';
import type { ApiEnvelope, LocalProductDto, PagedResult } from '../../../src/types';

test.describe('Spotora Local Products API @api @buylocal @regression', () => {
  test('Get local products by city slug @smoke', async ({ request }) => {
    const clients = createApiClients(request);
    const res = await clients.localProducts.getAll({ citySlug: 'loutraki' });

    expect(res.status()).toBe(200);
    const body = await parseJson<ApiEnvelope<PagedResult<LocalProductDto>>>(res);
    expectSuccessEnvelope(body);
    expect(body.data?.items?.length ?? 0).toBeGreaterThanOrEqual(1);
  });
});
