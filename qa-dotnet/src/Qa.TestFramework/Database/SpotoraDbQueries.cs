namespace Qa.TestFramework.Database;

/// <summary>Parameterized SQL aligned with EF Core PostgreSQL migrations (quoted identifiers).</summary>
public static class SpotoraDbQueries
{
    public const string CountCities = "SELECT COUNT(*) FROM \"Cities\";";

    public const string CountCityBySlug = "SELECT COUNT(*) FROM \"Cities\" WHERE \"Slug\" = @slug;";

    public const string CountPlacesForCitySlug =
        "SELECT COUNT(*) FROM \"Places\" p INNER JOIN \"Cities\" c ON p.\"CityId\" = c.\"Id\" WHERE c.\"Slug\" = @slug;";

    public const string CountStaysForCitySlug =
        "SELECT COUNT(*) FROM \"StayInfos\" s INNER JOIN \"Places\" p ON s.\"PlaceId\" = p.\"Id\" INNER JOIN \"Cities\" c ON p.\"CityId\" = c.\"Id\" WHERE c.\"Slug\" = @slug;";

    public const string CountLocalProductsForCitySlug =
        "SELECT COUNT(*) FROM \"LocalProductListings\" l INNER JOIN \"Cities\" c ON l.\"CityId\" = c.\"Id\" WHERE c.\"Slug\" = @slug;";

    public const string CountFavoritesForUserEmail =
        "SELECT COUNT(*) FROM \"Favorites\" f INNER JOIN \"Users\" u ON f.\"UserId\" = u.\"Id\" WHERE u.\"Email\" = @email;";

    public const string CountReviewsForUserEmail =
        "SELECT COUNT(*) FROM \"Reviews\" r INNER JOIN \"Users\" u ON r.\"UserId\" = u.\"Id\" WHERE u.\"Email\" = @email;";

    public const string FirstPlaceIdForCitySlug =
        "SELECT p.\"Id\" FROM \"Places\" p INNER JOIN \"Cities\" c ON p.\"CityId\" = c.\"Id\" WHERE c.\"Slug\" = @slug LIMIT 1;";
}
