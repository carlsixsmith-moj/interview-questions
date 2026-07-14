# Interviewer answer key — seeded issues

> **Do not share with candidates.** This is the reviewer crib sheet. A strong candidate
> should find most of the security and architecture items and a good share of the rest,
> and — more importantly — explain *why* each matters and how they'd prioritise fixes.

Most issues are also flagged with `// ISSUE:` comments in the source. In a real sitting
you may want to strip those comments so candidates find the problems unaided
(`grep -rn "ISSUE:" src tests` to locate them).

## Architecture

- **Domain depends on EF Core.** `AppDbContext` and EF attributes (`[Table]`, `[Column]`,
  `[Key]`) live in `InterviewReview.Domain`, inverting the dependency direction. The domain
  should be persistence-ignorant. (`Domain/Data/AppDbContext.cs`, `Domain/Entities/User.cs`)
- **Blazor talks to the database directly.** `Users.razor` / `Orders.razor` inject
  `AppDbContext` and query/mutate it, bypassing the API. Two apps now own one schema.
- **Business logic in the UI and controllers.** Pricing/discount/tax logic lives in
  `OrderProcessor` but is invoked and partly duplicated in `OrdersController`,
  `ProductsController.ApplyDiscount` and `Orders.razor`.
- **God method / no seams.** `OrderProcessor.ProcessOrder` mixes validation, pricing,
  discounting, tax and shipping in one deeply nested method returning magic strings.
- **Anemic models with no invariants.** `Product`, `Order`, `Customer` expose public
  setters everywhere; negative price/stock and invalid status are representable.
- **Domain service `new`ed up, not injected.** `new OrderProcessor()` in controller/UI.
- **No DTOs.** Controllers accept and return EF entities directly (over-posting,
  mass-assignment, coupling the API contract to the schema).

## Security

- **SQL injection.** `UsersController.Search` concatenates user input into raw SQL
  (`FromSqlRaw`). Demonstrably exploitable with `x' OR '1'='1`.
- **No authentication or authorization.** No `[Authorize]`, no auth middleware. Anonymous
  callers can list users, delete users, and place orders.
- **Secrets in source control.** Hardcoded SQL connection string with password in
  `Api/Program.cs`; `Jwt:SigningKey`, `ExternalApi:ApiKey`/`Password` in `appsettings.json`;
  hardcoded `Pepper` in `PasswordHasher`; `ApiKey` constant in `ProductsController`.
- **Broken password hashing.** MD5, unsalted, non-constant-time comparison
  (`User.SetPassword/CheckPassword`, `PasswordHasher`). Plaintext password also persisted.
- **Sensitive data exposure.** `GET /api/users` and `Users.razor` return/render plaintext
  passwords and hashes; `Order`/`Customer` responses leak PII and credit-card numbers.
- **Sensitive data logged.** Connection string, raw SQL, and plaintext login passwords
  written to stdout via `Console.WriteLine`.
- **Wide-open CORS.** `AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()`.
- **Weak/ineffective access control.** API-key check via query string (`?apiKey=`) leaks in
  URLs/logs and uses `==`.
- **User enumeration & no lockout.** Login distinguishes "no such user" from "bad password";
  `FailedLoginAttempts` exists but is never enforced.
- **Privilege escalation.** `POST /api/users` binds client-supplied `IsAdmin`/`Role`.
- **No HTTPS.** API omits `UseHttpsRedirection`; Blazor login posts to `http://`.
- **Vulnerable dependencies.** Restore reports known-vulnerable transitive packages
  (`NU1903`) — dependency hygiene / scanning is absent.

## Observability

- **No structured logging.** `Console.WriteLine` instead of `ILogger`; no log levels,
  scopes or correlation IDs.
- **Swallowed exceptions.** `catch { }` / `catch { return BadRequest(); }` hide failures
  in `UsersController.Create` and `Users.razor.Delete`.
- **No health checks / readiness / liveness endpoints.**
- **No request logging or tracing** (no correlation IDs, no OpenTelemetry).
- **Dev-only surfaces exposed unconditionally** (`MapOpenApi` runs in every environment).

## Testing

- **Near-zero coverage.** Three trivial tests; two assert constants (`Assert.True(true)`,
  `2 + 2 == 4`).
- **Tests behaviour badly.** `ProcessOrder_ReturnsOk` only checks the magic-string result;
  no edge cases (empty/null order, negative qty, VIP path, tax/shipping boundaries).
- **Nothing covers** controllers, security, validation or the Blazor layer.

## Maintainability

- **Magic numbers/strings everywhere.** Discount thresholds (`10`, `5`), rates (`0.9`,
  `0.95`, `0.20`), shipping (`4.99`, `50`), status/return codes (`"OK"`, `"ERROR_QTY"`).
- **Duplication.** Discount logic repeated in `OrderProcessor` and `ProductsController`.
- **`double` for money.** Floating-point currency across `Product`/`Order`.
- **Async-over-sync.** `.Result` in `OrdersController.Get` and `Login.razor` — thread-pool
  starvation / deadlock risk, especially on a Blazor Server circuit.
- **Synchronous DB on the render path.** `OnInitialized` runs blocking EF queries; should be
  async `OnInitializedAsync` with cancellation.
- **DbContext lifetime misuse.** Scoped `AppDbContext` used from long-lived Blazor Server
  components (captive-dependency / concurrency).
- **Inconsistent conventions.** `DateTime.Now` vs `UtcNow`; request models co-located with
  controllers; no validation attributes; nullability handled loosely.

## Suggested scoring

- **Security** and **architecture** findings are the highest signal — weight them most.
- Bonus for prioritisation (SQLi + auth first), for proposing concrete fixes (DTOs,
  parameterised queries, `PasswordHasher` → PBKDF2/BCrypt/Argon2, secrets via
  user-secrets/Key Vault, ASP.NET Core Identity/JWT, health checks, `ILogger`), and for
  noting what is acceptable debt in a demo vs a no-go in production.
