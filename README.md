# ⚡ FlashShop

[![CI](https://github.com/byildiz3/Flashshop/actions/workflows/ci.yml/badge.svg)](https://github.com/byildiz3/Flashshop/actions/workflows/ci.yml)

A high-traffic e-commerce / flash-sale backend built to explore how **Redis**, **PostgreSQL** and **RabbitMQ** behave under real concurrency in a **Clean Architecture** .NET 10 API, with every optimization **measured** and every important decision **documented**.

**Try it in one command:** `docker compose --profile app up -d --build` → open http://localhost:8080/swagger ([details](#-running-locally))

---

## 📊 Measured results

Numbers come from [k6](https://k6.io/) load tests and controlled experiments run locally (Windows 10, 8 GB RAM, Docker Desktop, Release build, no debugger). Load test scripts are in [`tests/load`](tests/load).

| Scenario | Before | After |
|---|---|---|
| Product list throughput (50 virtual users) | 1,109 RPS (no cache) | **3,515 RPS** (Redis cache-aside) |
| Product list throughput (two-level cache) | — | **5,058 RPS** (HybridCache: in-memory L1 + Redis L2) |
| 200 concurrent users | Uncached API failed under load | **4,927 RPS, 0 errors** (cached) |
| Cache stampede (concurrent misses on one key) | 190 database queries | **1 database query** |
| Cart race condition (10 concurrent "+1" requests) | Final quantity **1** (lost updates) | Final quantity **10** (atomic Lua script) |
| Redis eviction under `maxmemory` | Estimated ~17,500 surviving keys | **17,534** actual; version keys survived as designed |
| Flash sale with corrupted Redis stock | Risk of overselling | **No overselling**: database safety nets rejected every extra order |
| Consumer throughput (100 messages × 1 s of work) | 109 s (concurrency 1) | **4.7 s** (concurrency 50, prefetch 60) |

---

## 🧱 Tech stack

- **Backend:** .NET 10, ASP.NET Core Web API, EF Core 10 (Npgsql), MediatR, FluentValidation
- **Data:** PostgreSQL 17, Redis 8 (StackExchange.Redis, HybridCache)
- **Messaging:** RabbitMQ 4 (quorum queues), MassTransit 8 (EF Core transactional outbox and inbox)
- **Observability:** Serilog + Seq (structured logs), OpenTelemetry + Jaeger (distributed tracing), health checks
- **API docs:** OpenAPI (built into .NET), Swagger UI, Scalar
- **Testing:** xUnit v3, Shouldly, k6 load tests
- **Infrastructure:** Docker (multi-stage, non-root image), Docker Compose, GitHub Actions CI
- **Frontend:** React + TypeScript (Vite)

## 🏛️ Architecture

```mermaid
flowchart LR
    Web[React client] --> Api
    subgraph Backend
        Api[Api<br/>controllers, middleware,<br/>exception handlers] --> App[Application<br/>CQRS handlers, pipeline behaviors]
        App --> Domain[Domain<br/>entities, value objects, rules]
        App --> Contracts[Contracts<br/>message types]
        Infra[Infrastructure<br/>EF Core, Redis, MassTransit, JWT] --> App
    end
    Infra --> PG[(PostgreSQL)]
    Infra --> Redis[(Redis)]
    Infra --> MQ[(RabbitMQ)]
    Api -. logs .-> Seq[(Seq)]
    Api -. traces .-> Jaeger[(Jaeger)]
```

- **Clean Architecture:** Dependencies point inward. Interfaces are owned by the layer that needs them (Application), and implementations live in Infrastructure.
- **CQRS with MediatR:** One handler per use case. Cross-cutting concerns run as pipeline behaviors (validation, caching, cache invalidation).
- **DDD where it pays off:** The catalog is intentionally simple. Users, carts, flash sales and orders use rich models, value objects (`CartQuantity`, `CartId`) and aggregates.
- **Result pattern:** Expected business outcomes (sold out, not found) are returned as values with an HTTP-agnostic error type, and the API maps them to status codes in one place.

Important design decisions are recorded as [Architecture Decision Records](#-architecture-decision-records).

## ✨ Features

### Flash sale
- Redis acts as a gatekeeper: a single Lua script checks stock **and** the one-per-user rule atomically, so only winners reach the database
- Campaign details are served from cache, so thousands of buyers never hit the database just to check whether the sale is open
- Database safety nets: a conditional `UPDATE ... WHERE SoldQuantity < TotalQuantity`, a check constraint and a unique `(FlashSaleId, UserId)` index. Verified by corrupting the Redis stock on purpose: no overselling
- Compensation: if writing the order fails, the ticket is returned to Redis (idempotent release). Failures always drift toward **underselling, never overselling**
- A retrying buyer gets their existing order (`200 OK`) instead of an error, using the natural key `(userId, saleId)`
- A reconciliation `BackgroundService` re-syncs Redis stock with the database every minute. A Redis distributed lock (`SET NX PX` + owner-checked release in Lua) keeps one instance per run, and the job is idempotent ("write the correct value", never "add the difference")

### Asynchronous messaging (RabbitMQ + MassTransit)
- The purchase flow publishes an `OrderPlaced` event. Invoicing and the confirmation email run in the background, so the buyer never waits for them
- **Transactional outbox:** the order, the sold-count update and the message are committed in one PostgreSQL transaction. Verified by stopping RabbitMQ during a purchase: the order succeeded and the message was delivered when RabbitMQ came back
- **Idempotent consumers, two layers:** MassTransit inbox (duplicate `MessageId`) + business unique indexes (one invoice per order, one confirmation email per order)
- **Retries and dead-lettering:** transient failures are retried (100 ms, 500 ms, 1 s); messages that still fail move to `*_error` queues. Business and validation errors are not retried
- **Quorum queues** for durable, replicated queues (classic mirrored queues were removed in RabbitMQ 4)
- Consumer concurrency and prefetch were tuned with measured experiments (see results above)
- Message contracts live in a dependency-free `Contracts` project with a stable namespace, because MassTransit derives exchange names from it

### Error handling and validation
- Every error is returned as **RFC 9457 ProblemDetails** (`application/problem+json`) with an `instance` and a `traceId` that matches the logs
- An `IExceptionHandler` chain: validation errors → `400` with field-level `errors`, domain rule violations → `400`, everything else → `500` without leaking exception details
- **FluentValidation** runs in a MediatR pipeline behavior, so every command is validated before its handler, whether it comes from HTTP or from a message consumer
- Result errors carry an HTTP-agnostic `ErrorType` (`NotFound`, `Conflict`, `BusinessRule`, `Unavailable`) and a stable machine-readable `errorCode` for clients

### Observability
- **Structured logging** with Serilog: message templates, enrichers (machine, environment, application), one summary line per request, logs shipped to **Seq**
- **Distributed tracing** with OpenTelemetry: ASP.NET Core, Npgsql, Redis and MassTransit spans plus a custom business span for ticket reservation, exported to **Jaeger**
- The trace context flows through the outbox and RabbitMQ, so one `traceId` shows the purchase request **and** the invoice and email consumers
- **Health checks:** `/health/live` (no dependencies) and `/health/ready` (PostgreSQL, Redis, RabbitMQ and a custom outbox-backlog check). Redis and RabbitMQ report `Degraded` instead of `Unhealthy` because the system keeps taking orders without them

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
- Only a SHA-256 hash of the refresh token is stored. Sessions expire automatically via TTL

### Rate limiting
- Distributed fixed-window limiter in Redis (Lua `INCR` + `EXPIRE`), shared across all API instances
- Declarative `[RedisRateLimit]` attribute read by a middleware from endpoint metadata
- `429 Too Many Requests` with `Retry-After`
- **Fail-open** by design: the limiter is a protection layer, so a Redis outage does not block users

## 🚀 Running locally

### Option 1: Everything in Docker (recommended for a quick look)

**Prerequisites:** Docker Desktop

```bash
# 1. Create your local settings file and set JWT_SECRET (any random string of at least 32 characters)
cp .env.example .env

# 2. Build the API image and start the whole system
docker compose --profile app up -d --build
```

| What | URL |
|---|---|
| API (Swagger UI) | http://localhost:8080/swagger |
| API (Scalar) | http://localhost:8080/scalar |
| Readiness check | http://localhost:8080/health/ready |
| Seq (logs) | http://localhost:5341 |
| Jaeger (traces) | http://localhost:16686 |
| RabbitMQ management | http://localhost:15672 |
| RedisInsight | http://localhost:5540 |

**Quick tour:** register and log in through Swagger, click **Authorize** and paste the access token, create a flash sale, buy from it, then find the purchase in Jaeger and its logs in Seq using the `traceId`.

### Option 2: API from your IDE (for development)

**Prerequisites:** .NET 10 SDK, Docker Desktop, Node.js

```bash
# 1. Start only the dependencies (the API container is behind the "app" profile)
docker compose up -d

# 2. Set the JWT signing key (kept out of source control)
dotnet user-secrets set "Jwt:SecretKey" "<a random string of at least 32 characters>" --project src/FlashShop.Api

# 3. Run the API (migrations and seed data are applied on startup in Development)
dotnet run --project src/FlashShop.Api

# 4. Run the web client
cd web
npm install
npm run dev
```

- API: `https://localhost:7021` (Swagger UI at `/swagger`)
- Web: `http://localhost:5173`

MediatR requires a license key, provided through the `MEDIATR_LICENSE_KEY` environment variable. Without it the app still runs and logs a license warning.

> ⚠️ The database, RabbitMQ and Seq settings in `docker-compose.yml` and `appsettings*.json` are for **local development only**. The Docker setup runs in the `Development` environment so that API docs are available; production would use `Production`, managed secrets and migration bundles instead of migrating on startup.

## 🧪 Testing and CI

- **Domain unit tests** (xUnit v3 + Shouldly): business rules and boundary values, e.g. the flash sale time window
- **Load tests** (k6): scripts in [`tests/load`](tests/load)
- **GitHub Actions** runs on every push to `main` and every pull request: restore, build, unit tests (results uploaded as an artifact) and a Docker image build with layer caching

## 📝 Architecture Decision Records

| # | Decision |
|---|---|
| [0001](docs/adr/0001-redis-gatekeeper-for-flash-sales.md) | Redis Lua gatekeeper for flash sales, with database safety nets |
| [0002](docs/adr/0002-transactional-outbox.md) | Transactional outbox instead of publishing directly to RabbitMQ |
| [0003](docs/adr/0003-pin-masstransit-v8.md) | Pin MassTransit to v8 |
| [0004](docs/adr/0004-result-pattern-and-problem-details.md) | Result pattern with HTTP-agnostic error types, ProblemDetails for every error |
| [0005](docs/adr/0005-refresh-tokens-in-redis.md) | Opaque refresh tokens in Redis with rotation and reuse detection |
| [0006](docs/adr/0006-fail-open-rate-limiting.md) | Fail-open distributed rate limiting |
| [0007](docs/adr/0007-quorum-queues.md) | Quorum queues for durable messaging |
| [0008](docs/adr/0008-health-check-criticality.md) | Liveness without dependencies, readiness with weighted dependencies |

## 🗺️ Roadmap

- [x] Caching (cache-aside, versioned invalidation, HybridCache, eviction)
- [x] Cart with atomic Lua operations
- [x] JWT + refresh token rotation
- [x] Distributed rate limiting
- [x] Flash sale with Redis gatekeeper, database safety nets, compensation and a reconciliation job
- [x] RabbitMQ + MassTransit: outbox, retries, dead-lettering, idempotent consumers, quorum queues
- [x] Validation, exception handling and ProblemDetails
- [x] Observability: structured logging, distributed tracing, health checks
- [x] Domain unit tests
- [x] Containerized API, GitHub Actions CI
- [ ] Integration tests with Testcontainers (including a concurrent-buyers test)
- [ ] Saga for order workflows, API gateway (YARP)
- [ ] Kafka for event streaming
- [ ] SQL performance tuning on millions of rows (composite / partial / covering indexes, keyset pagination)
- [ ] OpenTelemetry metrics, Kubernetes deployment

**Design note:** consumers currently run inside the API process to keep the local setup light. Moving them to a separate worker service only changes where `AddMassTransit` is registered.