# LocalFlow API

Multi-city travel discovery backend for Greece resort towns with monetization support.

Helps users **discover where to go**, **where to stay**, **what to buy from locals**, and supports **lead generation**, **affiliate tracking**, and **sponsored placements**.

## Tech Stack

- ASP.NET Core 9 Web API
- Entity Framework Core + PostgreSQL
- JWT Authentication
- FluentValidation
- Swagger / OpenAPI

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL 14+](https://www.postgresql.org/download/)

## Quick Start

```bash
# Start PostgreSQL (Docker)
docker run --name localflow-db -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres:16

# Run the API
cd backend
dotnet run
```

The database is auto-migrated and seeded on first run in Development mode.

Open Swagger at **http://localhost:5000/swagger**

## Project Structure

```
backend/
├── Common/              # Enums and shared value types
├── Configurations/      # EF Core entity configs + JWT settings
├── Controllers/         # API endpoints (thin)
├── Data/                # DbContext + seed data
├── DTOs/                # Request/response models
├── Entities/            # Domain models (23 entities)
├── Extensions/          # DI registration extension methods
├── Interfaces/          # Service contracts (15 interfaces)
├── Mappings/            # Entity-to-DTO mapping extensions
├── Middleware/           # Global exception handling
├── Services/            # Business logic (15 implementations)
├── Validators/          # FluentValidation rules
├── Program.cs           # App entry point
└── requests.http        # Example HTTP requests
```

## API Endpoints

### Public Discovery
| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/cities` | List active cities |
| GET | `/api/cities/{slug}` | City detail |
| GET | `/api/places?citySlug=` | Places (filtered by city, category, featured) |
| GET | `/api/places/{id}` | Place detail with reviews, hours, promotions |
| GET | `/api/stays?citySlug=` | Accommodation listings |
| GET | `/api/local-products?citySlug=` | Local product listings |
| GET | `/api/local-products/{id}` | Product detail (contact hidden by rules) |
| GET | `/api/affiliate-offers?citySlug=` | Affiliate offers for a city |

### Auth
| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/auth/register` | Register |
| POST | `/api/auth/login` | Login (returns JWT) |

### User Actions (auth required)
| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/reviews` | Submit a review |
| POST | `/api/favorites` | Add to favorites |
| GET | `/api/me/favorites` | Get my favorites |

### Tracking & Monetization
| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/outbound-clicks` | Track outbound click |

### Lead Flow
| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/leads` | Submit a lead request |
| POST | `/api/contact-reveals` | Request contact reveal |
| POST | `/api/reservation-requests` | Request reservation |

### Community
| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/listing-suggestions` | Suggest a new listing |
| POST | `/api/listing-reports` | Report a listing |

## Monetization Model

- **MonetizationType** on each listing/place: `None`, `Affiliate`, `LeadGen`, `Sponsored`, `Subscription`
- **PublicLocationLevel**: `Hidden`, `Approximate`, `Exact` — controls what location data is exposed
- **SellerType**: `VerifiedBusiness` (contact visible), `LocalSeller` (contact behind lead flow), `CommunityRecommendation` (no contact)
- **OutboundClick tracking** for all affiliate/external links
- **SellerPlan/Subscription** entities ready for paid tiers

## Contact Visibility Rules

| Seller Type | Contact in List | Contact in Detail | Action Required |
|---|---|---|---|
| VerifiedBusiness | Hidden | Shown | None |
| LocalSeller | Hidden | Hidden | Lead request or contact reveal |
| CommunityRecommendation | N/A | N/A | No contact exists |

## Seed Data

- **2 cities**: Loutraki, Kavala
- **10 places** across both cities
- **8 local product listings** (verified, non-verified, community recommendation)
- **3 stays**, **5 categories**, **6 product categories**
- **1 affiliate offer**, **3 seller plans**, **2 promotions**
- Admin user: `admin@localflow.dev` / `Admin123!`

## Seed User

| Email | Password | Role |
|---|---|---|
| `admin@localflow.dev` | `Admin123!` | Admin |

## EF Core Migrations

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
dotnet ef migrations remove
```
