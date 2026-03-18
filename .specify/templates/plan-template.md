# Implementation Plan: [FEATURE]

**Branch**: `[###-feature-name]` | **Date**: [DATE] | **Spec**: [link]
**Input**: Feature specification from `/specs/[###-feature-name]/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

[Extract from feature spec: primary requirement + technical approach from research]

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: C# 12 / .NET 8 (ASP.NET Core MVC)  
**Primary Dependencies**: ASP.NET Core MVC, Entity Framework Core, EF Core SQL Server provider  
**Storage**: SQL Server via EF Core Code First migrations  
**Testing**: .NET unit/integration test stack (xUnit recommended)  
**Target Platform**: Internal demo web app (desktop-first browser)
**Project Type**: Server-rendered MVC web application  
**Performance Goals**: Correctness and deterministic workflow behavior for demo usage  
**Constraints**: No SPA/Blazor/Angular, no raw SQL/stored procedures, calendar-day leave counting, single-tenant demo login  
**Scale/Scope**: Employee/Manager leave request and approval flows with yearly balances

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [ ] Architecture gate: Plan uses ASP.NET Core MVC (.NET 8) with explicit Controller/View/Model (or ViewModel) responsibilities.
- [ ] Data gate: Plan uses EF Core Code First migrations with SQL Server and avoids raw SQL/stored procedures.
- [ ] Identity/reporting gate: Plan includes demo Act-as login using persisted users (`Role`, nullable `ManagerId`) and enforces employee/self + manager/direct-report data boundaries.
- [ ] Domain rules gate: Plan enforces `StartDate <= EndDate`, inclusive calendar-day counting, approved-overlap prevention, yearly balance checks on approval, and strict pending-only status transitions.
- [ ] Workflow/idempotency gate: Plan defines idempotent approve/reject behavior and pending-only cancel behavior.
- [ ] UI gate: Plan includes Demo Login, Apply Leave, My Leave Requests, My Leave Balance, and Manager Pending Approvals, with server-side validation feedback.
- [ ] Quality gate: Plan requires LINQ-based reporting, reproducible migrations + seed data, mandatory unit tests (date/overlap/status/balance), and at least one submit → approve/reject → balance integration/service test.

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
# [REMOVE IF UNUSED] Option 1: Single project (DEFAULT)
src/
├── models/
├── services/
├── cli/
└── lib/

tests/
├── contract/
├── integration/
└── unit/

# [REMOVE IF UNUSED] Option 2: Web application (when "frontend" + "backend" detected)
backend/
├── src/
│   ├── models/
│   ├── services/
│   └── api/
└── tests/

frontend/
├── src/
│   ├── components/
│   ├── pages/
│   └── services/
└── tests/

# [REMOVE IF UNUSED] Option 3: Mobile + API (when "iOS/Android" detected)
api/
└── [same as backend above]

ios/ or android/
└── [platform-specific structure: feature modules, UI flows, platform tests]
```

**Structure Decision**: [Document the selected structure and reference the real
directories captured above]

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |
