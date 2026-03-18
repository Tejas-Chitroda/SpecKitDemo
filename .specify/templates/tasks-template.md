---

description: "Task list template for feature implementation"
---

# Tasks: [FEATURE NAME]

**Input**: Design documents from `/specs/[###-feature-name]/`
**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

**Tests**: Tests are MANDATORY for business logic. Every feature touching domain behavior MUST include unit tests, and workflow-impacting features MUST include at least one integration-level or service-level end-to-end test.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

- **ASP.NET Core MVC app**: `src/[AppName]/Controllers/`, `Views/`, `Models/`, `ViewModels/`, `Services/`, `Data/`
- **Migrations**: `src/[AppName]/Migrations/`
- **Tests**: `tests/[AppName].UnitTests/`, `tests/[AppName].IntegrationTests/` (or equivalent)
- Paths shown below are examples - adjust to the concrete structure from `plan.md`

<!-- 
  ============================================================================
  IMPORTANT: The tasks below are SAMPLE TASKS for illustration purposes only.
  
  The /speckit.tasks command MUST replace these with actual tasks based on:
  - User stories from spec.md (with their priorities P1, P2, P3...)
  - Feature requirements from plan.md
  - Entities from data-model.md
  - Endpoints from contracts/
  
  Tasks MUST be organized by user story so each story can be:
  - Implemented independently
  - Tested independently
  - Delivered as an MVP increment
  
  DO NOT keep these sample tasks in the generated tasks.md file.
  ============================================================================
-->

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [ ] T001 Create project structure per implementation plan
- [ ] T002 Initialize [language] project with [framework] dependencies
- [ ] T003 [P] Configure linting and formatting tools

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

Examples of foundational tasks (adjust based on your project):

- [ ] T004 Setup EF Core DbContext, baseline entities, and initial SQL Server migration
- [ ] T005 [P] Seed demo users (Employee/Manager), reporting links (`ManagerId`), leave types, and yearly balances
- [ ] T006 [P] Implement demo Act-as login flow and session/cookie user context
- [ ] T007 Implement data-scope enforcement (employee self-only, manager direct-reports only)
- [ ] T008 Implement status-transition and idempotency safeguards in service layer
- [ ] T009 Configure shared server-side validation and form error display conventions

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 1 - [Title] (Priority: P1) 🎯 MVP

**Goal**: [Brief description of what this story delivers]

**Independent Test**: [How to verify this story works on its own]

### Tests for User Story 1 (MANDATORY) ⚠️

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [ ] T010 [P] [US1] Unit tests for affected domain rules (date/overlap/status/balance) in tests/[AppName].UnitTests/
- [ ] T011 [P] [US1] Service-level or integration-level flow test for submit → approve/reject → balance outcome in tests/[AppName].IntegrationTests/

### Implementation for User Story 1

- [ ] T012 [P] [US1] Create/update entity and view model classes in src/[AppName]/Models/ and src/[AppName]/ViewModels/
- [ ] T013 [P] [US1] Add EF Core mapping and migration updates in src/[AppName]/Data/ and src/[AppName]/Migrations/
- [ ] T014 [US1] Implement business rule service logic in src/[AppName]/Services/[Feature]Service.cs (depends on T012, T013)
- [ ] T015 [US1] Implement MVC controller actions and views in src/[AppName]/Controllers/ and src/[AppName]/Views/
- [ ] T016 [US1] Add server-side validation and user-visible error messaging
- [ ] T017 [US1] Add LINQ-based query/filter logic for user story 1 list/report behavior

**Checkpoint**: At this point, User Story 1 should be fully functional and testable independently

---

## Phase 4: User Story 2 - [Title] (Priority: P2)

**Goal**: [Brief description of what this story delivers]

**Independent Test**: [How to verify this story works on its own]

### Tests for User Story 2 (MANDATORY for impacted rules) ⚠️

- [ ] T018 [P] [US2] Unit tests for US2 domain-rule changes in tests/[AppName].UnitTests/
- [ ] T019 [P] [US2] Service-level or integration-level test for US2 user journey in tests/[AppName].IntegrationTests/

### Implementation for User Story 2

