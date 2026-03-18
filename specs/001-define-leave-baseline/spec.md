# Feature Specification: Leave Request & Approval System Baseline

**Feature Branch**: `001-define-leave-baseline`  
**Created**: 2026-03-17  
**Status**: Draft  
**Input**: User description: "Declare the baseline functional and structural specification for the Leave Request & Approval System (ASP.NET Core MVC .NET 8), aligned with the established constitution."

## Clarifications

### Session 2026-03-17

- Q: What is the leave balance source of truth for MVP? → A: Use a persisted `LeaveBalance` table per employee/year with seeded entitlement; update `UsedDays` and `RemainingDays` exactly once on approval.
- Q: How are leave types modeled in MVP? → A: Use a fixed enum list in code: `Annual`, `Sick`, `Unpaid`.
- Q: What overlap scope is enforced at request creation? → A: Block overlaps against existing `Approved` requests only.
- Q: Can a single leave request span multiple years in MVP? → A: No. Cross-year requests are blocked with a validation error; users must submit separate requests per year.
- Q: What is the mandatory demo seed baseline? → A: Seed exactly 1 manager and 2 employees, and auto-seed current-year `LeaveBalance` with 20 entitlement days for each employee.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Select Demo User Context (Priority: P1)

As an internal demo user, I can choose a seeded user to act as so the system behaves according to that user's role and reporting hierarchy.

**Why this priority**: All remaining flows depend on a current actor context; without this, employee and manager paths cannot be demonstrated.

**Independent Test**: Can be fully tested by selecting different seeded users and verifying the role-specific pages and data scope switch accordingly.

**Acceptance Scenarios**:

1. **Given** a seeded user list is available, **When** a user is selected from Act-as, **Then** the selected user context is stored for the current browser session/cookie.
2. **Given** the current context is Employee, **When** the user navigates leave pages, **Then** only employee-allowed pages/actions are available.
3. **Given** the current context is Manager, **When** the user navigates manager approvals, **Then** only requests from direct reports are visible/actionable.

---

### User Story 2 - Submit and Manage Employee Leave Requests (Priority: P1)

As an employee, I can submit leave requests and view or cancel my own pending requests so I can manage planned time off.

**Why this priority**: Leave request submission and self-management are the core business value and MVP baseline.

**Independent Test**: Can be fully tested by acting as a seeded employee, creating valid/invalid requests, listing requests with filters, and cancelling an eligible pending request.

**Acceptance Scenarios**:

1. **Given** I am acting as an employee, **When** I submit a request with valid StartDate, EndDate, LeaveType, and required Reason, **Then** a new request is saved with Pending status.
2. **Given** I submit a request where StartDate is after EndDate, **When** validation runs, **Then** the request is rejected with a clear error and no state change.
3. **Given** I submit a request overlapping one of my Approved requests, **When** validation runs, **Then** the request is rejected with a clear overlap error.
4. **Given** I view My Leave Requests, **When** I apply status/year filters, **Then** only my requests matching the selected filters are shown.
5. **Given** I own a Pending request, **When** I cancel it, **Then** status changes to Cancelled and balance values remain unchanged.

---

### User Story 3 - Approve or Reject Direct-Report Requests (Priority: P2)

As a manager, I can process pending requests from my direct reports so leave decisions are made within reporting boundaries.

**Why this priority**: Approval workflow is essential for requests to affect balances and complete the business process.

**Independent Test**: Can be fully tested by acting as a seeded manager with direct reports, reviewing pending items, approving/rejecting valid items, and verifying forbidden actions are blocked.

**Acceptance Scenarios**:

1. **Given** I am acting as a manager, **When** I open Pending Approvals, **Then** I see only Pending requests from employees whose ManagerId equals my user id.
2. **Given** a direct report has a Pending request within remaining balance, **When** I approve it with or without note, **Then** status becomes Approved and balance is updated once.
3. **Given** a direct report has a Pending request, **When** I reject it without a note, **Then** the action is blocked with a clear validation error.
4. **Given** I attempt to decide a request outside my reporting hierarchy or not in Pending status, **When** I submit the action, **Then** the system denies the action with no state change.
5. **Given** I repeat the same approve/reject action for the same request, **When** the action is retried, **Then** no additional balance change is applied.

