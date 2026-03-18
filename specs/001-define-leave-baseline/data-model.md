# Data Model: Leave Request & Approval System Baseline

## Enums

### UserRole
- `Employee`
- `Manager`

### LeaveType
- `Annual`
- `Sick`
- `Unpaid`

### LeaveRequestStatus
- `Pending`
- `Approved`
- `Rejected`
- `Cancelled`

## Entities

### User
- **Purpose**: Represents demo actors (employee/manager) and reporting hierarchy.
- **Fields**:
  - `Id` (int, PK)
  - `Name` (string, required, max 100)
  - `Email` (string, required, max 256, unique)
  - `Role` (enum `UserRole`, required)
  - `ManagerId` (int, nullable, FK -> `User.Id`)
- **Relationships**:
  - One manager -> many direct-report users via `ManagerId`
  - One user -> many submitted `LeaveRequest` records (`EmployeeId`)
  - One user -> many decided `LeaveRequest` records (`ApproverId`)
  - One user -> many `LeaveBalance` records
- **Validation rules**:
  - Manager users may have `ManagerId = null`
  - Employee users in seed data must reference an existing manager

### LeaveRequest
- **Purpose**: Tracks leave lifecycle from submission through decision/cancellation.
- **Fields**:
  - `Id` (int, PK)
  - `EmployeeId` (int, required, FK -> `User.Id`)
  - `ApproverId` (int, nullable, FK -> `User.Id`)
  - `StartDate` (date, required)
  - `EndDate` (date, required)
  - `LeaveType` (enum `LeaveType`, required)
  - `Reason` (string, required, max 500)
  - `Status` (enum `LeaveRequestStatus`, required)
  - `RequestedDays` (int, required)
  - `CreatedAt` (datetime, required)
  - `UpdatedAt` (datetime, required)
  - `DecisionNote` (string, nullable, max 500)
  - `DecisionAt` (datetime, nullable)
- **Validation rules**:
  - `StartDate <= EndDate`
  - `StartDate.Year == EndDate.Year` (cross-year requests blocked)
  - `RequestedDays = (EndDate - StartDate + 1)` inclusive calendar days
  - Overlap check blocks only overlaps against employee's `Approved` requests
  - `Reason` is required at submission
  - Rejection requires `DecisionNote`; approval note is optional
- **Behavioral constraints**:
  - Initial status on submit: `Pending`
  - Only `Pending` can transition to `Approved`, `Rejected`, or `Cancelled`
  - Terminal states cannot transition again

### LeaveBalance
- **Purpose**: Authoritative per-employee, per-year balance state.
- **Fields**:
  - `Id` (int, PK)
  - `EmployeeId` (int, required, FK -> `User.Id`)
  - `Year` (int, required)
  - `EntitlementDays` (int, required)
  - `UsedDays` (int, required)
  - `RemainingDays` (int, required)
- **Constraints**:
  - Unique composite index on (`EmployeeId`, `Year`)
  - `EntitlementDays >= 0`, `UsedDays >= 0`, `RemainingDays >= 0`
  - `RemainingDays = EntitlementDays - UsedDays`
- **Behavioral rules**:
  - Approval decrements `RemainingDays` and increments `UsedDays` exactly once
  - Reject/Cancel do not modify balance

## State Transitions

| Current Status | Action | New Status | Extra Rules |
|---|---|---|---|
| Pending | Approve | Approved | Must be direct-report request, balance sufficient, set `ApproverId` + `DecisionAt`, update `LeaveBalance` once |
| Pending | Reject | Rejected | Must be direct-report request, rejection note required, set `ApproverId` + `DecisionAt` |
| Pending | Cancel | Cancelled | Must be same employee owner |
| Approved | Any | Not allowed | No further transitions |
| Rejected | Any | Not allowed | No further transitions |
| Cancelled | Any | Not allowed | No further transitions |

## Idempotency Model
- Decision handlers re-check `Status == Pending` before applying updates.
- If a request is already terminal, decision action exits without balance modification.
- Balance updates and status changes execute within one transaction boundary.

## Seed Baseline Data
- Users:
  - 1 manager
  - 2 employees reporting to that manager (`ManagerId` set)
- Leave balances:
  - Current year rows for both employees
  - `EntitlementDays = 20`, `UsedDays = 0`, `RemainingDays = 20`

## Query Model (LINQ)
- Employee request list: filter by `EmployeeId`, `Status` (optional), `Year` (optional)
- Manager pending list: filter by `Status = Pending` and employee `ManagerId = current manager id`
- Balance view: filter by `EmployeeId` and selected/current `Year`
