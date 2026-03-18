# Research: Leave Request & Approval System Baseline

## Decision 1: Use a single ASP.NET Core MVC web application
- Decision: Implement one server-rendered ASP.NET Core MVC (.NET 8) project (`LeaveRequestSystem.Web`) inside one solution.
- Rationale: Keeps scope minimal for a single developer, aligns with constitution architecture constraints, and avoids frontend/backend split overhead.
- Alternatives considered: Split frontend/backend architecture (rejected: unnecessary complexity and outside required MVC-first scope).

## Decision 2: Use EF Core Code First with SQL Server migrations as the only database lifecycle
- Decision: Model entities in code, generate schema through EF Core migrations, and apply migrations to SQL Server.
- Rationale: Required by constitution and project constraints; guarantees reproducibility and SSMS inspectability.
- Alternatives considered: Raw SQL scripts/stored procedures (rejected: explicitly out of scope).

## Decision 3: Demo login uses Act-as selection persisted in session
- Decision: Implement a Demo Login UI that stores selected `UserId` in session/cookie and resolves current user through a service.
- Rationale: Meets internal demo requirement without introducing production authentication frameworks.
- Alternatives considered: ASP.NET Identity/JWT auth flow (rejected: explicitly out of initial scope).

## Decision 4: Persisted LeaveBalance is the source of truth for yearly balance
- Decision: Use `LeaveBalance` rows per employee/year with `EntitlementDays`, `UsedDays`, and `RemainingDays` as authoritative fields.
- Rationale: Clarified requirement and deterministic approval-time validation/update behavior.
- Alternatives considered: Compute balance only from approved leave requests (rejected: less direct for idempotent updates and contradicts clarified choice).

## Decision 5: Leave day counting uses inclusive calendar days
- Decision: Compute requested days as `EndDate - StartDate + 1` using calendar days.
- Rationale: Matches mandatory baseline rule and avoids additional date complexity.
- Alternatives considered: Excluding weekends/holidays (rejected: explicitly out of initial scope).

## Decision 6: Overlap validation checks Approved requests only
- Decision: Prevent new requests that overlap existing `Approved` requests for the same employee.
- Rationale: Clarified rule and constitution-aligned baseline.
- Alternatives considered: Blocking overlap against Pending + Approved (rejected: deferred enhancement, not baseline).

## Decision 7: Cross-year requests are invalid in baseline
- Decision: Reject requests where `StartDate.Year != EndDate.Year`.
- Rationale: Maintains deterministic year-based balance accounting in MVP.
- Alternatives considered: Splitting days across years in one request (rejected: adds complexity beyond baseline scope).

## Decision 8: Leave types are a fixed enum in MVP
- Decision: Use a fixed enum (`Annual`, `Sick`, `Unpaid`) in code.
- Rationale: Minimal baseline implementation, no extra table management complexity.
- Alternatives considered: `LeaveType` database table seeded without UI (rejected: unnecessary for current scope).

## Decision 9: Manager decision idempotency enforced via pending-state guard
- Decision: Approve/Reject logic executes only when status is `Pending`; repeated decision attempts on non-pending requests do not reapply balance updates.
- Rationale: Satisfies idempotency requirement with minimal implementation complexity.
- Alternatives considered: Complex workflow event-sourcing (rejected: out of scope for MVP).

## Decision 10: Seed baseline data is fixed and deterministic
- Decision: Seed exactly 1 manager and 2 employees with reporting links; seed current-year balance rows with `EntitlementDays = 20` for both employees.
- Rationale: Supports full demo flow immediately and matches clarified expectations.
- Alternatives considered: Partial/no balance seeding or variable user counts (rejected: weaker demo reproducibility).

## Decision 11: Testing strategy includes mandatory unit coverage plus one workflow integration/service test
- Decision: Add unit tests for validation/state/balance rules and at least one end-to-end service/integration flow (`submit -> approve -> balance update`).
- Rationale: Required by constitution quality gate and feature success criteria.
- Alternatives considered: Unit-only testing (rejected: insufficient for workflow verification).

## Clarification Status
- All high-impact clarification points required for design were resolved in `spec.md` session notes.
- No unresolved `NEEDS CLARIFICATION` markers remain for this baseline plan.
