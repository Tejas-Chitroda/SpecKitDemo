# Implementation Plan: Leave Request & Approval System Baseline

**Branch**: `001-define-leave-baseline` | **Date**: 2026-03-17 | **Spec**: `/specs/001-define-leave-baseline/spec.md`
**Input**: Feature specification from `/specs/001-define-leave-baseline/spec.md`

## Summary

Implement a single ASP.NET Core MVC (.NET 8) web application with EF Core Code First and SQL Server for a demo leave workflow: Act-as login, employee leave submission/cancel, manager approve/reject, and yearly leave balance tracking. The implementation is strictly sequential for one developer, excludes future-scope features, and enforces clarified rules: calendar-day inclusive counting, overlap against Approved requests only, fixed leave type enum, cross-year request rejection, and persisted `LeaveBalance` as source of truth.

## Technical Context

**Language/Version**: C# 12 / .NET 8 (ASP.NET Core MVC)  
**Primary Dependencies**: ASP.NET Core MVC, EF Core SqlServer, EF Core Tools/Design, Session middleware  
**Storage**: SQL Server (Code First migrations + deterministic seed data)  
**Testing**: xUnit for unit tests; ASP.NET Core integration/service-level test host for workflow test  
**Target Platform**: Internal desktop-first web browser on local/dev environment  
**Project Type**: Server-rendered MVC web application  
**Performance Goals**: Deterministic correctness for role boundaries, state transitions, and idempotent decisions  
**Constraints**: No Identity/JWT, no email, no weekend/holiday exclusion, no raw SQL/stored procedures, no SPA/Blazor/Angular, no parallel implementation tracks  
**Scale/Scope**: Demo baseline with 1 manager + 2 employees and current-year seeded balances

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

### Pre-Phase 0 Gate Review

- [x] Architecture gate PASS: plan uses MVC Controllers + Views + Models/ViewModels with service-layer business rules.
- [x] Data gate PASS: EF Core Code First with SQL Server migrations only; no raw SQL/stored procedures.
- [x] Identity/reporting gate PASS: Act-as session context with persisted `Role` and `ManagerId` boundaries.
- [x] Domain rules gate PASS: date order, inclusive calendar-day count, approved-overlap prevention, yearly balance checks, pending-only transitions.
- [x] Workflow/idempotency gate PASS: manager decisions require pending status and are implemented as non-reapplying operations.
- [x] UI gate PASS: all required pages are included with server-side validation summaries.
- [x] Quality gate PASS: LINQ list/reporting queries, reproducible migrations/seed data, required unit + integration/service-level tests.

## Project Structure

### Documentation (this feature)

```text
specs/001-define-leave-baseline/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── mvc-routes.md
└── tasks.md
```

### Source Code (repository root)

```text
LeaveRequestSystem.sln

src/
└── LeaveRequestSystem.Web/
    ├── Controllers/
    ├── Data/
    ├── Models/
    ├── ViewModels/
    ├── Services/
    ├── Views/
    ├── Migrations/
    ├── wwwroot/
    ├── appsettings.json
    └── Program.cs

tests/
├── LeaveRequestSystem.Web.UnitTests/
└── LeaveRequestSystem.Web.IntegrationTests/
```

**Structure Decision**: Single MVC web project plus two test projects, optimized for minimal sequential implementation and clear separation of domain, UI, and test responsibilities.

## Implementation Steps (Sequential, Single Developer)

### Phase 1: Solution & Project Setup

1. Create solution `LeaveRequestSystem.sln`.
2. Create ASP.NET Core MVC project `LeaveRequestSystem.Web` targeting .NET 8.
3. Configure SQL Server connection string in `appsettings.json`.
4. Add EF Core packages for SQL Server and migrations support.
5. Enable session support for demo Act-as login.
6. Verify application runs from default MVC template and succeeds with `dotnet build -c Release`.

### Phase 2: Domain & Data Layer

