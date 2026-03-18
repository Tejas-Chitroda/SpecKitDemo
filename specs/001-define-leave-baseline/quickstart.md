# Quickstart: Leave Request & Approval System Baseline

## Prerequisites
- .NET 8 SDK
- SQL Server instance (local or remote)
- SSMS for schema/data inspection

## 1) Configure database connection
1. Open `src/LeaveRequestSystem.Web/appsettings.json`.
2. Set `ConnectionStrings:DefaultConnection` to a valid SQL Server connection string.

## 2) Restore/build
1. From repository root, restore packages:
   - `dotnet restore`
2. Build solution:
   - `dotnet build`
3. Validate Release build:
   - `dotnet build -c Release`

## 3) Create or update database from migrations
1. If required, install EF CLI tool:
   - `dotnet tool install --global dotnet-ef`
2. Apply migrations:
   - `dotnet ef database update --project src/LeaveRequestSystem.Web --startup-project src/LeaveRequestSystem.Web`

## 4) Run application
1. Start web app:
   - `dotnet run --project src/LeaveRequestSystem.Web`
2. Open the local URL shown in terminal.

## 5) Demo login baseline
- Use Demo Login (Act-as) to select one seeded manager or one of two seeded employees.
- Seed baseline includes current-year balances with entitlement 20 days per employee.

## 6) Smoke test flows
1. Employee: submit valid leave request -> appears as `Pending` in My Leave Requests.
2. Employee: attempt invalid date or approved-overlap request -> validation error displayed.
3. Manager: open Pending Approvals -> see only direct-report pending requests.
4. Manager: approve pending request -> balance updates once.
5. Manager: reject pending request with required note -> no balance change.
6. Employee: cancel own pending request -> status becomes `Cancelled`.

## 7) Verify in SSMS
1. Connect to configured SQL Server database.
2. Confirm tables and seed data:
   - `Users`
   - `LeaveRequests`
   - `LeaveBalances`
3. Confirm approval/cancel actions produce expected persisted state.

## 8) Run tests
1. Clean build/test outputs to enforce clean-environment validation:
   - `dotnet clean`
2. Run all tests and require full pass:
   - `dotnet test`
1. Unit tests:
   - `dotnet test tests/LeaveRequestSystem.Web.UnitTests`
2. Integration/service-level tests:
   - `dotnet test tests/LeaveRequestSystem.Web.IntegrationTests`
