import { test, expect } from '@playwright/test';
import { createApiClients } from '../../../src/fixtures';
import { parseJson } from '../../../src/utils/parseJson';
import { expectSuccessEnvelope } from '../../../src/assertions/apiEnvelope';
import type { ApiEnvelope } from '../../../src/types';
import type { CityDto, CityDetailDto } from '../../../src/types';

test.describe('Spotora Cities API @api @regression', () => {
  test('Get all cities @smoke', async ({ request }) => {
    const clients = createApiClients(request);
    const res = await clients.cities.getAll();

    expect(res.status()).toBe(200);
    const body = await parseJson<ApiEnvelope<CityDto[]>>(res);
    expectSuccessEnvelope(body);
    expect(Array.isArray(body.data)).toBe(true);
    expect((body.data ?? []).length).toBeGreaterThanOrEqual(1);
  });

  test('Get city by slug @smoke', async ({ request }) => {
    const clients = createApiClients(request);
    const res = await clients.cities.getBySlug('loutraki');

    expect(res.status()).toBe(200);
    const body = await parseJson<ApiEnvelope<CityDetailDto>>(res);
    expectSuccessEnvelope(body);
    expect(body.data?.slug).toBe('loutraki');
    expect(body.data?.name).toBeTruthy();
  });
});
