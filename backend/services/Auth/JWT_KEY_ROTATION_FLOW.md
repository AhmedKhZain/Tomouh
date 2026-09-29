# JWT Key Rotation Flow — Architecture & Implementation

> **Scope:** `services/Auth` (the identity service), the shared libraries it depends on, and the
> reference consumer `services/Demo/Tomouh.Demo.Api`.
>
> This document describes the implemented flow: who creates and rotates keys, the signing key
> lookup hierarchy, how a consuming service validates tokens without ever reading the Auth
> database, and the not-yet-connected outbox dispatcher.

---

## 1. Overview & Architecture

### 1.1 Ownership model

There are exactly two responsibilities, and they live in different places:

| Responsibility | Owner | Rule |
| --- | --- | --- |
| **Create / rotate keys** | `Tomouh.Auth.Infrastructure` | Only Auth knows how to generate a key pair, persist it and activate it. |
| **Consume public keys** | `Tomouh.Shared.Infrastructure` | Every service (including Auth itself) validates tokens through shared infrastructure. |

Consumers obtain a public key from one of two places:

1. the shared Redis cache written by Auth, or
2. the Auth HTTP API (`GET /api/auth/keys/{kid}`) as a fallback.

**A consumer must never query MongoDB directly.** The Auth service is the single point of trust
for public key material; the database is an Auth implementation detail.

### 1.2 High-level flow

1. `JwtKeyRotationBackgroundService` only owns the timer. It calls `JwtKeyRotationService`.
2. `JwtKeyRotationService` takes a **Redis distributed lock**, decides whether a rotation is due,
   deactivates the previous key, creates and persists a new ECDSA P-256 key pair, publishes it to
   the process heap and Redis, and appends a `JwtKeyRotatedIntegrationEvent` to the outbox.
3. Token **signing** (`JwtGenerator`) reads the active private key through
   `IJwtSigningKeyProvider`: process heap → Redis → MongoDB.
4. Token **validation** in every service goes through the shared `JwtSignatureKeyResolver`:
   the process-local `IJwtKeyStore` answers without I/O, and an **unknown** `kid` triggers the
   service's `IJwtKeyResolver`.
5. For a consuming service that resolver is the shared `JwtKeyConsumer`:
   Redis → first-use lock → Auth HTTP → write back to Redis. Auth uses its own
   `AuthJwtKeyResolver`, which never leaves the memory → Redis → MongoDB hierarchy.

### 1.3 Lookup hierarchies

```
Auth — creating / signing
┌──────────────────────────┐   miss   ┌──────────────────────────┐   miss   ┌──────────────────────────┐
│ JwtSigningKeyCache       │ ───────▶ │ AuthJwtActiveKeyCache    │ ───────▶ │ IJwtKeyRepository        │
│ (process heap)           │          │ Redis, ICacheService     │          │ Mongo Auth.JwtKeys       │
└──────────────────────────┘          └──────────────────────────┘          └──────────────────────────┘
             ▲                                    ▲
             └──────────── write-through ─────────┘

Consumers — validating
┌──────────────────────────┐   miss   ┌──────────────────────────┐
│ IJwtKeyStore             │ ───────▶ │ IJwtKeyResolver          │
│ (process heap, no I/O)   │          │ JwtKeyConsumer:          │
└──────────────────────────┘          │   Redis → first-use lock │
             ▲                        │   → Auth HTTP → Redis    │
             └── promoted locally ────└──────────────────────────┘
```

### 1.4 Participating projects

| Project | Responsibility |
| --- | --- |
| `Tomouh.Auth.Domain` | `JwtKey` aggregate (key material, lifecycle, rotation event), `JwtAlgorithms`. |
| `Tomouh.Auth.Application` | Ports `IJwtSigningKeyProvider`, `IJwtPublicKeyProvider`, `IJwtKeyRepository`; read model `JwtKeyMaterial`. |
| `Tomouh.Auth.Infrastructure` | Rotation service + timer, cache tiers, Mongo persistence, `AuthJwtKeyResolver`, JwtBearer wiring. |
| `Tomouh.Auth.Api` | `KeysController` public key endpoints, startup Mongo initialization. |
| `Tomouh.Shared.Contracts` | `JwtKeyRotatedIntegrationEvent` (cross-service contract). |
| `Tomouh.Shared.Kernel` | `ICacheService` (Redis abstraction), `IUnitOfWork`, `INotificationLogRepository`, `EventOutbox`. |
| `Tomouh.Shared.Infrastructure` | `IJwtKeyStore`, `IJwtKeyResolver`, `JwtSignatureKeyResolver`, shared key consumption stack. |
| `Tomouh.Demo.Api` | Reference consumer: calls `AddSharedJwtKeyConsumption`, exposes protected `/api/v1/me`. |

### 1.5 Key classes & namespaces

| Class | Namespace | Role |
| --- | --- | --- |
| `JwtKeyRotationBackgroundService` | `Tomouh.Auth.Infrastructure.Identity` | Timer-only hosted worker. |
| `JwtKeyRotationService` | `Tomouh.Auth.Infrastructure.Identity` | Lock, rotation decision, persistence, cache publish, outbox write. |
| `JwtSigningKeyCache` | `Tomouh.Auth.Infrastructure.Identity` | Tier 1 of the signing hierarchy (process heap). |
| `AuthJwtActiveKeyCache` | `Tomouh.Auth.Infrastructure.Identity` | Tier 2: reads/writes the Redis records through `ICacheService`. |
| `JwtActiveKeyRecord` | `Tomouh.Auth.Infrastructure.Identity` | The single Redis record holding the active key. |
| `JwtSigningKeyProvider` | `Tomouh.Auth.Infrastructure.Identity` | Implements `IJwtSigningKeyProvider`: memory → Redis → Mongo. |
| `JwtPublicKeyProvider` | `Tomouh.Auth.Infrastructure.Identity` | Implements `IJwtPublicKeyProvider`; never returns private material. |
| `AuthJwtKeyResolver` | `Tomouh.Auth.Infrastructure.Identity` | Auth's own `IJwtKeyResolver`, delegating to `IJwtPublicKeyProvider`. |
| `JwtGenerator` *(file `JwtTokenGenerator.cs`)* | `Tomouh.Auth.Infrastructure.Identity` | Signs JWTs with `ES256` and stamps `kid`. |
| `JwtKey` | `Tomouh.Auth.Domain.Entities` | Aggregate root holding the key pair, `kid`, timestamps and active flag. |
| `IJwtSigningKeyProvider` | `Tomouh.Auth.Application.Interfaces` | The only Auth contract exposing private key material. |
| `IJwtPublicKeyProvider` | `Tomouh.Auth.Application.Interfaces` | Public-key read port used by `KeysController` and `AuthJwtKeyResolver`. |
| `JwtKeyCacheKeys` | `Tomouh.Shared.Infrastructure.Features.Identity` | Shared Redis key naming contract. |
| `JwtPublicKeyCache` | `Tomouh.Shared.Infrastructure.Features.Identity` | Best-effort Redis accessor for public keys. |
| `IJwtKeyRemoteSource` | `Tomouh.Shared.Infrastructure.Features.Identity` | Abstraction over "fetch a public key from Auth". |
| `AuthHttpJwtKeySource` | `Tomouh.Shared.Infrastructure.Features.Identity` | HTTP implementation of the remote source. |
| `JwtKeyConsumer` | `Tomouh.Shared.Infrastructure.Features.Identity` | Shared `IJwtKeyResolver`: Redis → lock → Auth → cache. |
| `JwtKeyRotatedIntegrationEventHandler` | `Tomouh.Shared.Infrastructure.Features.Identity` | Pushes a rotated public key into the local store and Redis. |
| `SharedJwtKeyConsumptionExtensions` | `Tomouh.Shared.Infrastructure.Features.Identity` | `AddSharedJwtKeyConsumption` registration entry point. |
| `IJwtKeyStore` / `JwtKeyStore` | `Tomouh.Shared.Infrastructure.Features.Identity` | Process-local, thread-safe validation key cache. |
| `JwtSignatureKeyResolver` | `Tomouh.Shared.Infrastructure.Features.Identity` | Store-first, resolver-fallback key resolution used by JwtBearer. |
| `EcdsaSecurityKeyFactory` | `Tomouh.Shared.Infrastructure.Features.Identity` | PEM → `ECDsaSecurityKey` conversion. |
| `JwtKeyRepository` | `Tomouh.Auth.Infrastructure.Persistence.Repositories` | Mongo access for keys. |
| `RedisCacheStrategy` | `Tomouh.Shared.Infrastructure.Features.Cache` | Redis read/write plus the `SETNX` + Lua lock. |
| `EventOutbox` | `Tomouh.Shared.Kernel.Outbox` | Outbox row wrapping `JwtKeyRotatedIntegrationEvent`. |

