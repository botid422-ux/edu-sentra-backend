# Shamir Backend API Development Approach

> This document shamir's **API development style** from the backend codebase only (not business/domain feature details).

## 1) Core Backend Style

- Use **ASP.NET Core Web API** with **.NET 10**.
- Keep APIs **versioned** (`v1`, `v2`) with route format:
  - `api/v{version:apiVersion}/[controller-or-module]`
- Prefer **Controller-based API** (`[ApiController]`) over minimal APIs.
- Use **Entity Framework Core + Identity** for persistence and user management.
- Keep logic separated into:
  - `Controllers/` for HTTP layer
  - `Models/DbModels` for entities
  - `Models/Dto` for request/response payload contracts
  - `Services/` for reusable non-controller logic
  - `Seeders/` for startup seeding tasks
  - `Swagger/` for docs customization/examples

---

## 2) Folder and File Structure Pattern (API-Focused)

## Root-level patterns

- `Program.cs` = composition root (DI, auth, swagger, middleware pipeline, endpoint mapping)
- `Data/ApplicationDbContext.cs` = EF Core data model registration
- `ApiResponse/` = common response contracts and exception model
- `Controllers/v1`, `Controllers/v2` = versioned endpoint implementations
- `Swagger/ResponseExample/...` = per-endpoint sample payloads for documentation
- `Services/` = integrations (AI, media, notifications, SignalR trackers, etc.)
- `Seeders/` = startup roles/permissions setup
- `Migrations/` = EF schema history

## Controller organization

- Version folders first (`Controllers/v1`, `Controllers/v2`)
- Optional subdomains under version (`Controllers/v1/Admin/...`)
- One controller handles one API module; route prefix reflects module purpose.

## DTO organization

- Input DTOs in `Models/Dto/InsertDto`
- Output/Update-specific DTOs in `Models/Dto/UpdateDto` and other grouped DTO folders
- DTOs are used for endpoint contracts, especially `[FromForm]` style endpoints.

---

## 3) Program.cs Development Pattern (Your Startup Style)

You configure `Program.cs` in a rich, explicit way:

1. **Serilog first**
   - JSON rolling file logs + console logs
   - Microsoft framework log level reduced to warning
   - Structured logging with trace usage

2. **Rate limiting**
   - `AspNetCoreRateLimit` with `IpRateLimiting` and policy config sections

3. **Database + Identity**
   - `UseSqlServer(DefaultConnection)`
   - `AddIdentityCore<User>()` with custom password/lockout settings
   - Roles + EF store + token providers + custom user manager chain

4. **JWT Authentication**
   - Strict token validation (issuer, audience, signature, lifetime)
   - `ClockSkew = TimeSpan.Zero`
   - Custom JWT event hooks:
     - token validated logging
     - auth failed logging
     - custom 401 JSON body
     - custom 403 JSON body
     - SignalR query-token extraction (`access_token`) for hub routes

5. **Authorization Policies**
   - Dynamic policy registration from `Permissions.All`
   - Policy allows either:
     - `SuperAdmin` role, or
     - claim `Permission=<policyName>`

6. **Controllers and API behavior**
   - JSON options to ignore cycles and nulls
   - Custom model-state invalid response format (`ApiError` with field-level details)

7. **CORS policy**
   - Single named policy with controlled local/dev/prod-like origins
   - Supports credentials and custom origin predicate

8. **SignalR setup**
   - Chat and Call hubs with explicit limits/timeouts
   - Singleton in-memory connection/call trackers

9. **API Versioning + Swagger**
   - Default API version + explorer grouping
   - Versioned Swagger documents generated per discovered API version

10. **Middleware pipeline**
   - TraceId logging scope middleware
   - CORS, Swagger, Dev exception page (dev), migrations + seeding at startup
   - HTTPS, static files, rate limiting, authN/authZ
   - Map controllers and hubs

---

## 4) Authentication Handling Style

## Identity model usage

- Custom `User : IdentityUser` extends profile fields and status flags (`IsBlocked`, `IsDeleted`, `IsVerified`, geo/profile info).
- Authentication flow is usually phone/email + password in auth endpoints.

## Token generation pattern

- Build claims list with:
  - `NameIdentifier`
  - `Name`
  - `MobilePhone`
  - role claims
  - permission claims
- Sign JWT using symmetric key from config (`Jwt:Key`)
- Include refresh token generation and save it via Identity authentication token store

## Runtime auth behavior

- For protected endpoints: `[Authorize]`
- For privileged endpoints: `[Authorize(Policy = Permissions.X)]`
- If JWT missing/invalid: custom JSON 401 body
- If user authenticated but insufficient permission: custom JSON 403 body
- SignalR auth handled from query token for hub routes

---

## 5) Authorization Handling Style

