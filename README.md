# 🌟 Tomouh (طموح) | Academic Scholarships Platform

> A modern, event-driven microservices platform built to simplify exploring, applying for, and managing academic scholarships.

---

## 📖 Project Overview

**Tomouh (طموح)** — Arabic for *"Ambition"* — is a personal project that showcases a production-grade, scalable microservice architecture combined with **Polyglot Persistence** (multi-database strategy) and modern security standards.

The platform connects students with funding organizations, enabling them to discover scholarships, verify eligibility, track applications, and engage in community discussions — all while being observed by an AI-assisted moderation layer.

### Highlights

- **SSO with Asymmetric Key Encryption** — Auth service signs JWTs with a rotating private key (ES256); downstream services verify asynchronously with the matching public key.
- **Distributed Messaging** — RabbitMQ enables reliable, decoupled communication between services.
- **AI-Assisted Content Moderation** — Automated safety checks for community content.
- **Cost-Optimized Hybrid Cloud Deployment** — Azure + free-tier container platforms keep operating costs near zero.

---

## 🏗️ Architectural Highlights

| Capability | Approach |
|---|---|
| **Microservices Architecture** | Fully decoupled domain services with independent data stores and lifecycles. |
| **Polyglot Persistence** | MS SQL Server for relational/transactional data; MongoDB for high-throughput, flexible-schema data. |
| **Asymmetric Security** | The Auth service issues JWT access tokens signed via an **ECDsa ECCurve.NamedCurves.nistP256 private key**. Every downstream service validates them using only the **public key** — no shared secrets, no network calls on each request. |
| **Event-Driven Communication** | Services communicate asynchronously via **RabbitMQ** topics/queues, improving resilience and scalability. |
| **Hybrid Cloud Deployment** | Cost-optimized setup blending Azure free tier with free-tier container platforms for long-running services. |

---

## 🖥️ System Architecture Diagram

```
                                ┌──────────────────────────────┐
                                │        React Frontend        │
                                └──────────────┬───────────────┘
                                               │ HTTPS
                                ┌──────────────▼───────────────┐
                                │         API Gateway          │
                                │   (Routing / AuthN / AuthZ)  │
                                └──────────────┬───────────────┘
                                               │
        ┌──────────────┬──────────────┬────────┴─────────────┬──────────────┐
        │              │              │                      │
┌───────▼──────┐ ┌─────▼──────────┐ ┌─▼─────────────┐ ┌──────▼────────┐
│ Auth Service │ │Scholarship &   │ │  Custom       │ │ Comments &    │
│ (SSO)        │ │Eligibility     │ │  Notebook     │ │ Community     │
│              │ │Service         │ │  Service      │ │ Service       │
└──────────────┘ └────────────────┘ └───────────────┘ └───────────────┘

  All services communicate asynchronously through RabbitMQ (event bus).
```

---

## 🧩 Services Breakdown

### Auth Service
- **SSO & Identity Management** — registration, login, refresh-token rotation, email/password reset, and role-based profiles.
- **Asymmetric JWT (ES256)** — signs tokens with a rotating private key; publishes the public key for downstream verification.
- **Database:** MongoDB.

### Scholarship & Eligibility Service
- **Core domain** — lists scholarships and evaluates applicant eligibility criteria.
- **Database:** MS SQL Server (relational, transactional integrity).

### Funding Organizations Service
- **Partner profiles** — manages organizations that sponsor scholarships.
- **Database:** Relational DB (MS SQL Server).

### Custom Notebook Service
- **User tracking & notes** — personalized scholarship shortlists, notes, and application progress.
- **Database:** MongoDB (flexible, high-throughput).

### Comments & Community Service
- **Q&A & discussions** — community interaction around scholarships.
- **AI Moderation Integration** — automatic content screening before publishing.
- **Database:** MongoDB.

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Backend | .NET 10 / C# |
| Architecture | DDD, CQRS, Clean Architecture |
| Frontend | React.js |
| Databases | MS SQL Server, MongoDB |
| Message Broker | RabbitMQ |
| Testing | xUnit, Moq, FluentAssertions, Selenium / Playwright |
| DevOps | Azure, Docker, GitHub Actions CI/CD |

---

## 🚀 Deployment & Testing Strategy

### Resource Optimization

- **Azure Free Tier** — hosts core services with zero monthly cost.
- **Render / Railway** — free-tier container hosting for supporting services.
- **MongoDB Atlas** — free-tier managed NoSQL clusters.
- **Hybrid placement** — workloads are split across providers based on cost, latency, and reliability needs.

