import { test, expect } from '@playwright/test';
import { createApiClients } from '../../../src/fixtures';
import { parseJson } from '../../../src/utils/parseJson';
import { expectSuccessEnvelope } from '../../../src/assertions/apiEnvelope';
import type { ApiEnvelope, PagedResult, StayDto } from '../../../src/types';

test.describe('Spotora Stays API @api @regression', () => {
  test('Get stays by city slug @smoke', async ({ request }) => {
    const clients = createApiClients(request);
    const res = await clients.stays.getAll({ citySlug: 'kavala' });

    expect(res.status()).toBe(200);
    const body = await parseJson<ApiEnvelope<PagedResult<StayDto>>>(res);
    expectSuccessEnvelope(body);
    expect(Array.isArray(body.data?.items)).toBe(true);
  });
});