---

## 2. Key Generation & Cryptographic Algorithm

### 2.1 Algorithm

- **Asymmetric scheme:** ECDSA over **NIST P-256** (`ECCurve.NamedCurves.nistP256`).
- **Creation:** `JwtKey.Create` instantiates `ECDsa.Create(ECCurve.NamedCurves.nistP256)`.
- **Encoding:**
  - Private key → **PKCS#8** PEM (`ExportPkcs8PrivateKeyPem()`).
  - Public key → **SPKI** PEM (`ExportSubjectPublicKeyInfoPem()`).
- **Signing:** `SecurityAlgorithms.EcdsaSha256` (`ES256`) through
  `EcdsaSecurityKeyFactory.CreateSigningKey`.
- **Validation:** the public PEM is imported through `EcdsaSecurityKeyFactory.CreateValidationKey`
  and wrapped in an `ECDsaSecurityKey`.
- **Algorithm name:** `JwtAlgorithms.EcdsaSha256` (`"ES256"`), published inside
  `JwtKeyRotatedIntegrationEvent.Algorithm`.

### 2.2 Key ID (KID) scheme

`JwtKeyRotationService.GenerateUniqueKeyIdAsync`:

```
candidate = "kid-" + DateTime.UtcNow.ToString("yyyy-MM-dd")   // e.g. kid-2026-12-01
if candidate already exists in Mongo  ->  candidate + "-" + Guid.NewGuid().ToString("N")[..6]
```

The `kid` is embedded in the JWT header and is the lookup key for every cache entry
(`auth:jwt:public-key:{kid}`).

### 2.3 Lifecycle fields

| Field | Meaning | Set by |
| --- | --- | --- |
| `Id` (`Guid`) | Mongo document `_id` | `JwtKey.Create` |
| `KeyId` (`string`) | Public, unique key identifier | `JwtKeyRotationService` |
| `PrivateKeyPem` | PKCS#8 P-256 private key | `JwtKey.Create` |
| `PublicKeyPem` | SPKI P-256 public key | `JwtKey.Create` |
| `CreatedAt` | Key creation time | `JwtKey.Create` |
| `ExpiresAt` | `CreatedAt + KeyLifetimeInDays` | `JwtKey.Create` |
| `IsActive` | Signing eligibility; `false` after rotation | `JwtKey.Create` / `Deactivate()` |
| `CreatedBy` | `null` for system-generated keys | `JwtKey.Create` |

`JwtKey.Create` attaches the rotation integration event; the unit of work drains it into the outbox.

---

## 3. Rotation: Timer, Lock and Service

### 3.1 Registration & lifecycle

- `DependencyInjection.AddKeyRotation()` registers
  `services.AddHostedService<JwtKeyRotationBackgroundService>()`.
- `AddJwtSigningKey()` registers the key caches and providers as singletons:

```csharp
services.AddSingleton<JwtSigningKeyCache>();        // tier 1, process heap
services.AddSingleton<AuthJwtActiveKeyCache>();     // tier 2, Redis
services.AddSingleton<JwtKeyRotationService>();     // key creation
services.AddSingleton<IJwtSigningKeyProvider, JwtSigningKeyProvider>();
services.AddSingleton<IJwtPublicKeyProvider, JwtPublicKeyProvider>();
services.AddSingleton<IJwtKeyResolver, AuthJwtKeyResolver>();
```

