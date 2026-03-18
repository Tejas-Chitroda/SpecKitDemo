# MVC Route Contracts: Leave Request & Approval System Baseline

## Contract Conventions
- Interaction model: server-rendered MVC actions with form posts.
- Active actor source: session-stored `UserId` resolved by `CurrentUser` service.
- Validation failures: return same view with `ModelState` errors.
- Authorization failures: deny action with HTTP 403.

## Demo Login

### GET /DemoLogin
- **Purpose**: Render Act-as selection page.
- **Actor**: Any demo user.
- **Response**: View with seeded users dropdown (name/email/role display).

### POST /DemoLogin/ActAs
- **Purpose**: Persist selected user context.
- **Form fields**:
  - `SelectedUserId` (required, int)
- **Validation**:
  - User id must exist in seeded/persisted users.
- **Success**:
  - Store selected user in session/cookie.
  - Redirect to role-appropriate landing page.

## Employee Leave Requests

### GET /LeaveRequests/Apply
- **Purpose**: Render apply leave form.
- **Actor**: Employee.
- **Response**: View with fields (`StartDate`, `EndDate`, `LeaveType`, `Reason`).

### POST /LeaveRequests/Apply
- **Purpose**: Submit leave request.
- **Actor**: Employee.
- **Form fields**:
  - `StartDate` (required)
  - `EndDate` (required)
  - `LeaveType` (required enum: `Annual|Sick|Unpaid`)
  - `Reason` (required, max 500)
- **Validation**:
  - `StartDate <= EndDate`
  - same calendar year only
  - overlap against existing approved requests only
- **Success**:
  - Persist request with `Status=Pending`, `RequestedDays` inclusive count.
  - Redirect to My Leave Requests.

### GET /LeaveRequests/My
- **Purpose**: Show employee requests with filtering.
- **Actor**: Employee.
- **Query params**:
  - `status` (optional)
  - `year` (optional)
- **Response**: List view scoped to current employee only.

### POST /LeaveRequests/{id}/Cancel
- **Purpose**: Cancel pending request.
- **Actor**: Employee.
- **Validation**:
  - request belongs to current employee
  - status is `Pending`
- **Success**:
  - set status `Cancelled`
  - no balance modification
  - redirect to My Leave Requests

## Manager Approvals

### GET /Approvals/Pending
- **Purpose**: List pending approvals for direct reports.
- **Actor**: Manager.
- **Response**: Requests where `Status=Pending` and employee `ManagerId=current manager id`.

### POST /Approvals/{id}/Approve
- **Purpose**: Approve pending leave request.
- **Actor**: Manager.
- **Form fields**:
  - `DecisionNote` (optional, max 500)
- **Validation**:
  - request in `Pending`
  - request employee is direct report
  - remaining yearly balance is sufficient
- **Success**:
  - set status `Approved`
  - set `ApproverId`, `DecisionAt`, optional note
  - update `LeaveBalance.UsedDays/RemainingDays` exactly once

### POST /Approvals/{id}/Reject
- **Purpose**: Reject pending leave request.
- **Actor**: Manager.
- **Form fields**:
  - `DecisionNote` (required, max 500)
- **Validation**:
  - request in `Pending`
  - request employee is direct report
  - rejection note required
- **Success**:
  - set status `Rejected`
  - set `ApproverId`, `DecisionAt`, required note
  - no balance modification

## Leave Balance

### GET /LeaveBalance/My
- **Purpose**: Show employee yearly balance summary.
- **Actor**: Employee.
- **Query params**:
  - `year` (optional, defaults to current year)
- **Response**:
  - If balance exists: show `EntitlementDays`, `UsedDays`, `RemainingDays`
  - If missing selected-year balance: show informational empty-state message

## Role/Scope Contract Rules
- Employees can access only their own leave requests and balances.
- Managers can act only on pending requests of direct reports.
- Manager pages are hidden/blocked for employee role; employee pages are hidden/blocked for manager-only actions.
