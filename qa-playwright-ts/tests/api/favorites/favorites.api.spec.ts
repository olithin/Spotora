import { test, expect, createApiClients } from '../../../src/fixtures';
import { buildFavoritePayload } from '../../../src/data';
import { parseJson } from '../../../src/utils/parseJson';
import { expectSuccessEnvelope } from '../../../src/assertions/apiEnvelope';
import type { ApiEnvelope, FavoriteDto, PagedResult, PlaceDto } from '../../../src/types';

test.describe('Spotora Favorites API @api @favorites @regression', () => {
  test('Get my favorites when authenticated @smoke', async ({ authorizedApiContext }) => {
    const clients = createApiClients(authorizedApiContext);
    const res = await clients.favorites.getMine();

    expect(res.status()).toBe(200);
    const body = await parseJson<ApiEnvelope<FavoriteDto[]>>(res);
    expectSuccessEnvelope(body);
    expect(Array.isArray(body.data)).toBe(true);
  });

  test('Add favorite for a place not yet favorited (or receive conflict) @regression', async ({
    authorizedApiContext,
  }) => {
    const api = createApiClients(authorizedApiContext);

    const placesRes = await api.places.getAll({ citySlug: 'loutraki' });
    const placesBody = await parseJson<ApiEnvelope<PagedResult<PlaceDto>>>(placesRes);
    expectSuccessEnvelope(placesBody);
    const placeId = placesBody.data?.items?.[0]?.id;
    expect(placeId).toBeTruthy();

    const favRes = await api.favorites.getMine();
    const favBody = await parseJson<ApiEnvelope<FavoriteDto[]>>(favRes);
    expectSuccessEnvelope(favBody);
    const existing = new Set((favBody.data ?? []).map((f) => f.placeId));
    const target =
      placesBody.data?.items?.find((p) => !existing.has(p.id)) ?? placesBody.data?.items?.[0];
    expect(target).toBeTruthy();

    const post = await api.favorites.create(buildFavoritePayload(target!.id));
    expect([201, 409]).toContain(post.status());
  });
});
