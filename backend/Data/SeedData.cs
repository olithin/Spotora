using LocalFlow.Api.Entities;
using LocalFlow.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db, IPasswordHasher passwordHasher)
    {
        if (await db.Cities.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        // ===== Cities =====
        var loutraki = new City
        {
            Id = Guid.NewGuid(), Name = "Loutraki", Slug = "loutraki", Country = "Greece",
            Description = "A coastal resort town famous for thermal springs, casino, and crystal-clear waters.",
            HeroImageUrl = "https://images.unsplash.com/photo-loutraki", IsActive = true
        };
        var kavala = new City
        {
            Id = Guid.NewGuid(), Name = "Kavala", Slug = "kavala", Country = "Greece",
            Description = "A vibrant port city known for its old town, Byzantine castle, and waterfront.",
            HeroImageUrl = "https://images.unsplash.com/photo-kavala", IsActive = true
        };
        db.Cities.AddRange(loutraki, kavala);

        // ===== Categories =====
        var catFood = new Category { Id = Guid.NewGuid(), Name = "Food & Dining", Slug = "food", Icon = "utensils" };
        var catBeach = new Category { Id = Guid.NewGuid(), Name = "Beaches", Slug = "beach", Icon = "umbrella-beach" };
        var catSpa = new Category { Id = Guid.NewGuid(), Name = "Spa & Wellness", Slug = "spa", Icon = "spa" };
        var catSights = new Category { Id = Guid.NewGuid(), Name = "Sightseeing", Slug = "sightseeing", Icon = "landmark" };
        var catNightlife = new Category { Id = Guid.NewGuid(), Name = "Nightlife", Slug = "nightlife", Icon = "glass-cheers" };
        db.Categories.AddRange(catFood, catBeach, catSpa, catSights, catNightlife);

        // ===== Product Categories =====
        var pcOlive = new ProductCategory { Id = Guid.NewGuid(), Name = "Olive Oil", Slug = "olive-oil" };
        var pcHoney = new ProductCategory { Id = Guid.NewGuid(), Name = "Honey", Slug = "honey" };
        var pcBakery = new ProductCategory { Id = Guid.NewGuid(), Name = "Bakery", Slug = "bakery" };
        var pcWine = new ProductCategory { Id = Guid.NewGuid(), Name = "Wine & Spirits", Slug = "wine" };
        var pcHandmade = new ProductCategory { Id = Guid.NewGuid(), Name = "Handmade Crafts", Slug = "handmade" };
        var pcSeafood = new ProductCategory { Id = Guid.NewGuid(), Name = "Fresh Seafood", Slug = "seafood" };
        db.ProductCategories.AddRange(pcOlive, pcHoney, pcBakery, pcWine, pcHandmade, pcSeafood);

        // ===== Loutraki Places =====
        var thermalSpa = NewPlace(loutraki.Id, "Loutraki Thermal Spa",
            "Historic thermal spa with natural mineral waters.", "Lekka 24, Loutraki",
            37.9715, 22.9796, PriceLevel.Moderate, 4.5, true, now);
        var beach = NewPlace(loutraki.Id, "Poseidon Beach",
            "Popular sandy beach with clear waters.", "Coastal Road, Loutraki",
            37.9748, 22.9752, PriceLevel.Budget, 4.2, true, now);
        var taverna = NewPlace(loutraki.Id, "Taverna Yianni",
            "Family-run taverna serving fresh seafood since 1985.", "Ethnikis Antistaseos 15",
            37.9730, 22.9780, PriceLevel.Moderate, 4.7, false, now);
        var casino = NewPlace(loutraki.Id, "Casino Loutraki",
            "One of Europe's largest casinos with entertainment.", "Posidonos 48, Loutraki",
            37.9760, 22.9810, PriceLevel.Premium, 4.0, true, now,
            MonetizationType.Affiliate, PublicLocationLevel.Exact);
        var hotelPos = NewPlace(loutraki.Id, "Poseidon Resort Hotel",
            "4-star resort with sea views and pool.", "Coastal Avenue 22",
            37.9740, 22.9760, PriceLevel.Premium, 4.3, true, now);
        var aptSunrise = NewPlace(loutraki.Id, "Sunrise Apartments",
            "Modern self-catering apartments near the beach.", "Kapodistriou 8",
            37.9725, 22.9770, PriceLevel.Budget, 4.1, false, now);

        db.Places.AddRange(thermalSpa, beach, taverna, casino, hotelPos, aptSunrise);

        // ===== Kavala Places =====
        var oldTown = NewPlace(kavala.Id, "Panagia Old Town",
            "Historic hilltop quarter with panoramic harbor views.", "Panagia, Kavala",
            40.9399, 24.4028, PriceLevel.Budget, 4.8, true, now);
        var imaret = NewPlace(kavala.Id, "Imaret",
            "Ottoman-era monument converted into a luxury hotel.", "Poulidou 30-32",
            40.9392, 24.4050, PriceLevel.Luxury, 4.9, true, now);
        var rapidaBeach = NewPlace(kavala.Id, "Rapida Beach",
            "Hidden gem beach with turquoise waters.", "Kalamitsa, Kavala",
            40.9250, 24.4200, PriceLevel.Budget, 4.4, false, now);
        var fishTaverna = NewPlace(kavala.Id, "Psarotaverna tou Nikola",
            "Beloved fish taverna on the waterfront.", "Harbor Promenade",
            40.9380, 24.4010, PriceLevel.Moderate, 4.6, true, now);

        db.Places.AddRange(oldTown, imaret, rapidaBeach, fishTaverna);

        // ===== Place-Category Links =====
        db.PlaceCategories.AddRange(
            new PlaceCategory { PlaceId = thermalSpa.Id, CategoryId = catSpa.Id },
            new PlaceCategory { PlaceId = beach.Id, CategoryId = catBeach.Id },
            new PlaceCategory { PlaceId = taverna.Id, CategoryId = catFood.Id },
            new PlaceCategory { PlaceId = casino.Id, CategoryId = catNightlife.Id },
            new PlaceCategory { PlaceId = casino.Id, CategoryId = catSights.Id },
            new PlaceCategory { PlaceId = oldTown.Id, CategoryId = catSights.Id },
            new PlaceCategory { PlaceId = imaret.Id, CategoryId = catSights.Id },
            new PlaceCategory { PlaceId = rapidaBeach.Id, CategoryId = catBeach.Id },
            new PlaceCategory { PlaceId = fishTaverna.Id, CategoryId = catFood.Id });

        // ===== Stay Infos =====
        db.StayInfos.AddRange(
            new StayInfo { Id = Guid.NewGuid(), PlaceId = hotelPos.Id, StayType = StayType.Hotel,
                PriceFrom = 85, PriceTo = 220, BookingUrl = "https://booking.com/poseidon-loutraki",
                DirectPhone = "+30 27440 12345", HasAvailabilityInfo = true },
            new StayInfo { Id = Guid.NewGuid(), PlaceId = aptSunrise.Id, StayType = StayType.Apartment,
                PriceFrom = 45, PriceTo = 90, DirectPhone = "+30 27440 67890", HasAvailabilityInfo = false },
            new StayInfo { Id = Guid.NewGuid(), PlaceId = imaret.Id, StayType = StayType.Hotel,
                PriceFrom = 200, PriceTo = 500, BookingUrl = "https://booking.com/imaret-kavala",
                DirectPhone = "+30 2510 620151", HasAvailabilityInfo = true });

        // ===== Opening Hours (Thermal Spa) =====
        for (var d = DayOfWeek.Monday; d <= DayOfWeek.Saturday; d++)
            db.OpeningHours.Add(new OpeningHour { Id = Guid.NewGuid(), PlaceId = thermalSpa.Id,
                DayOfWeek = d, OpenTime = new TimeOnly(8, 0), CloseTime = new TimeOnly(20, 0) });
        db.OpeningHours.Add(new OpeningHour { Id = Guid.NewGuid(), PlaceId = thermalSpa.Id,
            DayOfWeek = DayOfWeek.Sunday, OpenTime = new TimeOnly(9, 0), CloseTime = new TimeOnly(14, 0) });

        // ===== Promotions (including sponsored) =====
        db.Promotions.AddRange(
            new Promotion { Id = Guid.NewGuid(), PlaceId = thermalSpa.Id, Title = "Summer Wellness Pass",
                Description = "20% off weekly spa passes.", IsSponsored = true, Priority = 10,
                StartDate = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 9, 30, 23, 59, 59, DateTimeKind.Utc) },
            new Promotion { Id = Guid.NewGuid(), PlaceId = hotelPos.Id, Title = "Early Bird Booking",
                Description = "Book 30 days in advance and save 15%.", IsSponsored = false, Priority = 5,
                StartDate = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc) });

        // ===== Local Product Listings — Loutraki =====
        var oliveOilListing = NewListing(loutraki.Id, pcOlive.Id, SellerType.VerifiedBusiness,
            "Korinthian Gold Extra Virgin Olive Oil",
            "Cold-pressed olive oil from ancient Corinthian groves.", "€8-€22",
            "Loutraki Agricultural Area", "Agrotiki Odos, Loutraki", 37.968, 22.985,
            phone: "+30 27440 11111", verified: true, monetization: MonetizationType.None,
            location: PublicLocationLevel.Exact, now: now);

        var honeyListing = NewListing(loutraki.Id, pcHoney.Id, SellerType.LocalSeller,
            "Mountain Thyme Honey",
            "Raw unfiltered honey from wildflower meadows above Loutraki.", "€12 per jar",
            "Loutraki Saturday Market", null, 37.972, 22.978,
            whatsApp: "+306912345678", verified: false, monetization: MonetizationType.LeadGen,
            location: PublicLocationLevel.Approximate, now: now);

        var bakeryListing = NewListing(loutraki.Id, pcBakery.Id, SellerType.VerifiedBusiness,
            "Artisan Sourdough & Koulouri",
            "Daily baked bread and pastries using heritage grain.", "€2-€6",
            "Central Loutraki", "Ethnarchou Makariou 5", 37.973, 22.977,
            phone: "+30 27440 22222", instagram: "https://instagram.com/loutraki_bakery",
            verified: true, monetization: MonetizationType.Subscription,
            location: PublicLocationLevel.Exact, now: now);

        var wineListing = NewListing(loutraki.Id, pcWine.Id, SellerType.VerifiedBusiness,
            "Nemea Red Wine Selection",
            "Award-winning Agiorgitiko wines from nearby Nemea.", "€10-€45",
            "Loutraki Center", "Plateia Loutraki 3", 37.974, 22.976,
            phone: "+30 27440 33333", facebook: "https://facebook.com/nemea-wines",
            verified: true, monetization: MonetizationType.Affiliate,
            location: PublicLocationLevel.Exact, now: now);

        // Community recommendation (no direct contact)
        var communityTip = NewListing(loutraki.Id, pcOlive.Id, SellerType.CommunityRecommendation,
            "Grandma Eleni's Olive Oil",
            "Locals say the best homemade olive oil in Loutraki — ask at the central kiosk.", null,
            "Near central square", null, null, null,
            verified: false, monetization: MonetizationType.None,
            location: PublicLocationLevel.Hidden, now: now);

        db.LocalProductListings.AddRange(oliveOilListing, honeyListing, bakeryListing, wineListing, communityTip);

        // ===== Local Product Listings — Kavala =====
        var kvOlive = NewListing(kavala.Id, pcOlive.Id, SellerType.VerifiedBusiness,
            "Thassos Olive Oil - Premium Grade",
            "Premium olive oil from the island of Thassos.", "€10-€30",
            "Kavala Center", "Eleftherias Square", 40.938, 24.402,
            phone: "+30 2510 111111", verified: true, monetization: MonetizationType.None,
            location: PublicLocationLevel.Exact, now: now);

        var kvFish = NewListing(kavala.Id, pcSeafood.Id, SellerType.LocalSeller,
            "Fresh Daily Catch - Harbor Fishermen",
            "Buy directly from fishermen at the harbor before 10am.", "Market price",
            "Kavala Harbor", null, 40.937, 24.401,
            whatsApp: "+306999876543", verified: false, monetization: MonetizationType.LeadGen,
            location: PublicLocationLevel.Approximate, now: now,
            availability: "Daily 6am-10am, weather permitting.");

        var kvCeramics = NewListing(kavala.Id, pcHandmade.Id, SellerType.VerifiedBusiness,
            "Handcrafted Ceramic Tableware",
            "Traditional ceramics inspired by Byzantine patterns.", "€15-€80",
            "Panagia Old Town", "Panagia Old Town, Kavala", 40.940, 24.403,
            phone: "+30 2510 222222", instagram: "https://instagram.com/kavala_ceramics",
            verified: true, monetization: MonetizationType.Subscription,
            location: PublicLocationLevel.Exact, now: now);

        db.LocalProductListings.AddRange(kvOlive, kvFish, kvCeramics);

        // ===== Affiliate Offer =====
        db.AffiliateOffers.Add(new AffiliateOffer
        {
            Id = Guid.NewGuid(), CityId = loutraki.Id, PlaceId = casino.Id,
            Title = "Casino Loutraki VIP Package", PartnerName = "Casino Loutraki",
            ExternalUrl = "https://casinoloutraki.gr/vip-package?ref=localflow",
            Category = "Entertainment", CommissionModel = "CPA €5 per booking",
            IsActive = true, CreatedAt = now
        });

        // ===== Seller Plan =====
        db.SellerPlans.AddRange(
            new SellerPlan { Id = Guid.NewGuid(), Name = "Free", CanBeFeatured = false,
                CanHaveVerifiedBadge = false, MaxPhotos = 2, PriorityBoost = 0, IsActive = true },
            new SellerPlan { Id = Guid.NewGuid(), Name = "Pro", CanBeFeatured = true,
                CanHaveVerifiedBadge = true, MaxPhotos = 10, PriorityBoost = 5, IsActive = true },
            new SellerPlan { Id = Guid.NewGuid(), Name = "Premium", CanBeFeatured = true,
                CanHaveVerifiedBadge = true, MaxPhotos = 25, PriorityBoost = 10, IsActive = true });

        // ===== Admin user =====
        db.Users.Add(new User
        {
            Id = Guid.NewGuid(), Email = "admin@localflow.dev",
            PasswordHash = passwordHasher.Hash("Admin123!"),
            Role = UserRole.Admin, CreatedAt = now
        });

        await db.SaveChangesAsync();
    }

    private static Place NewPlace(Guid cityId, string name, string desc, string addr,
        double lat, double lng, PriceLevel price, double rating, bool featured, DateTime now,
        MonetizationType monetization = MonetizationType.None,
        PublicLocationLevel location = PublicLocationLevel.Exact) => new()
    {
        Id = Guid.NewGuid(), CityId = cityId, Name = name, Description = desc, Address = addr,
        Latitude = lat, Longitude = lng, PriceLevel = price, AverageRating = rating,
        IsFeatured = featured, IsActive = true, MonetizationType = monetization,
        PublicLocationLevel = location, CreatedAt = now
    };

    private static LocalProductListing NewListing(Guid cityId, Guid catId, SellerType seller,
        string title, string? desc, string? price, string? area, string? address,
        double? lat, double? lng,
        string? phone = null, string? whatsApp = null, string? facebook = null,
        string? instagram = null, bool verified = false,
        MonetizationType monetization = MonetizationType.None,
        PublicLocationLevel location = PublicLocationLevel.Exact,
        DateTime now = default, string? availability = null) => new()
    {
        Id = Guid.NewGuid(), CityId = cityId, ProductCategoryId = catId, SellerType = seller,
        Title = title, Description = desc, PriceText = price, ApproximateArea = area,
        AddressText = address, Latitude = lat, Longitude = lng,
        ContactPhone = phone, WhatsApp = whatsApp, FacebookUrl = facebook, InstagramUrl = instagram,
        IsVerified = verified, IsActive = true, MonetizationType = monetization,
        PublicLocationLevel = location, AvailabilityNotes = availability, CreatedAt = now
    };
}