7. Define core entities: `User`, `LeaveRequest`, `LeaveBalance`.
8. Define relationships and constraints: self-referencing `User.ManagerId`, `LeaveRequest -> Employee(User)`, `LeaveRequest -> Approver(User?)`, and `LeaveBalance` unique `(EmployeeId, Year)`.
9. Create `ApplicationDbContext`.
10. Configure Fluent API rules: unique user email, enum mapping strategy, required fields, max lengths.
11. Add deterministic seed data: exactly 1 manager + 2 employees with reporting links and current-year balance rows (`EntitlementDays = 20`) for employees.
12. Create initial EF Core migration.
13. Apply migration to SQL Server and verify schema/data in SSMS.

### Phase 3: Demo Login & User Context

14. Create Demo Login page with dropdown over seeded users.
15. Persist selected `UserId` in session/cookie context.
16. Implement lightweight `CurrentUser` service that resolves active user from session and loads database user.
17. Add role-aware navigation to expose Employee or Manager pages by current role.

### Phase 4: Employee Leave Request Features

18. Create ViewModels for apply form and request list/filtering.
19. Implement Apply Leave flow (GET form + POST submit with server-side validation).
20. Implement service-layer business validation: `StartDate <= EndDate`, inclusive calendar-day counting, overlap check against Approved requests only, single-year enforcement, and initial status `Pending`.
21. Implement My Leave Requests list with `Status` and `Year` filters.
22. Implement Cancel action with ownership + pending-status enforcement and status update to `Cancelled` only.

### Phase 5: Manager Approval Features

23. Implement Pending Approvals page showing only direct-report pending requests.
24. Implement Approve action: validate pending + direct report + sufficient remaining balance; set `Approved`, set approver metadata, optional note, and update `LeaveBalance` (`UsedDays`/`RemainingDays`) exactly once.
25. Implement Reject action: validate pending + direct report; require rejection note; set `Rejected` with approver metadata and no balance change.

### Phase 6: Leave Balance UI & Logic

26. Implement My Leave Balance page for current/selected year showing entitlement, used, and remaining values.
27. Ensure balance updates are deterministic and idempotent for repeated approve/reject requests.

### Phase 7: Validation, Empty States, and UX

28. Add consistent ModelState handling and validation summaries across all forms/actions.
29. Implement empty states for no leave requests, no pending approvals/direct reports, and missing selected-year balance records (show informational message; current year remains seed-initialized).
30. Enforce role-scope checks across all controller actions and route entry points.

### Phase 8: Testing

31. Add unit tests for date validation, overlap detection, status transitions, and balance update rules.
32. Add one integration/service-level workflow test: employee submits -> manager approves -> balance updates once, then execute all tests in a clean environment and require 100% pass before finalization.

### Phase 9: Finalization

33. Clean up naming consistency and folder organization.
34. Verify database recreation from migrations + seed data on clean environment.
35. Execute end-to-end manual UI verification for employee and manager flows.
36. Update README with setup, migration commands, demo users, and primary user flows.

## Deliverables

- Working ASP.NET Core MVC (.NET 8) application.
- Code First SQL Server database with migrations and deterministic seed data.
- Demo login (Act-as user) with role-based navigation.
- Employee request and manager approval flows working end-to-end.
- Unit tests for core business rules and one workflow integration/service-level test.

## Scope Constraints

- No real authentication/authorization framework (no Identity/JWT) in initial scope.
- No email notifications in initial scope.
- No raw SQL or stored procedures.
- No additional features beyond the finalized specification and clarifications.

## Post-Design Constitution Re-Check

- [x] Architecture remains MVC-only and server-rendered.
- [x] Data design remains EF Code First + SQL Server + seeded reproducibility.
- [x] Role/reporting boundaries remain explicit and enforced via `CurrentUser` + query filters.
- [x] Clarified domain rules are encoded without future-scope additions.
- [x] Testing plan includes mandatory unit coverage plus required integration/service-level flow.

## Complexity Tracking

No constitution violations or justified complexity exceptions are required for this plan.
