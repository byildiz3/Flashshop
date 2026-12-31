# ⚡ FlashShop
[![CI](https://github.com/byildiz3/Flashshop/actions/workflows/ci.yml/badge.svg)](https://github.com/byildiz3/Flashshop/actions/workflows/ci.yml)

A high-traffic e-commerce / flash-sale backend built to explore how **Redis**, **PostgreSQL** and a **Clean Architecture** .NET API behave under real concurrency, with every optimization **measured** using load tests.

> **Status:** Work in progress. Caching, cart, authentication, rate limiting, the flash sale and asynchronous messaging with RabbitMQ are complete and tested. Automated tests and SQL performance tuning are next.

---

## 📊 Measured results

All numbers come from [k6](https://k6.io/) load tests run locally (Windows 10, 8 GB RAM, Docker Desktop, Release build, no debugger). Scripts are in [`tests/load`](tests/load).

| Scenario | Before | After |
|---|---|---|
| Product list throughput (50 virtual users) | 1,109 RPS (no cache) | **3,515 RPS** (Redis cache-aside) |
| Product list throughput (two-level cache) | — | **5,058 RPS** (HybridCache: in-memory L1 + Redis L2) |
| 200 concurrent users | Uncached API failed under load | **4,927 RPS, 0 errors** (cached) |
| Cache stampede (concurrent misses on one key) | 190 database queries | **1 database query** |
| Cart race condition (10 concurrent "+1" requests) | Final quantity **1** (lost updates) | Final quantity **10** (atomic Lua script) |
| Redis eviction under `maxmemory` | Estimated ~17,500 surviving keys | **17,534** actual; version keys survived as designed |

---

## 🧱 Tech stack

- **Backend:** .NET 10, ASP.NET Core Web API, EF Core 10 (Npgsql), MediatR
- **Data:** PostgreSQL 17, Redis 8 (StackExchange.Redis, HybridCache)
- **Messaging:** RabbitMQ 4, MassTransit 8 (EF Core transactional outbox and inbox)
- **Frontend:** React + TypeScript (Vite)
- **Infrastructure:** Docker Compose, RedisInsight, RabbitMQ management UI
- **Testing:** k6 load tests

## 🏛️ Architecture

```mermaid
flowchart LR
    Web[React client] --> Api
    subgraph Backend
        Api[Api<br/>controllers, middleware] --> App[Application<br/>CQRS handlers, pipeline behaviors]
        App --> Domain[Domain<br/>entities, value objects, rules]
        App --> Contracts[Contracts<br/>message types]
        Infra[Infrastructure<br/>EF Core, Redis, MassTransit, JWT] --> App
    end
    Infra --> PG[(PostgreSQL)]
    Infra --> Redis[(Redis)]
    Infra --> MQ[(RabbitMQ)]
```

- **Clean Architecture:** Dependencies point inward. Interfaces are owned by the layer that needs them (Application), and implementations live in Infrastructure.
- **CQRS with MediatR:** One handler per use case. Cross-cutting concerns run as pipeline behaviors (caching, cache invalidation).
- **DDD where it pays off:** The catalog is intentionally simple. Users, carts, flash sales and orders use rich models, value objects (`CartQuantity`, `CartId`) and aggregates.
- **Result pattern:** Expected business outcomes (sold out, already bought) are returned as values instead of exceptions and mapped to proper HTTP status codes and ProblemDetails.

## ✨ Features

### Caching
- Cache-aside through a generic `CachingBehavior`: a query becomes cacheable by implementing `ICacheableQuery`
- Group invalidation with versioned keys (`INCR`), so all list pages are invalidated in one operation
- Two-level cache (HybridCache): in-memory L1 + Redis L2, built-in stampede protection, negative caching
- `volatile-lfu` eviction policy with a `maxmemory` limit, verified with a memory-filling test

### Cart
- Redis Hash per cart with sliding expiration
- Atomic "increment with limit" implemented as a Lua script (fixes a measured lost-update race)
- Guest cart → user cart merge on login (Lua, idempotent, does not block login if Redis fails)

### Authentication
- JWT access tokens (15 min) + opaque refresh tokens (7 days) stored in Redis
- Refresh token **rotation with reuse detection**: a reused (stolen) token revokes the whole session
- Only a SHA-256 hash of the refresh token is stored. Sessions expire automatically via TTL, so there is no token-table bloat

### Rate limiting
- Distributed fixed-window limiter in Redis (Lua `INCR` + `EXPIRE`), shared across all API instances
- Declarative `[RedisRateLimit]` attribute read by a middleware from endpoint metadata
- `429 Too Many Requests` with `Retry-After`
- **Fail-open** by design: the limiter is a protection layer, so a Redis outage does not block users

### Flash sale
- Redis acts as a gatekeeper: a single Lua script checks stock **and** the one-per-user rule atomically, so only winners reach the database
- Campaign details (start, end, price) are served from cache, so thousands of buyers never hit the database just to check whether the sale is open
- Database safety nets: a conditional `UPDATE ... WHERE SoldQuantity < TotalQuantity`, a check constraint and a unique `(FlashSaleId, UserId)` index. Verified by corrupting the Redis stock on purpose: no overselling
- Compensation: if writing the order fails, the ticket is returned to Redis (idempotent release). Failures always drift toward **underselling, never overselling**
- A retrying buyer gets their existing order (`200 OK`) instead of an error, using the natural key `(userId, saleId)`
- A reconciliation `BackgroundService` re-syncs Redis stock with the database every minute. A Redis distributed lock (`SET NX PX` + owner-checked release in Lua) keeps one instance per run, and the job is idempotent ("write the correct value", never "add the difference")

### Asynchronous messaging (RabbitMQ + MassTransit)
- The purchase flow publishes an `OrderPlaced` event. Invoicing and the confirmation email run in the background, so the buyer never waits for them
- **Transactional outbox:** the order, the sold-count update and the message are committed in one PostgreSQL transaction. Verified by stopping RabbitMQ during a purchase: the order succeeded, the message waited in the outbox and was delivered when RabbitMQ came back
- **Idempotent consumers, two layers:** MassTransit inbox (duplicate `MessageId`) + business unique indexes (one invoice per order, one confirmation email per order)
- **Retries and dead-lettering:** transient failures are retried (100 ms, 500 ms, 1 s). Messages that still fail move to `*_error` queues instead of being lost or looping. Verified with a fake email sender that fails on demand
- New subscribers can be added without touching the publisher: the email consumer was added with zero changes to the purchase code
- Message contracts live in a dependency-free `Contracts` project with a stable namespace, because MassTransit derives exchange names from it
- MassTransit is pinned to v8 (Apache 2.0); v9 moved to a commercial license

## 🚀 Running locally

**Prerequisites:** .NET 10 SDK, Docker Desktop, Node.js

```bash
# 1. Start PostgreSQL, Redis, RedisInsight and RabbitMQ
docker compose up -d

# 2. Set the JWT signing key (kept out of source control)
dotnet user-secrets set "Jwt:SecretKey" "<a random string of at least 32 characters>" --project src/FlashShop.Api

# 3. Run the API (migrations and seed data with 100,000 products are applied on startup in Development)
dotnet run --project src/FlashShop.Api

# 4. Run the web client
cd web
npm install
npm run dev
```

- API: `https://localhost:7021`
- Web: `http://localhost:5173`
- RedisInsight: `http://localhost:5540`
- RabbitMQ management: `http://localhost:15672`

MediatR requires a license key, provided through the `MEDIATR_LICENSE_KEY` environment variable.

> ⚠️ The database and RabbitMQ credentials in `docker-compose.yml` and `appsettings.json` are for **local development only**.

**Design note:** consumers currently run inside the API process to keep the local setup light. Moving them to a separate worker service only changes where `AddMassTransit` is registered.

## 🗺️ Roadmap

- [x] Caching (cache-aside, versioned invalidation, HybridCache, eviction)
- [x] Cart with atomic Lua operations
- [x] JWT + refresh token rotation
- [x] Distributed rate limiting
- [x] Flash sale with Redis gatekeeper, database safety nets, compensation and a reconciliation job
- [x] RabbitMQ + MassTransit: `OrderPlaced` event, outbox pattern, retries, DLQ, idempotent consumers
- [x] Unit and integration tests (TDD, Testcontainers)
- [ ] SQL performance tuning on millions of rows (composite / partial / covering indexes, keyset pagination)
- [ ] Containerized API and web client, GitHub Actions CI