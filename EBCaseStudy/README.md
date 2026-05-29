# EnterBridge Procurement Case Study

ASP.NET Core 8 web app for browsing products/pricing from the EnterBridge API and managing local orders in SQLite.

## Run locally

**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download)

```bash
cd EBCaseStudy
dotnet run
```

Open **https://localhost:7xxx** (port shown in terminal). Trust the dev HTTPS cert if prompted:

```bash
dotnet dev-certs https --trust
```

## What was built

| Requirement | Implementation |
|---|---|
| Display products & pricing from API | Home catalog + product detail pages |
| Create orders with price at time of order | Orders capture latest API price when submitted |
| Store orders locally | SQLite via EF Core (`ebcasestudy.db`) |
| Track submitting user | Session-based display name (Settings page) |
| Price movement insight | Price history chart on product page |
| Recurring orders | Quick Buy on home cards (uses last ordered qty) |
| Analytics page | Placeholder — per-product charts on detail page |

## Architecture

- **ASP.NET Core 8 MVC** — server-rendered, mobile-friendly Bootstrap UI
- **SQLite + EF Core** — local order storage (no auth DB needed)
- **HttpClient** — typed client for `https://api.casestudy.enterbridge.com`
- **Session** — stores user display name (no login)

## Key decisions

- **SQLite** over SQL Server for zero-setup local dev
- **Category-colored placeholders** instead of images (API has no image URLs)
- **Quick Buy** interprets "order the same products again" from order history
- **Order status = Pending** — foundation for foreman review workflow (not built yet)
- **Analytics page stubbed** — per-product charts done first; cross-product dashboard deferred

## Project structure

```
EBCaseStudy/
├── Controllers/     # Home, Products, Orders, Analytics, Profile, Settings
├── Data/            # AppDbContext (SQLite)
├── Models/          # Order entities + API DTOs + view models
├── Services/        # ProductApiService, OrderService, UserSessionService
└── Views/           # Razor views
```

## Next steps (with more time)

- Foreman order review: approve/reject/adjust quantities
- Full analytics dashboard across all products
- Cache product/price data to reduce API calls
- Order cart (multi-item orders before submit)