- `JwtKeyRotationService` creates a fresh DI scope per attempt, so the scoped
  `IJwtKeyRepository`, `IUnitOfWork` and `INotificationLogRepository` are never captured.

### 3.2 Schedule (`AuthenticationSettings:JwtKeyRotation`)

| Option | Default | Purpose |
| --- | --- | --- |
| `Enabled` | `true` | Master switch. |
| `CheckIntervalInMinutes` | `60` | Delay between rotation checks. |
| `KeyLifetimeInDays` | `14` | New key lifetime and Redis TTL basis. |
| `RotationGracePeriodInDays` | `1` | Rotate when `ExpiresAt <= now + grace`. |
| `LockTimeoutInSeconds` | `60` | Redis lock TTL. |

`JwtKeyRotationBackgroundService.ExecuteAsync`:

1. waits 5 seconds after startup, then loops;
2. calls `JwtKeyRotationService.RotateIfNeededAsync`;
3. logs and continues on any non-cancellation exception;
4. sleeps `CheckIntervalInMinutes` between attempts.

### 3.3 Rotation decision

Inside the lock, `RotateIfNeededAsync` reads the **authoritative** active key from MongoDB:

- If `activeKey.ExpiresAt > now + grace`, no rotation is needed.
- Otherwise the old key is deactivated (`Deactivate()` + `UpdateAsync`).
- A new key is created with a unique `kid`, persisted, and materialised.

### 3.4 Distributed lock

`RedisCacheStrategy.AcquireLockAsync` uses an atomic
`SET auth:jwt:rotation-lock <guid> NX EX <expiry>` through the native `IConnectionMultiplexer`.
Release is a Lua compare-and-delete, so an instance can only delete a lock it owns. When the lock
is already held the rotation is skipped for that cycle. The lock auto-expires, so a crashed node
cannot deadlock the others.

### 3.5 Persistence and publication order

```csharp
await repository.AddAsync(newKey, cancellationToken);   // MongoDB source of truth
_memoryCache.Set(material);                              // local first: signing must keep working
await _distributedCache.SetActiveKeyAsync(material);     // Redis, public key first then active record
await WriteOutboxAsync(...);                             // EventOutbox row, no broker call
```

`AuthJwtActiveKeyCache.SetActiveKeyAsync` writes `auth:jwt:public-key:{kid}` **before** the single
`auth:jwt:active-key` record, so a validation-only consumer never observes an active key without
its public half. A Redis failure is logged and tolerated because the key is already in MongoDB and
the process heap.

### 3.6 Transactions

Mongo transactions are intentionally disabled for now. The two calls remain in place, commented,
for when the transaction work is finished:

```csharp
// await unitOfWork.StartTransactionAsync(cancellationToken);
// await unitOfWork.CommitTransactionAsync(cancellationToken);
```

---

## 4. Storage

### 4.1 Redis keys

| Redis key (before `InstanceName`) | Value | Written by | TTL |
| --- | --- | --- | --- |
| `auth:jwt:active-key` | `JwtActiveKeyRecord` JSON: `KeyId`, `PublicKeyPem`, `PrivateKeyPem`, `ExpiresAt` | Auth (`JwtKeyRotationService`, `JwtSigningKeyProvider` write-through, `JwtPublicKeyProvider` write-through) | `KeyLifetimeInDays` |
| `auth:jwt:public-key:{kid}` | `PublicKeyDescriptor` JSON: `KeyId`, `PublicKeyPem` | Auth, shared `JwtKeyConsumer`, shared event handler | `KeyLifetimeInDays + RotationGracePeriodInDays` |
| `auth:jwt:rotation-lock` | lock token (`Guid`) | `RedisCacheStrategy` | `LockTimeoutInSeconds` |
| `auth:jwt:fetch-lock:{kid}` | first-use fetch token (`Guid`) | shared `JwtKeyConsumer` | `FetchLockTimeoutSeconds` |

