# Verification Checklist: Leave Request & Approval System Baseline

**Purpose**: Validate whether the current specification and plan define objective, implementation-verifiable requirements for all requested verification areas.
**Created**: 2026-03-17
**Feature**: [spec.md](../spec.md)

**Status Key**: `[x]` = COMPLETE, `[ ]` = INCOMPLETE (based on specification/plan coverage)

## Requirement Completeness (Solution & Data Foundation)

- [x] CHK001 Are explicit requirements defined for successful Release-mode build criteria (not only run/build generally)? [Resolved, Plan §Phase 1] — COMPLETE
- [x] CHK002 Are target framework requirements explicitly defined for the MVC project as .NET 8? [Completeness, Plan §Phase 1] — COMPLETE
- [x] CHK003 Are connection-string presence and successful SQL Server connectivity requirements explicitly documented? [Completeness, Plan §Phase 1, Quickstart] — COMPLETE
- [x] CHK004 Are migration-from-scratch requirements explicitly defined (create/apply migrations to produce database)? [Completeness, Spec §FR-026, Plan §Phase 2] — COMPLETE
- [x] CHK005 Is SSMS visibility/inspection of resulting tables explicitly required? [Completeness, Spec §FR-026, Quickstart] — COMPLETE
- [x] CHK006 Are required persisted user fields explicitly defined (Id, Name, Email, Role, ManagerId)? [Completeness, Spec §FR-004, Data Model §User] — COMPLETE
- [x] CHK007 Is uniqueness of user email explicitly specified as a required constraint? [Completeness, Data Model §User, Plan §Phase 2] — COMPLETE
- [x] CHK008 Are leave request audit timestamp semantics fully specified with unambiguous CreatedAt/UpdatedAt equivalence? [Resolved, Data Model §LeaveRequest] — COMPLETE
- [x] CHK009 Are manager decision fields explicitly required (ApproverId, DecisionAt, DecisionNote with optional/required rules)? [Completeness, Spec §FR-011-FR-012, Data Model §LeaveRequest] — COMPLETE
- [x] CHK010 Are leave balance persisted fields clearly defined as `EntitlementDays`, `UsedDays`, and `RemainingDays`? [Completeness, Spec §FR-019, Data Model §LeaveBalance] — COMPLETE
- [x] CHK011 Is uniqueness for LeaveBalance by (EmployeeId, Year) explicitly required? [Completeness, Data Model §LeaveBalance] — COMPLETE
- [x] CHK012 Are deterministic seed-user requirements explicit (exactly 1 manager + 2 employees with ManagerId links)? [Completeness, Spec §FR-029, Data Model §Seed Baseline Data] — COMPLETE
- [x] CHK013 Is current-year leave-balance seeding for each seeded employee explicitly required? [Completeness, Spec §FR-030, Dependencies] — COMPLETE

## Requirement Clarity (Demo Login & Employee Flows)

- [x] CHK014 Is a Demo Login/Act-as dropdown requirement explicitly defined for seeded users? [Clarity, Spec §FR-001] — COMPLETE
- [x] CHK015 Is session/cookie persistence of selected user context explicitly defined? [Clarity, Spec §FR-002] — COMPLETE
- [x] CHK016 Is role determination from active user context explicitly defined for authorization decisions? [Clarity, Spec §FR-003] — COMPLETE
- [x] CHK017 Are manager-only page/action blocking requirements explicitly defined for employee context? [Coverage, User Story 1 Acceptance, Spec §FR-009] — COMPLETE
- [x] CHK018 Are employee-ownership restrictions explicitly defined so manager context cannot perform disallowed employee-owned actions? [Coverage, Spec §FR-008-FR-011] — COMPLETE
- [x] CHK019 Is the Apply Leave page reachability requirement explicitly defined (GET flow exists)? [Completeness, Spec §FR-023, Contracts §GET /LeaveRequests/Apply] — COMPLETE
- [x] CHK020 Is valid-submit behavior explicitly defined to create Pending leave requests? [Clarity, User Story 2 Scenario 1, Spec §FR-016] — COMPLETE
- [x] CHK021 Are invalid date-range validation outcomes explicitly defined with clear server-side error messaging? [Clarity, Spec §FR-013, Spec §FR-024] — COMPLETE
- [x] CHK022 Is overlap blocking scope explicitly defined against Approved requests only? [Clarity, Spec §FR-015, Clarifications] — COMPLETE
- [x] CHK023 Is employee request-list ownership scope explicitly defined (current employee only)? [Completeness, Spec §FR-007] — COMPLETE
- [x] CHK024 Are status/year filter requirements for My Leave Requests explicitly defined? [Completeness, Spec §FR-007] — COMPLETE
- [x] CHK024A Is cross-year request rejection explicitly defined for leave submission validation? [Completeness, Spec §FR-028, Data Model §LeaveRequest] — COMPLETE
- [x] CHK025 Is cancel behavior explicitly defined for own Pending request to transition to Cancelled? [Clarity, Spec §FR-008, Spec §FR-016] — COMPLETE
- [x] CHK026 Are cancel denials explicitly defined for non-owner and non-Pending conditions? [Coverage, Spec §FR-008, Spec §FR-017] — COMPLETE
- [x] CHK027 Is non-modification of balances on cancellation explicitly defined? [Consistency, Spec §FR-022, User Story 2 Scenario 5] — COMPLETE

## Requirement Consistency (Manager & Balance Rules)

- [x] CHK028 Is Pending Approvals page reachability for managers explicitly defined? [Completeness, Spec §FR-023, Contracts §GET /Approvals/Pending] — COMPLETE
- [x] CHK029 Is direct-report + Pending-only listing scope explicitly defined for manager approvals? [Consistency, Spec §FR-009, User Story 3 Scenario 1] — COMPLETE
- [x] CHK030 Are non-direct-report visibility/decision restrictions explicitly defined for manager actions? [Consistency, User Story 3 Scenario 4, Contracts §Approvals] — COMPLETE
- [x] CHK031 Are approval transition outcomes explicitly defined (Approved status + approver metadata capture)? [Consistency, Spec §FR-010-FR-012, Data Model §LeaveRequest] — COMPLETE
- [x] CHK032 Are rejection transition outcomes explicitly defined (Rejected status + approver metadata capture)? [Consistency, Spec §FR-011-FR-012] — COMPLETE
- [x] CHK033 Is rejection-note requirement explicitly defined and non-optional? [Clarity, Spec §FR-011, Edge Cases] — COMPLETE
- [x] CHK034 Is blocking of approve/reject on non-Pending requests explicitly defined? [Consistency, Spec §FR-016-FR-017] — COMPLETE
- [x] CHK035 Are balance-view requirements explicit for current year and Entitlement/Used/Remaining fields? [Completeness, User Story 4 Scenario 1, Spec §FR-023] — COMPLETE
- [x] CHK036 Is UsedDays increment behavior on approval explicitly defined by requested day count? [Consistency, Spec §FR-021, Data Model §LeaveBalance] — COMPLETE
- [x] CHK037 Is RemainingDays decrement behavior on approval explicitly defined? [Consistency, Spec §FR-021, Data Model §LeaveBalance] — COMPLETE
- [x] CHK038 Is insufficient-balance approval blocking explicitly defined? [Consistency, Spec §FR-020] — COMPLETE
- [x] CHK039 Is approval idempotency explicitly defined to prevent double-application of balance changes? [Consistency, Spec §FR-018, User Story 3 Scenario 5] — COMPLETE
- [x] CHK040 Is no-balance-change behavior for rejection explicitly defined? [Consistency, Spec §FR-022] — COMPLETE
- [x] CHK041 Is no-balance-change behavior for cancellation explicitly defined? [Consistency, Spec §FR-022] — COMPLETE

## Acceptance Criteria Quality (UI, Testing, Constraints, Docs)

- [x] CHK042 Are all required pages explicitly listed and required to be reachable in navigation? [Acceptance Criteria, Spec §FR-023, Plan §Phase 3/7] — COMPLETE
- [x] CHK043 Are server-side validation and visible ModelState error behaviors explicitly required for all forms? [Acceptance Criteria, Spec §FR-024, Plan §Phase 7] — COMPLETE
- [x] CHK044 Are empty-state requirements explicitly defined for no leave requests, no pending approvals, and missing selected-year balance handling? [Coverage, Plan §Phase 7, Contracts §Leave Balance] — COMPLETE
- [x] CHK045 Are unit-test requirements explicitly defined for date validation rules? [Acceptance Criteria, Constitution Alignment, Plan §Phase 8] — COMPLETE
- [x] CHK046 Are unit-test requirements explicitly defined for overlap detection rules? [Acceptance Criteria, Constitution Alignment, Plan §Phase 8] — COMPLETE
- [x] CHK047 Are unit-test requirements explicitly defined for status transition rules? [Acceptance Criteria, Constitution Alignment, Plan §Phase 8] — COMPLETE
- [x] CHK048 Are unit-test requirements explicitly defined for balance calculation/update rules? [Acceptance Criteria, Constitution Alignment, Plan §Phase 8] — COMPLETE
- [x] CHK049 Is at least one integration/service workflow test explicitly required for submit → approve → balance update? [Acceptance Criteria, Constitution Alignment, Plan §Phase 8] — COMPLETE
- [x] CHK050 Is a strict clean-environment pass criterion explicitly quantified for all test suites (beyond “run tests”)? [Resolved, Quickstart §Run tests, Plan §Phase 8] — COMPLETE
- [x] CHK051 Are no-Identity/JWT constraints explicitly documented for initial scope? [Constraints, Spec §FR-027, Plan §Scope Constraints] — COMPLETE
- [x] CHK052 Are no-email/notification constraints explicitly documented for initial scope? [Constraints, Spec §FR-027, Plan §Scope Constraints] — COMPLETE
- [x] CHK053 Are no-raw-SQL/stored-procedure constraints and LINQ query expectations explicitly documented? [Constraints, Spec §FR-025, Plan §Scope Constraints] — COMPLETE
- [x] CHK054 Is full database recreation from migrations + seed data explicitly required? [Non-Functional, Spec §FR-026, Plan §Phase 9] — COMPLETE
- [x] CHK055 Are README setup-step requirements explicitly defined (SQL Server, connection string, migrations)? [Documentation, Plan §Phase 9 Step 36] — COMPLETE
- [x] CHK056 Are README demo-user and Act-as usage requirements explicitly defined? [Documentation, Plan §Phase 9 Step 36] — COMPLETE
- [x] CHK057 Are README employee/manager reproducible flow steps explicitly defined? [Documentation, Plan §Phase 9 Step 36] — COMPLETE

## Notes

- This checklist validates requirement quality and implementation-verifiability of the written artifacts (`spec.md`, `plan.md`, `data-model.md`, `contracts`, `quickstart.md`).
- INCOMPLETE items identify requirement gaps/ambiguities to resolve before implementation verification.
- Final implementation validation completed on 2026-03-17: Release build passed, clean test run passed (`23/23`), and database recreation verified with `3` seeded users, `2` leave-balance rows, and `1` applied migration.