You use a **hybrid role+permission model**:

- Roles seeded at startup (e.g., SuperAdmin/Admin/Farmer style role tiers)
- Fine-grained claims-based permissions in `Permissions` static constants
- Dynamic policy generation from permission constants
- Policy assertion logic:
  - pass if role is elevated (SuperAdmin), or
  - pass if user has matching permission claim

Inside admin-like endpoints, you often do extra checks in code:

- fetch actor user
- ensure actor is active (not blocked/deleted)
- verify permission/super-role again
- block sensitive operations against super-role targets

---

## 6) API Response and Error Handling Style

You follow a consistent response envelope strategy:

- Success response wrapper: `ApiResponse<T>`
  - `Success`, `Message`, `StatusCode`, `Data`, `Errors`, `TraceId`, `Timestamp`
- Error response wrapper: `ApiError`
  - includes structured field-level `ApiValidationError` list

## Exception pattern in controllers

- Common pattern:
  - `try/catch MyException` for business-rule failures => HTTP 400
  - `catch Exception` for unexpected failures => HTTP 500
- Include:
  - `TraceId` from `HttpContext.TraceIdentifier`
  - timestamp (NST helper)
  - structured logs with controller/action/user context

## Model validation failure behavior

- Global `InvalidModelStateResponseFactory` in `Program.cs`
- Converts model errors into uniform `ApiError` JSON payload

---

## 7) Swagger / OpenAPI Endpoint Documentation Style

This is one of your strongest and most consistent API patterns.

## Global Swagger configuration

- Generate docs per API version using `IApiVersionDescriptionProvider`
- Add JWT bearer security definition + global security requirement
- Include XML comments (when XML file exists)
- Tag actions by controller
- Enable persisted auth in Swagger UI

## Rich example responses

- Use `Swashbuckle.AspNetCore.Filters`
- Register examples from assembly
- Annotate endpoints with:
  - `[ProducesResponseType(...)]`
  - `[SwaggerResponseExample(...)]`
- Keep examples in organized files under:
  - `Swagger/ResponseExample/<Module>/<Endpoint>ResponseExample.cs`
- Also keep reusable common examples in `Swagger/ResponseExample/Common`

## Custom schema/document filters

- `EnumSchemaFilter` renders enums as string names in docs
- `SignalRHubDocumentFilter` documents SignalR hub methods/events under OpenAPI components/extensions for discoverability

## Swagger endpoint UX style

- Versioned endpoints in Swagger UI list
- Auth token kept in UI session (`EnablePersistAuthorization()`)
- Custom Swagger UI script injected for auth behavior

---

## 8) Controller Coding Style (Implementation Pattern)

Your controller methods generally follow this structure:

1. capture `traceId`
2. load current user when needed (`_userManager.GetUserAsync(User)`)
3. run business validations
4. query/update EF context with explicit projections
5. return `ApiResponse<object>` success shape
6. handle `MyException` and generic exceptions separately
7. log with structured context in both warning/error branches

Other conventions:

- Use `[FromForm]` frequently for input DTOs
- Use `AsNoTracking()` for read-only query paths
- Prefer selecting response shape directly from LINQ projections
- Use clear endpoint route suffixes (`get-all`, `add`, `get-my-*`, etc.)

---

## 9) Data Layer Style

- `ApplicationDbContext : IdentityDbContext<User>`
- Large unified DbContext with all `DbSet<>` registrations
- Identity + business entities in one EF context
- Migrations are maintained and auto-applied at startup (`Database.Migrate()`)

---

## 10) Real-time API Style (SignalR)

- Two hubs mapped via API-like paths:
  - `/api/v1/chatHub`
  - `/api/v1/callHub`
- JWT auth for hubs accepted through query token (`access_token`)
- Hub-specific connection limits and timeout tuning are explicit
- Hub methods/events are surfaced in Swagger through custom document filter

---

## 11) Integration Style (External Services)

- External integrations are wrapped in services + interfaces (e.g., push notification abstraction)
- Configuration read from `IConfiguration` sections
- Save local DB state first/alongside external side effects where needed
- On OneSignal usage, your implementation correctly targets users by:
  - `include_aliases` with `external_id` (modern parameter form)

---

## 12) What Defines Your API Development Identity (Summary)

Your API development way is:

- **Versioned-first** API design
- **Identity + JWT + refresh token** authentication workflow
- **Role + permission claim** authorization model
- **Consistent structured response envelope** for success and failure
- **Strong Swagger discipline** with examples, filters, and security docs
- **Traceable logs + traceId-based debugging**
- **Service-oriented controller dependencies via DI**
- **Centralized startup composition in Program.cs**
- **SignalR documented like first-class API surface**

This is a clear, production-oriented backend API style with strong emphasis on consistency and API documentation quality.