---

### User Story 4 - View Yearly Leave Balance (Priority: P3)

As an employee, I can see yearly leave entitlement, used days, and remaining days so I can plan requests before submitting.

**Why this priority**: Balance visibility improves decision-making and reduces invalid requests, but depends on request and approval workflows.

**Independent Test**: Can be fully tested by viewing balance before and after approval/rejection/cancellation events and confirming yearly totals remain consistent.

**Acceptance Scenarios**:

1. **Given** I am acting as an employee, **When** I open My Leave Balance for the current year, **Then** entitlement, used, and remaining values are shown.
2. **Given** an approval would exceed remaining days for the target year, **When** a manager tries to approve, **Then** approval is blocked and request remains Pending.
3. **Given** requests are Rejected or Cancelled, **When** I refresh balance, **Then** used and remaining values do not change due to those decisions.

### Edge Cases

- StartDate equals EndDate counts as 1 day and is valid.
- Requests spanning different calendar years are rejected in baseline scope; user must submit separate requests per year.
- Overlap with existing `Pending` requests is allowed in MVP baseline.
- Retried approve/reject submissions (double-click/reload/replay) do not apply duplicate balance changes.
- A manager with no direct reports sees an empty pending list and cannot act on any request.
- Changing Act-as user context immediately changes visible data scope and action permissions.
- Rejection requires a decision note; approval note remains optional.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST provide a Demo Login page or shared Act-as component that lists seeded users.
- **FR-002**: The selected Act-as user MUST be stored in browser session/cookie state and remain active until changed.
- **FR-003**: User context MUST resolve the selected user's role (Employee/Manager) and reporting relation for all data access rules.
- **FR-004**: Users MUST be persisted with Name, unique Email, Role, and nullable ManagerId.
- **FR-005**: Initial scope MUST use seeded users only, with no user creation/edit UI.
- **FR-006**: Employees MUST be able to create leave requests with StartDate, EndDate, LeaveType (fixed enum: `Annual`, `Sick`, `Unpaid`), and required Reason.
- **FR-007**: Employees MUST be able to view only their own leave requests and filter by Status and Year.
- **FR-008**: Employees MUST be able to cancel only their own requests that are in Pending status.
- **FR-009**: Managers MUST be able to view only Pending requests from direct reports (`ManagerId = current manager id`).
- **FR-010**: Managers MUST be able to approve only Pending direct-report requests with an optional decision note.
- **FR-011**: Managers MUST be able to reject only Pending direct-report requests and MUST provide a rejection note.
- **FR-012**: The system MUST record decision outcome metadata (approver and decision note) when a request is approved or rejected.
- **FR-013**: StartDate MUST be less than or equal to EndDate.
- **FR-014**: Requested leave days MUST be computed as inclusive calendar days (`EndDate - StartDate + 1`).
- **FR-015**: An employee MUST NOT be allowed to create a request overlapping any of their Approved requests; overlap with Pending requests remains allowed in MVP baseline.
- **FR-016**: Valid status transitions MUST be limited to Pending → Approved, Pending → Rejected, and Pending → Cancelled.
- **FR-017**: Approved, Rejected, and Cancelled requests MUST NOT transition to any other status.
- **FR-018**: Approve/reject actions MUST be idempotent so repeated submissions do not apply balance changes more than once.
- **FR-019**: Leave balances MUST be persisted in a `LeaveBalance` table by employee and calendar year, with `EntitlementDays`, `UsedDays`, and `RemainingDays` as the authoritative source for balance checks.
- **FR-020**: Approval MUST be blocked when requested days exceed the employee's remaining yearly balance.
- **FR-021**: `LeaveBalance.UsedDays` and `LeaveBalance.RemainingDays` MUST update exactly once when a request changes from Pending to Approved.
- **FR-022**: Balance values MUST NOT change when a request is Rejected or Cancelled.
- **FR-023**: Required UI pages MUST include Demo Login, Apply Leave, My Leave Requests, My Leave Balance, and Manager Pending Approvals.
- **FR-024**: Forms MUST enforce server-side validation and display clear validation errors to users.
- **FR-025**: List/report queries and filtering logic MUST be implemented using LINQ.
- **FR-026**: Database schema and baseline data MUST be reproducible from EF Core Code First migrations and seed data, and inspectable in SQL Server via SSMS.
- **FR-027**: Initial scope MUST exclude real authentication frameworks (Identity/JWT), email notifications, and holiday/weekend exclusion logic.
- **FR-028**: A leave request MUST be contained within a single calendar year; cross-year requests MUST be rejected with a validation error.
- **FR-029**: Demo seed data MUST include exactly 1 manager and 2 employees with valid reporting links (`ManagerId`) for both employees.
- **FR-030**: Demo seed data MUST auto-create current-year `LeaveBalance` rows for each seeded employee with `EntitlementDays = 20` before any leave workflow is executed.
- **FR-031**: The solution MUST build successfully in Release configuration (`dotnet build -c Release`) before implementation is considered complete.

