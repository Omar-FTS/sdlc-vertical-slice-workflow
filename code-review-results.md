# Code review — T-001 repo & .NET solution scaffold

Reviewed the uncommitted working-tree scaffold (78 files, ~2578 insertions) against `main`.
HEAD == main, so the change under review is the untracked scaffold, inspected directly.

- **Standards axis:** webapp-vertical-slice architecture skill + Fowler refactoring-smell baseline. No `AGENTS.md`/`CLAUDE.md`/`CODING_STANDARDS.md` exist in the repo.
- **Spec axis:** ticket T-001 (repo & solution scaffold), all six acceptance criteria.

Two blind sub-agents ran per axis; every candidate finding was confidence-scored (0–100) and everything below 75 dropped.

## Standards axis — 0 blocking, 3 judgement

1. **[JUDGEMENT]** `QueryManager<T>` passes `CancellationToken` only to `CreateOpenConnectionAsync`; the actual Dapper calls (`QuerySingleOrDefaultAsync`, `QueryAsync`, `ExecuteScalarAsync`, `ExecuteAsync`) receive no token, so a cancelled request still runs the command to completion. Dapper honours cancellation only via `new CommandDefinition(sql, param, cancellationToken: ct)`. (smell/best-practice: CancellationToken flow) — `src/D365Sync.Api/Infrastructure/Sql/QueryManager.cs:22`
2. **[JUDGEMENT]** `QueueWorkerBase.ExecuteAsync` loops with no per-iteration `try/catch`: any exception escaping `ProcessMessageAsync` faults the `BackgroundService` task and terminates the worker silently (and the loop has no delay/backoff). This is the base every queue worker (fan-out, drain, backstops — T-059+) will inherit, so the defect propagates. No live caller yet; harden before workers land. (smell: latent robustness defect in shared base) — `src/D365Sync.Api/Infrastructure/Hosting/QueueWorkerBase.cs:19`
3. **[JUDGEMENT]** Architecture rule (f) contains a dead assertion: `otherTypesReferencingEmitterInterface.Should().NotBeNull()` can never fail (a LINQ `Where` result is never null) and the `.AreNotClasses().Or().AreClasses()` selector matches everything. Only the `ContainSingle(t => t == typeof(TelemetryEmitter))` line has teeth. The rule passes vacuously now (as the spec requires) but the second block will never enforce "sole caller" even after telemetry lands. (smell: dead / misleading test assertion) — `tests/D365Sync.ArchitectureTests/BoundaryRuleTests.cs:132`

## Spec axis — no findings

Ticket T-001 was located and every acceptance criterion checked. All six pass:
- **AC1** build/test green — not run here (CI); no code-level blocker found.
- **AC3** layout — all 10 Feature slices, `SyncStore/Models/{Enums,Constants,Extensions}`, all 6 `Contracts/` types, all 8 `Infrastructure/` folders, `Exceptions/`, `src/Database/Migrations`, three test projects, `infra`/`pipelines`/`docs`/`payloads`/`dataverse`, `config/error-mapping.json` (`{}` stub). `docs/` has PRD + OpenAPI; `payloads/` has all 7. README documents the data-access decision rule.
- **AC4** `AddTransient(typeof(IQueryManager<>), typeof(QueryManager<>))` open-generic; `AppException`/`ValidationException`/`ModelNotFoundException`; `ExceptionHandlingMiddleware` emits RFC 9457 `Problem` (type/title/status/detail), not `ApiResponse`; `ProblemModelStateResponseFactory` wired for validation 400s.
- **AC5** `AddApiVersioning` extension exists and is called from `Program.cs`; URL-segment scheme, v1 default; `PingController` resolves under `api/v{version:apiVersion}`.
- **AC6** all six boundary rules present ((e)/(f) vacuous as specified).

Enumerated-but-not-gated Setup extensions `AddRateLimiting`/`AddDataverseClients` are absent, but no acceptance criterion requires them and both are later-ticket concerns — dropped below the confidence threshold rather than raised.

## Most significant
- **Standards:** `QueueWorkerBase` swallows no exceptions — a faulting `ProcessMessageAsync` will silently kill any inheriting worker; fix the base before worker tickets build on it.
- **Spec:** none — all six acceptance criteria are met.
