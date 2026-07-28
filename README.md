# D365Sync

D365Sync is a mobile-backend for a Dynamics 365 CE fleet of devices. One ASP.NET Core web host (`D365Sync.Api`)
serves three flows in-process:

1. **Device sync** — devices pull an initial snapshot and then delta-sync via a server-side change feed.
2. **SSE doorbell** — a live event stream nudges a connected device to pull sooner than its poll interval.
3. **Writeback** — device-originated edits drain through an impersonated (OBO) call back into Dataverse.

All six background workers (fan-out, drain, three backstop tiers, housekeeping) run in-process inside the same
host — there is no separate Functions project (see PRD refs DR-19 and DR-03).

See the full requirements and contract:

- [`docs/mobile-backend-dynamics365-prd-v3.2.html`](docs/mobile-backend-dynamics365-prd-v3.2.html) — the PRD
- [`docs/mobile-backend-dynamics365-openapi-v3.2.yaml`](docs/mobile-backend-dynamics365-openapi-v3.2.yaml) — the device/admin API contract
- [`payloads/`](payloads) — the seven sample `RemoteExecutionContext` payloads (`Create`, `Update`, `Delete`, `GrantAccess`, `ModifyAccess`, `RevokeAccess`, `Assign`) captured from a test environment

## Build & test locally

```
dotnet restore
dotnet build
dotnet test
```

Integration tests (`tests/D365Sync.IntegrationTests`) use Testcontainers against a real SQL Server engine —
**Docker must be running** for that project's locking-sensitive tests to pass.

## Repo layout

Feature-folder (vertical slice) layout — each capability under `src/D365Sync.Api/Features/<Slice>/` owns its
endpoint classes, request DTOs, handlers, and thin worker hosts. See `src/D365Sync.Api/Contracts/` for
cross-slice interfaces and `src/D365Sync.Api/Infrastructure/` for technical-only concerns. The six boundary
rules that keep this honest are enforced by `tests/D365Sync.ArchitectureTests` on every build.

## Data-access decision rule

- **Trivial CRUD** with no locking/transaction concern: the generic `QueryManager<T>` in
  `src/D365Sync.Api/Infrastructure/Sql` (registered open-generic via `IQueryManager<T>`).
- **Anything touching the `sync.*` tables' transactional/locking semantics**: a dedicated repository in the
  `SyncStore` shared kernel, using hand-written parameterized SQL that reproduces the required locking exactly —
  never the generic query manager.
