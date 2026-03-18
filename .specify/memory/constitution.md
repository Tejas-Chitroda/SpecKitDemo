<!--
Sync Impact Report
- Version change: 0.0.0-template → 1.0.0
- Modified principles:
	- Placeholder Principle 1 → I. ASP.NET Core MVC + EF Core Code First (Non-Negotiable)
	- Placeholder Principle 2 → II. Demo Identity and Reporting Boundaries
	- Placeholder Principle 3 → III. Leave Domain Integrity and Lifecycle Enforcement
	- Placeholder Principle 4 → IV. Deterministic Workflow and Idempotent Manager Decisions
	- Placeholder Principle 5 → V. Reproducibility, Query Discipline, and Test Evidence
- Added sections: None (filled existing template sections)
- Removed sections: None
- Templates requiring updates:
	- ✅ updated .specify/templates/plan-template.md
	- ✅ updated .specify/templates/spec-template.md
	- ✅ updated .specify/templates/tasks-template.md
	- ✅ checked .specify/templates/commands/ (no command markdown files present)
	- ✅ checked .github/prompts/speckit.constitution.prompt.md (no changes required)
	- ✅ checked .github/prompts/speckit.plan.prompt.md (no changes required)
	- ✅ checked .github/prompts/speckit.specify.prompt.md (no changes required)
	- ✅ checked .github/prompts/speckit.tasks.prompt.md (no changes required)
	- ✅ checked .github/prompts/speckit.implement.prompt.md (no changes required)
	- ✅ checked .github/prompts/speckit.clarify.prompt.md (no changes required)
	- ✅ checked .github/prompts/speckit.checklist.prompt.md (no changes required)
	- ✅ checked .github/prompts/speckit.analyze.prompt.md (no changes required)
	- ✅ checked .github/prompts/speckit.taskstoissues.prompt.md (no changes required)
- Follow-up TODOs: None
-->

# Leave Request & Approval System Constitution

## Core Principles

### I. ASP.NET Core MVC + EF Core Code First (Non-Negotiable)
All application features MUST be implemented in ASP.NET Core MVC on .NET 8 using
Controllers, Views, and Models/ViewModels with clear layer separation. Persistence MUST use
Entity Framework Core Code First with SQL Server and reproducible migrations. Raw SQL,
stored procedures, SPA frameworks, Blazor, and Angular are out of scope for this project.
Demo seed data MUST be supported to keep workflows demonstrable end-to-end.

Rationale: A single architectural baseline keeps the demo consistent, maintainable, and
teachable while avoiding divergent implementation styles.

### II. Demo Identity and Reporting Boundaries
The system is a single-tenant internal demo and MUST persist users in the database with
`Role` (Employee or Manager) and nullable `ManagerId` relationships. The UI MUST provide an
Act-as dropdown for seeded users, and the selected user MUST be stored in session or cookie
state for the current browser. Data access MUST be constrained by domain rules: employees may
only access their own requests and balances; managers may only act on direct reports where
`ManagerId` equals the current manager id.

Rationale: Demo login is intentionally simple, but authorization boundaries remain explicit and
verifiable through data rules.

### III. Leave Domain Integrity and Lifecycle Enforcement
Leave balances MUST be evaluated per calendar year, and balances reset by year. Each leave
request MUST belong to exactly one employee and exactly one leave type, and MUST store
inclusive `StartDate`/`EndDate` values where `StartDate <= EndDate`. Request status transitions
MUST follow a strict state machine: `Pending → Approved | Rejected | Cancelled`. Only
`Pending` requests may transition; terminal states MUST NOT transition again. Persisted data is
the single source of truth for balances and usage; in-memory calculations may cache results but
MUST NOT replace persisted truth.

Rationale: These constraints preserve deterministic business behavior and prevent hidden state
drift.

### IV. Deterministic Workflow and Idempotent Manager Decisions
Employees MUST be able to create leave requests, view their own requests, and cancel only their
own `Pending` requests. Managers MUST be able to view `Pending` requests from direct reports and
approve or reject only those requests, with an optional note. Approve/reject actions MUST be
idempotent so repeated submissions do not re-apply balance effects. An employee MUST NOT create
requests overlapping existing `Approved` requests. Approval MUST fail if approving would exceed
the employee’s remaining yearly balance.

Rationale: Deterministic workflows keep outcomes stable under retries and prevent accidental
double updates.

### V. Reproducibility, Query Discipline, and Test Evidence
Reporting and list/filter behavior MUST be implemented with LINQ, not raw SQL. The database
state MUST be fully reproducible via EF Core migrations and deterministic seed data viewable in
SSMS. Server-side validation MUST surface clear form errors. Business logic MUST be covered by
unit tests for date validation, overlap detection, status transitions, and balance calculations.
At least one integration-level or service-level test MUST verify submit → approve/reject →
balance update behavior.

Rationale: Reproducibility and test evidence are required for a reliable demo and safe
iteration.

## Scope and UX Constraints

- In-scope features for initial delivery are limited to leave request submission, pending-only
	cancellation, manager approve/reject, leave balance viewing, and basic list filtering by
	status/year.
- Out of scope for initial delivery: real auth frameworks (Identity/JWT), email delivery,
	holiday/weekend exclusion logic, and non-MVC front-end architectures.
- Required pages are Demo Login (Act-as), Apply Leave, My Leave Requests, My Leave Balance,
	and Manager Pending Approvals.
- UI MUST remain clean, minimal, and desktop-first; server-side validation is mandatory.

## Development Workflow and Quality Gates

- Every feature spec, plan, and task list MUST include a constitution check before
	implementation begins.
- Pull requests MUST reference which principles are impacted and MUST include evidence for data
	rule enforcement and test results.
- Features that change domain rules (status transitions, overlap, balance, reporting boundaries)
	MUST update associated unit tests and, when workflow behavior changes, update the
	integration/service flow test.
- A feature is not done until it can run end-to-end using Code First migrations only and the
	resulting data is inspectable in SQL Server via SSMS.

## Governance

This constitution overrides conflicting local conventions for this repository.

Amendment Process:
- Any amendment MUST be proposed in writing with affected principles, rationale, and impacted
	templates.
- Amendments MUST update `.specify/memory/constitution.md` and synchronize impacted templates
	before merge.
- Amendment approval requires explicit maintainer sign-off in the associated change.

Versioning Policy:
- Versioning follows semantic versioning for governance documents.
- MAJOR: backward-incompatible principle removals or redefinitions.
- MINOR: new principle/section or materially expanded mandatory guidance.
- PATCH: wording clarifications, typo fixes, or non-semantic refinements.

Compliance Review Expectations:
- Each plan MUST pass Constitution Check gates before Phase 0/1 work.
- Each task list MUST include mandatory testing and migration/seed reproducibility tasks when
	domain or data behavior changes.
- Reviewers MUST block merges that violate non-negotiable rules in Core Principles.

**Version**: 1.0.0 | **Ratified**: 2026-03-17 | **Last Amended**: 2026-03-17
