# Recruitment – guidelines

These guidelines apply to everyone who works in this repository, AI assistants included.

## Structure

Projects are organised by responsibility, not by feature:

| Project | Role |
| --- | --- |
| `Api` | HTTP host: controllers that send requests to the mediator; publishes messages on RabbitMQ |
| `Processor.Api` | Host for asynchronous work: MassTransit consumers that pass messages on to the mediator |
| `Application` | Handlers (`IRequestHandler`, `INotificationHandler`): orchestration, no business rules |
| `Domain` | Aggregates, value objects and business rules; repository interfaces |
| `DataAccess` | EF Core: `RecruitmentContext`, configurations, repositories, migrations |
| `DTO` | Requests, responses and messages (the external contract) |
| `Common` | `Result<T>` and the repository abstractions |
| `ClientApp` | Vue 3 frontend |

Flow: `Controller → Mediator → Handler (Application) → Domain → IRecruitmentUnitOfWork (DataAccess)`.
Asynchronous: `Handler → IApplicationBus → RabbitMQ → Consumer (Processor.Api) → Mediator → Handler`.

## Conventions

- Business rules belong in `Domain`. An aggregate validates itself and returns errors as a `Result<T>`.
- Handlers return expected failures as `Result<T>.ValidationError(...)` / `NotFound(...)`; they do not throw exceptions.
- Controllers and consumers are thin: one line that sends the request to the mediator.
- Mapping from domain to DTO lives in a `<Feature>Mapping.cs` with `ToDto()` extensions.
- Handlers are registered automatically by the Mediator source generator.
- Messages for the Processor.Api implement `IFastRequest`.
- The layer rules are enforced by `Architecture.Tests`. If one fails, fix the code, not the test.

## Tests

- MSTest, FluentAssertions and Moq. Test classes start with `When` (e.g. `WhenTestingPlaceOrderRequestHandler`).
- Handler tests derive from `WhenTestingForAsync<T>` (in `Tests.Common`): `SetupData` → `Given` → `For` → `When`, then one topic per `Then...` method.
- Scenarios are nested classes (`WithAValidOrder`, `WithAnInvalidOrder`).
- Database in tests: `TestDatabase.CreateContext(...)` (EF Core in-memory). Fictitious test data only.

## Frontend (`ClientApp`)

- Vue 3 with TypeScript, Pinia, PrimeVue 4 and Tailwind CSS 4.
- Components and pages use split files: `name.vue` (only references), `name.ts` (logic), `name.html` (template).
- API calls and state live in Pinia stores (`src/app/stores`), not in components. Components receive data through props and report actions through emits.
- Shared components use the `rec-` prefix.
- PrimeVue components are imported automatically; do not import them by hand.
- `src/api/recruitment-api.ts` mirrors the DTOs: update it when the contract changes.
- Every store gets Vitest tests in a `__tests__` folder.

## Commands

```powershell
dotnet build
dotnet test

cd ClientApp
npm install
npm run serve
npm run test:unit -- --run
npm run type-check
```