### Automated CI/CD

- **GitHub Actions** pipelines run on every push:
  - **Unit Testing** — fast feedback for domain and application layers (xUnit + Moq + FluentAssertions).
  - **End-to-End (E2E) Testing** — Playwright / Selenium against the running frontend + backend stack.
  - **Docker Builds** — containerized artifacts ready for deployment.

---

## 🔐 JWT Key Rotation & Distributed Validation

The Auth service owns a rotating **ECDSA P-256** key pair and is the only party that ever sees a
private key. Tokens are signed with `ES256` and carry the key identifier (`kid`) in their header, so
any service can validate them without a network call on the hot path.

### Key rotation (every 14 days)

A hosted worker (`JwtKeyRotationBackgroundService`) checks hourly and takes a Redis lock
(`auth:jwt-keys:rotation-lock`, 60 s TTL, released with a Lua compare-and-delete) so a single replica
rotates at a time. When the active key enters its grace period the worker deactivates it, generates a
new key pair (`kid-yyyy-MM-dd`, suffixed on collision), persists it to `Auth.JwtKeys`, publishes it to
the caches, and appends a `JwtKeyRotatedIntegrationEvent` to the outbox (`Auth.NotificationLogs`).

```mermaid
sequenceDiagram
    participant S as Rotation worker
    participant R as Redis
    participant M as Mongo
    S->>R: AcquireLockAsync(auth:jwt-keys:rotation-lock, 60s)
    S->>R: read active kid / private key
    alt no longer fresh
        S->>M: deactivate old key
        S->>M: insert new key (ES256, 14d lifetime)
        S->>R: publish public-key:{kid}, active-private-key, active-kid
        S->>M: JwtKeyRotatedIntegrationEvent -> outbox
    end
    S->>R: release lock (Lua)
```

### Redis key layout

| Key | Value | Purpose |
| --- | --- | --- |
| `auth:jwt:active-kid` | `kid` | The key currently used for signing. |
| `auth:jwt:active-private-key` | PKCS#8 PEM | Active private key, shared by all Auth replicas. |
| `auth:jwt:public-key:{kid}` | SPKI PEM | Public key per identifier, kept after deactivation so old tokens still validate. |
| `auth:jwt-keys:rotation-lock` | lock token | One rotation at a time across replicas. |

### Lookup hierarchy

- **Signing (Auth):** process heap → Redis → MongoDB, with write-through to the two cache tiers.
- **Validation (every service):** the singleton `IJwtKeyStore` first (zero I/O), then the service's
  own `IJwtKeyResolver` as a fallback — Redis + MongoDB inside the Auth service, an HTTP call to the
  Auth public key endpoint everywhere else — with the answer promoted into the store for next time.
  A `JwtKeyRotatedIntegrationEvent` consumer keeps the store warm proactively.

### Public key endpoints (`Tomouh.Auth.Api`, anonymous)

| Method | Route | Returns |
| --- | --- | --- |
| `GET` | `api/auth/public-key` | The active `kid` + public key. |
| `GET` | `api/auth/keys` | Every key that may still validate a signature. |
| `GET` | `api/auth/keys/{keyId}` | One `kid`, or `404`. |

### Reference consumer — `Tomouh.Demo.Api`

`services/Demo/Tomouh.Demo.Api` is a runnable example: it registers `HttpJwtKeyResolver`
(Auth fallback), a MediatR `JwtKeyRotatedEventHandler` that fills `IJwtKeyStore`, the shared JWT
authentication and current-user providers, and exposes `GET /api/v1/me` behind `[Authorize]`.

```bash
dotnet run --project backend/services/Demo/Tomouh.Demo.Api
curl -H "Authorization: Bearer <token>" https://localhost:7201/api/v1/me
```

Set `AuthService:BaseUrl` to the Auth service address, and make sure `Issuer`/`Audience` in
`AuthenticationSettings:JwtSettings` match the Auth service values. Full details, including the event
contract and the outbox, are in
[`backend/services/Auth/JWT_KEY_ROTATION_FLOW.md`](backend/services/Auth/JWT_KEY_ROTATION_FLOW.md).

---

## ✍️ Author

Built by **Ahmed Zain** as a backend architecture showcase project — demonstrating distributed systems, event-driven design, and modern security practices in a real-world domain.