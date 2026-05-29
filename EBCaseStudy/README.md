# EnterBridge Procurement Case Study

ASP.NET Core 8 web app for browsing products/pricing from the EnterBridge API and managing local procurement orders.

## How to run locally

**Dependencies**
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Internet access (reads product/pricing data from `https://api.casestudy.enterbridge.com`)
- No database install required — SQLite file is created automatically on first run

**Commands**

```bash
git clone https://github.com/JamesSerritslev/EBCaseStudy.git
cd EBCaseStudy
dotnet run
```

If HTTPS cert warnings appear (optional):

```bash
dotnet dev-certs https --trust
```

**URL:** [http://localhost:5068](http://localhost:5068) (default from `launchSettings.json`; the terminal also prints the active URL)

> **Note:** Stop any running instance before rebuilding (`Ctrl+C`). If build fails with a file-lock error: `Get-Process -Name "EBCaseStudy" -ErrorAction SilentlyContinue | Stop-Process -Force`

---

## Key decisions

### Architecture
- **ASP.NET Core 8 MVC** — server-rendered Razor views with Bootstrap for a mobile-friendly UI (tablets + desktop)
- **Typed HttpClient (`ProductApiService`)** — fetches live product/pricing data from the EnterBridge API; external data is not stored locally
- **Session-based cart + SQLite orders** — pending items live in session (`CartService`); completed orders persist in `ebcasestudy.db` via EF Core
- **No authentication** — users are tracked by display name only (Settings page), per case study requirements

### Data model
- **API DTOs** (`ProductDto`, `PriceDto`) — mirror the external REST API response shapes
- **`Order` / `OrderLineItem`** — local entities that snapshot product name, SKU, quantity, unit of measure, and **price at time of order** so history stays accurate even when API prices change weekly
- **`OrderStatus`** (`Pending`, `Approved`, `Rejected`) — included for future foreman review; only `Pending` is used today

### Built vs. skipped

| Area | Built | Skipped / deferred |
|------|-------|--------------------|
| Product catalog & pricing | Home page with filters, product detail, current price from API | Product image URLs (API has none — category-colored placeholders used) |
| Orders | Cart flow: Add to Order → Order Summary → Place Order; order history; Re-Order from past orders | Multi-user auth, role-based access |
| Price movement | Per-product price history chart (Chart.js) | Cross-product analytics dashboard (page is a stub) |
| Recurring orders | Quick Add on home cards — quantity updates only after two consecutive orders with the same qty | Scheduled/auto-reorder |
| Foreman review | `Pending` status on orders | Approve/reject/adjust workflow |
| Other | Profile, Settings (user name), clickable add-to-cart success messages | Automated tests, deployment, API response caching |

---

## Project structure

```
EBCaseStudy/
├── Controllers/     # Home, Products, Orders, OrderSummary, Analytics, Profile, Settings
├── Data/            # AppDbContext (SQLite)
├── Models/          # Order entities, API DTOs, view models
├── Services/        # ProductApiService, OrderService, CartService, UserSessionService
└── Views/           # Razor views
```

## Next steps (with more time)

- Foreman order review: approve, reject, or adjust quantities before orders go out
- Full analytics dashboard across all products/categories
- Cache product/price data to reduce API calls (407 products, ~70k price records)
- Stronger error handling for API rate limits (300 req/min)