- Names are centralised in `JwtKeyCacheKeys`; nothing else hard-codes a JWT Redis key.
- Key values always go through `ICacheService` (JSON encoded), never a raw Redis client.
- The two lock entries use the native multiplexer, so `RedisOptions:InstanceName` is **not**
  applied to them. All other keys receive the configured prefix (`Tomouh_` in development).
- The single `auth:jwt:active-key` record replaces the old split `active-kid` /
  `active-private-key` entries and removes torn reads between the identifier and its material.

**Why public keys are not evicted on deactivation:** tokens signed with a deactivated key must stay
verifiable until they expire. Entries simply age out one grace period after the key lifetime.

### 4.2 Mongo — key registry (`Auth.JwtKeys`)

- Database: `ConnectionStrings:MongoDb` / `MongoDb:DatabaseName`.
- Collection: `Auth.JwtKeys` via `AuthContext`.
- Document shape: `_id`, `keyId`, `privateKeyPem`, `publicKeyPem`, `createdAt`, `expiresAt`,
  `isActive`, `createdBy`, `isDeleted`.
- Indexes created at startup:
  - `IX_JwtKeys_IsActive` — ascending on `isActive`.
  - `IX_JwtKeys_KeyId` - unique ascending on `keyId`.
- `ApplyMongoConfigurations` registers `GuidSerializer(GuidRepresentation.Standard)` before any
  class map is built. MongoDB.Bson 3.x refuses to serialize an `Unspecified` Guid, and
  `BaseEntity<Guid>.Id` is inherited by every aggregate, so this happens once at bootstrap.

### 4.3 Mongo — outbox (`Auth.NotificationLogs`)

- `EventOutbox` rows are written by `NotificationLogRepository.InsertAsync`.
- Each row carries `eventTypeName`, `eventType`, `isHandled`, timestamps, retry fields and the
  JSON notification payload.

### 4.4 Signing vs. validating

**Signing** asks `IJwtSigningKeyProvider.GetActiveSigningKeyAsync()`: heap → Redis → Mongo. The
`JwtGenerator` throws when no active key exists yet (rotation has not produced the initial key).

**Validating** asks `JwtSignatureKeyResolver.Resolve(kid)`:

1. `kid` known to `IJwtKeyStore` → return it, no I/O.
2. otherwise the registered `IJwtKeyResolver` runs; the answer is promoted into the store.
3. resolver failures are logged and degrade into a rejected token (401), never a 500.

A token without a `kid` is offered every key currently in the store. Deactivated keys keep their
cached public key, so tokens issued before a rotation keep validating during the overlap window.

---

## 5. Cross-Service Consumption

### 5.1 Event contract

`Tomouh.Shared.Contracts.Auth.JwtKeyRotatedIntegrationEvent`:

```csharp
public record JwtKeyRotatedIntegrationEvent(
    string KeyId,
    string PublicKeyPem,
    string Algorithm,     // "ES256"
    DateTime ActivatedAt,
    DateTime ExpiresAt
) : IIntegrationEvent;
```

It carries only the public key plus the `kid`, algorithm and validity window.

### 5.2 Publication (outbox only)

1. `JwtKey.Create` attaches the event to the aggregate.
2. `JwtKeyRepository.AddAsync` persists the key and tracks the aggregate.
3. `unitOfWork.CollectIntegrationEvents()` drains the pending events.
4. Each event is wrapped as `new EventOutbox(e, null)` (`ActorType = System`).
5. `notificationLogRepository.InsertAsync` writes the rows to `Auth.NotificationLogs`.

> **Current state:** there is **no outbox dispatcher and no broker**. Rows wait in
> `Auth.NotificationLogs` for a future dispatcher. Consumers therefore learn about a rotation
> through Redis or the Auth HTTP API, not through a pushed event. The shared handler is registered
> and ready for when the dispatcher is connected.

### 5.3 Consumer hierarchy (shared)

`AddSharedJwtKeyConsumption` registers the consumer stack. `JwtKeyConsumer.ResolvePublicKeyPemAsync`:

1. read `auth:jwt:public-key:{kid}` from Redis (`JwtPublicKeyCache`);
2. on a miss, try the first-use lock `auth:jwt:fetch-lock:{kid}`;
   - lock acquired → double-check Redis → call Auth → cache the answer;
   - lock held by another instance → poll Redis briefly, then call Auth if still missing;
   - Redis unreachable → skip coordination and call Auth directly;
3. write the fetched key back to Redis and return it.

`JwtSignatureKeyResolver` then promotes the PEM into `IJwtKeyStore`, so subsequent requests for the
same `kid` cost nothing.

A consumer started after a rotation event was published still works: the event is not required to
obtain the key. The first token with an unknown `kid` triggers the Redis → Auth path above.

### 5.4 Consumer configuration

```jsonc
{
  "AuthService": {
    "BaseUrl": "http://localhost:5044"
  },
  "RedisOptions": {
    "Host": "localhost",
    "Port": 6379,
    "InstanceName": "Tomouh_"
  },
  "AuthenticationSettings": {
    "JwtSettings": {
      "Issuer": "TomouhAuthApi",
      "Audience": "TomouhClients"
    },
    "JwtKeyConsumption": {
      "CacheTimeToLiveInMinutes": 60,
      "FetchLockTimeoutSeconds": 10,
      "FetchLockWaitMilliseconds": 1500,
      "FetchLockPollIntervalMilliseconds": 100
    }
  }
}
```

The consumer fetch is best effort: a Redis outage falls through to the Auth HTTP API, and an Auth
outage degrades into a rejected token rather than a failed request.

---

## 6. End-to-End Execution Flow

### 6.1 Rotation cycle

```mermaid
sequenceDiagram
    participant T as JwtKeyRotationBackgroundService
    participant S as JwtKeyRotationService
    participant R as Redis
    participant H as JwtSigningKeyCache
    participant M as Mongo

    T->>T: startup delay 5s, then every CheckIntervalInMinutes
    T->>S: RotateIfNeededAsync
    S->>R: AcquireLockAsync(auth:jwt:rotation-lock)
    alt lock not acquired
        R-->>S: null -> skip cycle
    else lock acquired
        S->>M: GetActiveKeyAsync()
        alt ExpiresAt > now + grace
            S-->>S: no rotation needed
        else expiring or missing
            S->>M: Deactivate() + UpdateAsync(old)
            S->>M: AddAsync(new JwtKey)
            S->>H: Set(new material)
            S->>R: Set auth:jwt:public-key:{kid}
            S->>R: Set auth:jwt:active-key
            S->>M: CollectIntegrationEvents -> Auth.NotificationLogs
        end
        S->>R: release lock (Lua compare-and-delete)
    end
```

### 6.2 Signing and downstream validation

```mermaid
sequenceDiagram
    participant C as Client
    participant A as Auth API
    participant P as JwtSigningKeyProvider
    participant D as Downstream service
    participant S as IJwtKeyStore
    participant K as JwtKeyConsumer
    participant R as Redis

    C->>A: POST /api/auth/... (login, refresh)
    A->>P: GetActiveSigningKeyAsync()
    P->>P: heap -> Redis -> Mongo
    A-->>C: JWT (alg ES256, header kid)

    C->>D: GET /api/v1/me (Bearer ...)
    D->>S: Resolve(kid)
    alt kid known
        S-->>D: ECDsaSecurityKey (no I/O)
    else kid unknown
        S->>K: ResolvePublicKeyPemAsync(kid)
        K->>R: GET auth:jwt:public-key:{kid}
        alt Redis miss
            K->>K: acquire auth:jwt:fetch-lock:{kid}
            K->>A: GET /api/auth/keys/{kid}
            A-->>K: PublicKeyDescriptor
            K->>R: SET auth:jwt:public-key:{kid}
        end
        K-->>S: PEM -> promoted into IJwtKeyStore
    end
    D-->>C: 200 MeResponse
```

### 6.3 Step-by-step trace

