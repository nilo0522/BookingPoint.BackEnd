# Environment & Deployment Guide

> Last updated: Phase 9 — Launch Readiness (March 2026)

---

## 1. Backend — Required Configuration

All values can be provided via `appsettings.json`, `appsettings.{Environment}.json`,
environment variables, or Docker `environment:` block.  
Environment variables use `__` as the section separator (e.g. `JwtSettings__Secret`).

### 1.1 Connection String (required)

| Key | Example | Notes |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | `Server=sqlserver,1433;Database=HotelBookingDb;User Id=sa;Password=…;TrustServerCertificate=True;` | SQL Server connection string. Use a managed identity or strong password in production. |

### 1.2 JWT Settings (required)

| Key | Example | Notes |
|---|---|---|
| `JwtSettings__Secret` | `HotelBookingSuperSecretKey…` | **Min 32 characters.** Use a cryptographically random string in production. |
| `JwtSettings__Issuer` | `HotelBooking.API` | Must match between API and token consumers. |
| `JwtSettings__Audience` | `HotelBooking.Client` | Must match between API and token consumers. |
| `JwtSettings__ExpirationInMinutes` | `30` | Token lifetime. 30 min recommended for production. |

### 1.3 Payment Gateway — iCORE (required for payments)

| Key | Example | Notes |
|---|---|---|
| `PAYMENT_ICORE_BASEURL` | `https://api.icore.ph` | iCORE gateway base URL. |
| `PAYMENT_ICORE_PASSWORD` | — | Service password provided by iCORE. |
| `PAYMENT_ICORE_SERVICEID` | — | Your merchant service ID. |
| `PAYMENT_ICORE_SECRET_KEY` | — | HMAC signing key for request/callback verification. **Keep secret.** |
| `PAYMENT_CALLBACK_URL` | `https://api.yourdomain.com/api/payment/callback` | Public URL the gateway will POST callback results to. |
| `PAYMENT_RETURN_URL` | `https://yourdomain.com/payment/success` | URL the customer is redirected to after payment. |

### 1.4 SMTP / Email (optional — emails silently skipped if unconfigured)

| Key | Example | Notes |
|---|---|---|
| `Smtp__Host` | `smtp.gmail.com` | SMTP server hostname. |
| `Smtp__Port` | `587` | SMTP port (usually 587 for TLS). |
| `Smtp__Username` | `reservations@yourdomain.com` | SMTP auth username. |
| `Smtp__Password` | — | SMTP auth password or app password. |
| `Smtp__FromEmail` | `reservations@maxandrea.com` | Sender email shown in notifications. |
| `Smtp__FromName` | `Maxandrea Hotel` | Sender display name. |

### 1.5 CORS / Allowed Origins (required)

| Key | Example | Notes |
|---|---|---|
| `AllowedOrigins__0` | `https://yourdomain.com` | Allowed frontend origin(s). Use array indexing for multiple. |
| `AllowedOrigins__1` | `https://www.yourdomain.com` | (optional) Additional origin. |

### 1.6 ASP.NET Core Runtime

| Key | Example | Notes |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` | Set to `Production` in production. `Development` enables Swagger, auto-migration, and data seeding. |
| `ASPNETCORE_URLS` | `http://+:8080` | Listening URL. Already set in Dockerfile. |

---

## 2. Frontend — Required Configuration

The Next.js frontend uses a single environment variable:

| Key | Example | Notes |
|---|---|---|
| `NEXT_PUBLIC_API_URL` | `https://api.yourdomain.com/api` | Backend API base URL. Defaults to `http://localhost:5160/api` if unset. |

Create a `.env.local` or `.env.production` file in the `frontend/` directory, or set via your hosting platform.

---

## 3. Docker Deployment

### Quick Start (Development)

```bash
cd backend
docker-compose up -d
```

This starts SQL Server + the API. The API will:
- Auto-apply EF Core migrations
- Seed admin user (`admin@maxandrea.com` / `Admin123!`)
- Seed sample room types & rooms
- Enable Swagger at `/swagger`

### Production Docker

For production, override the `docker-compose.yml` environment values:

```bash
docker-compose -f docker-compose.yml -f docker-compose.prod.yml up -d
```

Or pass environment variables directly:

```bash
docker run -d \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e "ConnectionStrings__DefaultConnection=Server=…" \
  -e "JwtSettings__Secret=YourProductionSecretKey32Chars!" \
  -e "JwtSettings__Issuer=HotelBooking.API" \
  -e "JwtSettings__Audience=HotelBooking.Client" \
  -e "JwtSettings__ExpirationInMinutes=30" \
  -e "PAYMENT_ICORE_BASEURL=https://api.icore.ph" \
  -e "PAYMENT_ICORE_PASSWORD=…" \
  -e "PAYMENT_ICORE_SERVICEID=…" \
  -e "PAYMENT_ICORE_SECRET_KEY=…" \
  -e "PAYMENT_CALLBACK_URL=https://api.yourdomain.com/api/payment/callback" \
  -e "PAYMENT_RETURN_URL=https://yourdomain.com/payment/success" \
  -e "AllowedOrigins__0=https://yourdomain.com" \
  -p 8080:8080 \
  hotelbooking-api
```

---

## 4. Production Checklist

- [ ] **Database**: SQL Server accessible, connection string set, firewall rules in place
- [ ] **Migrations**: Run `dotnet ef database update` or let the app auto-migrate on first start (dev only)
- [ ] **JWT Secret**: Use a unique, random 32+ character string — **never reuse the dev secret**
- [ ] **HTTPS**: Terminate TLS at reverse proxy (nginx / Azure App Gateway / Cloudflare)
- [ ] **CORS**: Set `AllowedOrigins` to your exact production frontend domain(s)
- [ ] **Payment Gateway**: All `PAYMENT_ICORE_*` variables set, callback URL publicly reachable
- [ ] **SMTP**: Configure if email notifications are needed, otherwise they silently no-op
- [ ] **Logging**: Serilog writes to `logs/` directory — ensure the directory is writable and log rotation is in place (30-day retention configured)
- [ ] **Environment**: `ASPNETCORE_ENVIRONMENT=Production` — disables Swagger, auto-migration, and data seeding
- [ ] **Frontend**: Set `NEXT_PUBLIC_API_URL` to the production backend URL

---

## 5. Serilog Logging

Production logging is configured in `appsettings.json`:

- **Console sink**: Always active
- **File sink**: Writes to `logs/hotel-booking-{date}.log`, rolling daily, 30-day retention
- **Default level**: `Information` (override `Microsoft.*` and `System.*` to `Warning`)

To increase verbosity for debugging, set in your environment:

```
Serilog__MinimumLevel__Default=Debug
```

---

## 6. Architecture Notes

| Layer | Technology |
|---|---|
| API | ASP.NET Core 8, MediatR 12 (CQRS), FluentValidation 11 |
| Auth | ASP.NET Identity + JWT Bearer tokens |
| Database | SQL Server via EF Core 8 |
| Logging | Serilog (Console + File sinks) |
| Frontend | Next.js 16 (App Router), TypeScript, Tailwind CSS 4, Zustand 5 |
| Payments | iCORE payment gateway (HMAC-signed callbacks) |
