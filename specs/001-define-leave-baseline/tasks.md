# Tasks: Leave Request & Approval System Baseline

**Input**: Design documents from `/specs/001-define-leave-baseline/`
**Prerequisites**: plan.md (required), spec.md (required), research.md, data-model.md, contracts/mvc-routes.md, quickstart.md

**Tests**: Business-rule unit tests and one end-to-end integration/service-level flow test are required.

**Organization**: Tasks are grouped by phase and user story for independent implementation and verification.

## Format: `[ID] [Story] Description`

- Include exact file paths in every task description.
- `[Story]` labels are used only in user story phases (`[US1]`, `[US2]`, `[US3]`, `[US4]`).
- No `[P]` tasks are used in this plan by design (single-developer sequential execution).

## Phase 1: Setup & Foundation Bootstrap

**Purpose**: Create the runnable MVC solution baseline and infrastructure wiring.

- [x] T001 Create solution file `LeaveRequestSystem.sln` at repository root.
- [x] T002 Create ASP.NET Core MVC .NET 8 project in `src/LeaveRequestSystem.Web/LeaveRequestSystem.Web.csproj`.
- [x] T003 Configure SQL Server connection string in `src/LeaveRequestSystem.Web/appsettings.json`.
- [x] T004 Install EF Core SqlServer and Tools package references in `src/LeaveRequestSystem.Web/LeaveRequestSystem.Web.csproj` and verify EF CLI usage against `src/LeaveRequestSystem.Web/`.
- [x] T005 Enable session services and middleware for demo login in `src/LeaveRequestSystem.Web/Program.cs`.
- [x] T006 Run the base app from `src/LeaveRequestSystem.Web/Program.cs`, verify default MVC startup, and verify `dotnet build -c Release` succeeds.

---

## Phase 2: Domain & Database Foundation (Blocking)

**Purpose**: Build authoritative data model, constraints, seeding, and database lifecycle.

**⚠️ CRITICAL**: Complete this phase before any user story implementation.

- [x] T007 Create `User` entity (Id, Name, Email, Role, ManagerId) in `src/LeaveRequestSystem.Web/Models/User.cs`.
- [x] T008 Create `LeaveRequest` entity (EmployeeId, StartDate, EndDate, LeaveType, Reason, Status, CreatedAt, UpdatedAt, ApproverId, DecisionAt, DecisionNote) in `src/LeaveRequestSystem.Web/Models/LeaveRequest.cs`.
- [x] T009 Create `LeaveBalance` entity (EmployeeId, Year, EntitlementDays, UsedDays, RemainingDays) in `src/LeaveRequestSystem.Web/Models/LeaveBalance.cs`.
- [x] T010 Create `ApplicationDbContext` with DbSets in `src/LeaveRequestSystem.Web/Data/ApplicationDbContext.cs`.
- [x] T011 Define entity relationships (self-reference, employee/approver links, balance owner link) in `src/LeaveRequestSystem.Web/Data/ApplicationDbContext.cs`.
- [x] T012 Configure Fluent API constraints (unique email, unique EmployeeId+Year, required/max-length fields, enum mappings) in `src/LeaveRequestSystem.Web/Data/ApplicationDbContext.cs`.
- [x] T013 Add deterministic seed data (1 manager, 2 employees with ManagerId, current-year leave balances) in `src/LeaveRequestSystem.Web/Data/SeedData.cs` and wire startup seeding in `src/LeaveRequestSystem.Web/Program.cs`.
- [x] T014 Generate initial EF migration into `src/LeaveRequestSystem.Web/Migrations/` from `src/LeaveRequestSystem.Web/`.
- [x] T015 Apply migrations to SQL Server and verify schema/tables from `src/LeaveRequestSystem.Web/Migrations/` in SSMS.

**Checkpoint**: Database schema, constraints, and seed baseline are reproducible and verified.

---

## Phase 3: User Story 1 - Demo Login & User Context (Priority: P1)

**Goal**: Allow acting as a seeded user with persisted session context and role-aware navigation.

**Independent Test**: Select each seeded user, refresh browser, and verify role-specific navigation/visibility persists.

- [x] T016 [US1] Create demo login view model for seeded-user dropdown in `src/LeaveRequestSystem.Web/ViewModels/DemoLoginViewModel.cs`.
- [x] T017 [US1] Implement Demo Login GET/POST actions in `src/LeaveRequestSystem.Web/Controllers/DemoLoginController.cs`.
- [x] T018 [US1] Persist selected `UserId` in session/cookie in `src/LeaveRequestSystem.Web/Controllers/DemoLoginController.cs`.
- [x] T019 [US1] Implement active-user resolver in `src/LeaveRequestSystem.Web/Services/CurrentUserService.cs` and update role-based navigation in `src/LeaveRequestSystem.Web/Views/Shared/_Layout.cshtml`.