1. **Timer tick** — 5 s after startup, then every `CheckIntervalInMinutes`.
2. **Acquire lock** — `SET NX EX` on `auth:jwt:rotation-lock`; losers skip.
3. **Evaluate the key** — MongoDB active key; fresh → abort.
4. **Deactivate the old key** — `Deactivate()` + `UpdateAsync`.
5. **Generate the new key** — unique `kid`, ECDSA P-256, PKCS#8 + SPKI PEM.
6. **Persist** — `InsertOneAsync` into `Auth.JwtKeys`.
7. **Publish** — process heap, then Redis (`public-key:{kid}` before `active-key`).
8. **Outbox** — `CollectIntegrationEvents` → `Auth.NotificationLogs` (no broker).
9. **Signing** — `JwtGenerator` signs `ES256` and stamps `kid`.
10. **Validation** — local store first; unknown `kid` goes through Redis → Auth, then is cached
    locally and in Redis.

---

## 7. Reference Consumer — `Tomouh.Demo.Api`

The demo proves the whole chain:

| File | Role |
| --- | --- |
| `Program.cs` | Bootstraps `AddDemoInfrastructure` + `AddDemoPresentation`. |
| `DependencyInjection.cs` | `AddCaching`, `AddSharedJwtAuthentication`, `AddSharedJwtKeyConsumption`, `AddSharedCurrentUserProvider`. |
| `Controllers/V1/MeController.cs` | `GET /api/v1/me`, `[Authorize]`, returns the `CurrentUser` view. |

The demo has **no local key resolver and no key file**. Its `DependencyInjection.cs` reduces to:

```csharp
services.AddCaching(configuration);
services.AddSharedJwtAuthentication(configuration);
services.AddSharedJwtKeyConsumption(configuration);
services.AddSharedCurrentUserProvider();
```

Run it:

```bash
dotnet run --project services/Auth/src/Tomouh.Auth.Api --launch-profile http       # :5044
dotnet run --project services/Demo/Tomouh.Demo.Api --launch-profile http           # :7200
curl -H "Authorization: Bearer <token>" http://localhost:7200/api/v1/me
```

The first call with a given `kid` performs one Redis read (and, on a miss, one HTTP lookup against
Auth) and then serves every later request from the local key store.

---

## 8. Disk PEM files are gone

The previous implementation copied `private_key.pem` / `public_key.pem` to the output directory and
had a static-file fallback in `JwtSignatureKeyResolver`. That is removed:

- no `.pem` files in any project;
- no `CopyToOutputDirectory` entries in any `.csproj`;
- no `EnsureStaticPublicKeyExists` / static-file fallback;
- keys exist only in MongoDB (source of truth), Redis (shared cache) and process memory.

---

## Appendix A — Endpoint & Configuration Reference

### Endpoints

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| `GET` | `api/auth/public-key` | Anonymous | Active `PublicKeyDescriptor`. |
| `GET` | `api/auth/keys` | Anonymous | Every key that may still validate a signature. |
| `GET` | `api/auth/keys/{keyId}` | Anonymous | `PublicKeyDescriptor` for one `kid`, `404` when unknown. |
| `GET` | `api/v1/me` (Demo) | Bearer | The identity carried by the validated token. |

### Auth configuration

```jsonc
// services/Auth/src/Tomouh.Auth.Api/appsettings.json
"ConnectionStrings": { "MongoDb": "" },
"MongoDb": { "DatabaseName": "Tomouh_Auth_Db" },
"AuthenticationSettings": {
  "JwtSettings": {
    "TokenExpirationInMinutes": 120,
    "Issuer": "TomouhAuthApi",
    "Audience": "TomouhClients"
  },
  "JwtKeyRotation": {
    "Enabled": true,
    "CheckIntervalInMinutes": 60,
    "KeyLifetimeInDays": 14,
    "RotationGracePeriodInDays": 1,
    "LockTimeoutInSeconds": 60
  }
},
"RedisOptions": {
  "Host": "localhost",
  "Port": 6379,
  "InstanceName": "Tomouh_"
}
```

### Infra

- Redis (local dev): `docker compose -f services/Auth/docker-compose.redis.yml up -d` →
  container `tomouh-redis`, image `redis:8.2-alpine`, port `6379`.
- `RedisOptions:InstanceName` is `Tomouh_` in auth and demo development settings, so producer and
  consumers share the same key namespace.
