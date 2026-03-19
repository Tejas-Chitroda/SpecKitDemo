# Leave Request & Approval System

ASP.NET Core MVC (.NET 8) demo application for employee leave submission and manager approval, backed by EF Core Code First and SQL Server.

## Stack

- ASP.NET Core MVC on .NET 8
- EF Core 8 with SQL Server
- Session-based demo login (Act-as seeded users)
- xUnit unit and integration tests

## Solution Structure

- `LeaveRequestSystem.sln`
- `src/LeaveRequestSystem.Web`
- `tests/LeaveRequestSystem.Web.UnitTests`
- `tests/LeaveRequestSystem.Web.IntegrationTests`

## Prerequisites

- .NET 8 SDK
- SQL Server or LocalDB
- SSMS for schema/data inspection

## Configuration

Update `src/LeaveRequestSystem.Web/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=LeaveRequestSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

The default configuration targets LocalDB on Windows.

## Restore and Build

```powershell
dotnet restore
dotnet build LeaveRequestSystem.sln -c Release
```

## Database Setup

Generate or apply migrations from the existing migration set:

```powershell
dotnet ef database update --project src/LeaveRequestSystem.Web --startup-project src/LeaveRequestSystem.Web
```

The application also runs migrations and seed initialization on startup.

## Run the Application

```powershell
dotnet run --project src/LeaveRequestSystem.Web
```

Open the local URL printed in the terminal.

## Seeded Demo Users

- Manager: `manager@demo.local`
- Employee: `employee.one@demo.local`
- Employee: `employee.two@demo.local`

The seeded baseline also creates current-year leave balances for both employees:

- `EntitlementDays = 40`
- `UsedDays = 0`
- `RemainingDays = 40`

Per-type yearly quotas:

- `Planned = 15`
- `Sick = 5`
- `Unpaid = 20`

## Demo Flow

### Employee flow

1. Open `Demo Login` and select an employee.
2. Open `Apply Leave` and submit a valid request.
3. Open `My Requests` to review status and filter by year or status.
4. Cancel a pending request if needed.
5. Open `My Balance` to view the yearly balance.

### Manager flow

1. Switch to the manager user from `Demo Login`.
2. Open `Pending Approvals`.
3. Approve a pending request with an optional note, or reject it with a required note.
4. Switch back to the employee and verify the updated request status and balance.

## Validation Rules

- `StartDate` must be on or before `EndDate`
- Past-date requests are allowed only for `Sick` leave; `Planned` and `Unpaid` must start on or after the current date
- Requests must stay within a single calendar year
- Requested days are inclusive calendar days
- New requests cannot overlap existing approved requests for the same employee
- Only pending requests can be approved, rejected, or cancelled
- Only managers can act on direct reports
- Leave type quotas are enforced: `Planned <= 15`, `Sick <= 5`, `Unpaid <= 20` days per year
- Approval updates balance exactly once
- Rejection and cancellation do not change balances

## Testing

Run all tests:

```powershell
dotnet clean LeaveRequestSystem.sln
dotnet test LeaveRequestSystem.sln
```

Run test projects individually:

```powershell
dotnet test tests/LeaveRequestSystem.Web.UnitTests
dotnet test tests/LeaveRequestSystem.Web.IntegrationTests
```

## SQL Server Verification

After running the app or applying migrations, verify these tables in SSMS:

- `Users`
- `LeaveRequests`
- `LeaveBalances`
- `__EFMigrationsHistory`

You should see one manager, two employees, and current-year balance rows for both employees.