**Checkpoint**: Actor context selection and role-driven navigation are functional.

---

## Phase 4: User Story 2 - Employee Apply Leave, My Requests, Cancel (Priority: P1)

**Goal**: Enable employee leave submission, scoped listing/filtering, and pending-only cancellation.

**Independent Test**: As employee, submit valid request, see it listed, filter by status/year, and cancel only own pending request.

- [x] T020 [US2] Create apply and list/filter view models with server-side validation attributes in `src/LeaveRequestSystem.Web/ViewModels/ApplyLeaveViewModel.cs` and `src/LeaveRequestSystem.Web/ViewModels/MyLeaveRequestsFilterViewModel.cs`.
- [x] T021 [US2] Add Apply GET/POST actions to `src/LeaveRequestSystem.Web/Controllers/LeaveRequestController.cs`.
- [x] T022 [US2] Implement leave creation rules (date order, inclusive day count, approved-overlap check, status Pending, timestamps) in `src/LeaveRequestSystem.Web/Services/LeaveRequestService.cs`.
- [x] T023 [US2] Render ModelState validation errors on apply form in `src/LeaveRequestSystem.Web/Views/LeaveRequest/Apply.cshtml`.
- [x] T024 [US2] Implement My Requests listing scoped to current employee in `src/LeaveRequestSystem.Web/Controllers/LeaveRequestController.cs`.
- [x] T025 [US2] Add Status/Year filter behavior in `src/LeaveRequestSystem.Web/Services/LeaveRequestService.cs` and `src/LeaveRequestSystem.Web/Views/LeaveRequest/My.cshtml`.
- [x] T026 [US2] Implement cancel action with owner + Pending checks and status update to Cancelled in `src/LeaveRequestSystem.Web/Controllers/LeaveRequestController.cs`.

**Checkpoint**: Employee leave lifecycle (submit/list/filter/cancel pending) is functional.

---

## Phase 5: User Story 3 - Manager Pending Approvals (Priority: P2)

**Goal**: Enable managers to process only direct-report pending requests with correct balance behavior.

**Independent Test**: As manager, view only direct-report pending requests; approve/reject with correct validation, decision metadata, and idempotency.

- [x] T027 [US3] Create manager approvals controller endpoint for pending list in `src/LeaveRequestSystem.Web/Controllers/ApprovalsController.cs`.
- [x] T028 [US3] Implement direct-report pending query (`Employee.ManagerId == current manager`) in `src/LeaveRequestSystem.Web/Services/ApprovalService.cs`.
- [x] T029 [US3] Implement approve action (pending/reporting checks, balance sufficiency, status/decision fields, UsedDays update) in `src/LeaveRequestSystem.Web/Controllers/ApprovalsController.cs` and `src/LeaveRequestSystem.Web/Services/ApprovalService.cs`.
- [x] T030 [US3] Implement reject action (pending/reporting checks, required note, status/decision fields, no balance mutation) in `src/LeaveRequestSystem.Web/Controllers/ApprovalsController.cs` and `src/LeaveRequestSystem.Web/Services/ApprovalService.cs`.
- [x] T031 [US3] Add idempotency guard to prevent double-application on repeated approve/reject submissions in `src/LeaveRequestSystem.Web/Services/ApprovalService.cs`.

**Checkpoint**: Manager approval/rejection flow is scoped, validated, and idempotent.

---

## Phase 6: User Story 4 - Leave Balance UI (Priority: P3)

**Goal**: Show current-year leave balances with correct used/remaining calculations.

**Independent Test**: As employee, view Entitlement/Used/Remaining and verify values reflect approved usage.

- [x] T032 [US4] Implement My Leave Balance action in `src/LeaveRequestSystem.Web/Controllers/LeaveBalanceController.cs`.
- [x] T033 [US4] Render EntitlementDays, UsedDays, RemainingDays and current-year behavior in `src/LeaveRequestSystem.Web/Views/LeaveBalance/My.cshtml` and `src/LeaveRequestSystem.Web/ViewModels/LeaveBalanceViewModel.cs`.

**Checkpoint**: Balance page correctly reflects persisted yearly balance state.

---