- [ ] T020 [P] [US2] Create/update model/viewmodel components in src/[AppName]/Models/ and src/[AppName]/ViewModels/
- [ ] T021 [US2] Implement service updates in src/[AppName]/Services/
- [ ] T022 [US2] Implement controller/view updates in src/[AppName]/Controllers/ and src/[AppName]/Views/
- [ ] T023 [US2] Integrate with existing user story components while preserving scope boundaries

**Checkpoint**: At this point, User Stories 1 AND 2 should both work independently

---

## Phase 5: User Story 3 - [Title] (Priority: P3)

**Goal**: [Brief description of what this story delivers]

**Independent Test**: [How to verify this story works on its own]

### Tests for User Story 3 (MANDATORY for impacted rules) ⚠️

- [ ] T024 [P] [US3] Unit tests for US3 domain-rule changes in tests/[AppName].UnitTests/
- [ ] T025 [P] [US3] Service-level or integration-level test for US3 user journey in tests/[AppName].IntegrationTests/

### Implementation for User Story 3

- [ ] T026 [P] [US3] Create/update model/viewmodel components in src/[AppName]/Models/ and src/[AppName]/ViewModels/
- [ ] T027 [US3] Implement service updates in src/[AppName]/Services/
- [ ] T028 [US3] Implement controller/view updates in src/[AppName]/Controllers/ and src/[AppName]/Views/

**Checkpoint**: All user stories should now be independently functional

---

[Add more user story phases as needed, following the same pattern]

---

## Phase N: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories

- [ ] TXXX [P] Documentation updates in docs/
- [ ] TXXX Code cleanup and refactoring
- [ ] TXXX Performance and query-shape review for LINQ-based reporting paths
- [ ] TXXX [P] Additional unit tests for changed rules and edge cases
- [ ] TXXX Constitution scope-compliance review (no out-of-scope additions)
- [ ] TXXX Run quickstart.md validation

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Stories (Phase 3+)**: All depend on Foundational phase completion
  - User stories can then proceed in parallel (if staffed)
  - Or sequentially in priority order (P1 → P2 → P3)
- **Polish (Final Phase)**: Depends on all desired user stories being complete

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Foundational (Phase 2) - No dependencies on other stories
- **User Story 2 (P2)**: Can start after Foundational (Phase 2) - May integrate with US1 but should be independently testable
- **User Story 3 (P3)**: Can start after Foundational (Phase 2) - May integrate with US1/US2 but should be independently testable

### Within Each User Story

- Required tests MUST be written and FAIL before implementation
- Models before services
- Services before endpoints
- Core implementation before integration
- Story complete before moving to next priority

### Parallel Opportunities

- All Setup tasks marked [P] can run in parallel
- All Foundational tasks marked [P] can run in parallel (within Phase 2)
- Once Foundational phase completes, all user stories can start in parallel (if team capacity allows)
- All tests for a user story marked [P] can run in parallel
- Models within a story marked [P] can run in parallel
- Different user stories can be worked on in parallel by different team members

---

## Parallel Example: User Story 1

```bash
# Launch all tests for User Story 1 together (if tests requested):
Task: "Contract test for [endpoint] in tests/contract/test_[name].py"
Task: "Integration test for [user journey] in tests/integration/test_[name].py"

# Launch all models for User Story 1 together:
Task: "Create [Entity1] model in src/models/[entity1].py"
Task: "Create [Entity2] model in src/models/[entity2].py"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL - blocks all stories)
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: Test User Story 1 independently
5. Deploy/demo if ready

### Incremental Delivery

1. Complete Setup + Foundational → Foundation ready
2. Add User Story 1 → Test independently → Deploy/Demo (MVP!)
3. Add User Story 2 → Test independently → Deploy/Demo
4. Add User Story 3 → Test independently → Deploy/Demo
5. Each story adds value without breaking previous stories

### Parallel Team Strategy

With multiple developers:

1. Team completes Setup + Foundational together
2. Once Foundational is done:
   - Developer A: User Story 1
   - Developer B: User Story 2
   - Developer C: User Story 3
3. Stories complete and integrate independently

---

## Notes

- [P] tasks = different files, no dependencies
- [Story] label maps task to specific user story for traceability
- Each user story should be independently completable and testable
- Verify required tests fail before implementing
- Commit after each task or logical group
- Stop at any checkpoint to validate story independently
- Avoid: vague tasks, same file conflicts, cross-story dependencies that break independence