### Constitution Alignment *(mandatory)*

- Demo Login behavior is in scope and explicitly defines session/cookie-based user context switching for seeded users.
- Leave overlap, yearly balance, pending-only transitions, and decision idempotency are explicitly defined as enforceable business rules.
- Reporting and list/filter behavior are in scope via employee/manager pages and status/year filters with LINQ-backed query requirements.
- Test evidence required by this baseline includes unit coverage for date validation, overlap detection, status transitions, and balance calculations, plus at least one submit → approve/reject → balance workflow test.

### Assumptions

- MVP uses a fixed annual entitlement of 20 days per employee per year, seeded in baseline data.
- All leave types consume the same yearly entitlement pool in MVP; type-specific quotas are a future enhancement.
- Leave requests are required to stay within a single calendar year; cross-year requests are validated and rejected.
- Dates are treated as local calendar dates (no time-of-day component).

### Dependencies

- Seed data includes exactly 1 manager and 2 employees with valid `ManagerId` links from each employee to the manager.
- Current-year leave balances are auto-seeded for both employees with 20 entitlement days each.
- A reachable SQL Server environment is required for migration-based initialization and SSMS inspection.

### Key Entities *(include if feature involves data)*

- **User**: Represents an employee or manager. Attributes: Id, Name, Email (unique), Role, ManagerId (nullable). Relationship: one manager to many employees.
- **LeaveRequest**: Represents a submitted leave request. Attributes: Id, EmployeeId, StartDate, EndDate, LeaveType (`Annual` | `Sick` | `Unpaid`), Reason, Status, CreatedAt, UpdatedAt, DecisionNote (nullable), ApproverId (nullable), DecisionAt (nullable), RequestedDays.
- **LeaveBalance**: Represents yearly leave totals per employee and is the authoritative balance source. Attributes: Id, EmployeeId, Year, EntitlementDays, UsedDays, RemainingDays.
- **LeaveRequestDecision (optional)**: Represents auditable decision events without changing core workflow semantics.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: In UAT with seeded users, at least 90% of participants can select an Act-as user and submit a valid leave request in under 2 minutes without assistance.
- **SC-002**: 100% of attempts to view or decide requests outside allowed ownership/reporting scope are blocked.
- **SC-003**: 100% of invalid submissions for date order, overlap, status transition, and missing rejection note are rejected with clear server-side validation messages.
- **SC-004**: For approved requests in a verification sample, 100% of remaining balance values match entitlement minus approved inclusive days for the employee-year.
- **SC-005**: Replaying the same approve/reject action up to three times results in no more than one effective balance update.
- **SC-006**: From a clean database, migrations and seed data can initialize the system for end-to-end demo flows, and seeded data is visible in SQL Server via SSMS.