## Phase 7: Cross-Cutting Validation, Empty States, and UX

**Purpose**: Finalize user-facing feedback and consistent validation behavior across all flows.

- [x] T034 Add empty state messaging for no requests, no pending approvals, and missing-year balance behavior in `src/LeaveRequestSystem.Web/Views/LeaveRequest/My.cshtml`, `src/LeaveRequestSystem.Web/Views/Approvals/Pending.cshtml`, and `src/LeaveRequestSystem.Web/Views/LeaveBalance/My.cshtml`.
- [x] T035 Add consistent validation summary/error display across form views in `src/LeaveRequestSystem.Web/Views/Shared/_ValidationSummary.cshtml` and consuming views.

---

## Phase 8: Testing

**Purpose**: Validate core business rules and one end-to-end workflow.

- [x] T036 Create unit tests for date validation/day counting and overlap detection in `tests/LeaveRequestSystem.Web.UnitTests/LeaveRequestValidationTests.cs` and `tests/LeaveRequestSystem.Web.UnitTests/LeaveRequestOverlapTests.cs`.
- [x] T037 Create unit tests for status transitions and balance update rules in `tests/LeaveRequestSystem.Web.UnitTests/LeaveWorkflowRulesTests.cs`.
- [x] T038 Create flow test (submit -> approve -> verify status + balance) in `tests/LeaveRequestSystem.Web.IntegrationTests/SubmitApproveBalanceFlowTests.cs`, then run all test projects in a clean environment and require 100% pass.

---

## Phase 9: Finalization

**Purpose**: Complete verification, reproducibility checks, and handoff documentation.

- [x] T039 Run full verification checklist and mark statuses in `specs/001-define-leave-baseline/checklists/verification.md`.
- [x] T040 Clean naming/folder consistency and remove unused template pages in `src/LeaveRequestSystem.Web/Views/Home/Privacy.cshtml` and related scaffold files.
- [x] T041 Verify migrations can recreate database on a clean SQL Server database from `src/LeaveRequestSystem.Web/Migrations/`.
- [x] T042 Update setup and demo flow documentation in `README.md` (SQL Server setup, seeded users, Act-as steps, employee/manager walkthrough).

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)**: Starts immediately.
- **Phase 2 (Domain & Database Foundation)**: Depends on Phase 1 completion.
- **Phase 3 (US1)**: Depends on Phase 2 completion.
- **Phase 4 (US2)**: Depends on Phase 3 completion.
- **Phase 5 (US3)**: Depends on Phase 4 completion.
- **Phase 6 (US4)**: Depends on Phase 5 completion.
- **Phase 7 (Cross-Cutting UX)**: Depends on Phases 4-6 completion.
- **Phase 8 (Testing)**: Depends on Phases 4-7 completion.
- **Phase 9 (Finalization)**: Depends on Phase 8 completion.

### User Story Dependencies

- **US1 (P1)**: Requires foundational data model and seed users.
- **US2 (P1)**: Requires US1 current-user context and foundational data model.
- **US3 (P2)**: Requires US2 leave request submission flow and US1 context.
- **US4 (P3)**: Requires approval/cancellation outcomes from US2/US3 and persisted leave balances.

### Within Each User Story

- Establish ViewModels before controller actions.
- Implement service-layer business rules before view behavior finalization.
- Enforce role/ownership checks before marking story complete.

---

## Parallel Opportunities (Intentionally None)

This plan intentionally uses **no parallel tracks** to satisfy the single-developer sequential execution constraint.

### Sequential Execution Example: US1

`T016 -> T017 -> T018 -> T019`

### Sequential Execution Example: US2

`T020 -> T021 -> T022 -> T023 -> T024 -> T025 -> T026`

### Sequential Execution Example: US3

`T027 -> T028 -> T029 -> T030 -> T031`

### Sequential Execution Example: US4

`T032 -> T033`

---

## Implementation Strategy

### MVP First

1. Complete Phase 1 and Phase 2.
2. Complete US1 and US2 (Phases 3-4).
3. Validate employee flow end-to-end before manager features.

### Incremental Delivery

1. Add US3 manager approvals and validate decision/balance rules.
2. Add US4 balance page and verify data consistency.
3. Complete cross-cutting UX, tests, and finalization.

### Definition of Ready for Implementation

- `tasks.md` is fully ordered and dependency-aware.
- Every task references explicit files and can be completed in one focused work session.
- No task introduces out-of-scope features (Identity/JWT, email, weekend/holiday exclusions, raw SQL/stored procedures).
