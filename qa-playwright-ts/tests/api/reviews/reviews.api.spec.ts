import { test, expect, createApiClients } from '../../../src/fixtures';
import { buildReviewPayload } from '../../../src/data';
import { parseJson } from '../../../src/utils/parseJson';
import { expectSuccessEnvelope } from '../../../src/assertions/apiEnvelope';
import type { ApiEnvelope, PagedResult, PlaceDto, ReviewDto } from '../../../src/types';

test.describe('Spotora Reviews API @api @regression', () => {
  test('Create review for a place (or receive business rule conflict) @regression', async ({
    authorizedApiContext,
  }) => {
    const api = createApiClients(authorizedApiContext);

    const placesRes = await api.places.getAll({ citySlug: 'kavala' });
    const placesBody = await parseJson<ApiEnvelope<PagedResult<PlaceDto>>>(placesRes);
    expectSuccessEnvelope(placesBody);
    const placeId = placesBody.data?.items?.[0]?.id;
    expect(placeId).toBeTruthy();

    const res = await api.reviews.create(
      buildReviewPayload(placeId!, 5, `Spotora QA ${Date.now()}`),
    );

    expect([201, 409]).toContain(res.status());

    if (res.status() === 201) {
      const body = await parseJson<ApiEnvelope<ReviewDto>>(res);
      expectSuccessEnvelope(body);
      expect(body.data?.placeId).toBe(placeId);
    }
  });
});
