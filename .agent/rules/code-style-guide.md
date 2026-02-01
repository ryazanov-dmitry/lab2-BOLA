---
trigger: always_on
---

# Ultimate Coding Rules and Design Principles

## Testing Strategy
- **Flat Tests**: Never use `if` statements in tests. Tests should be flat, short, and focused (maximum a few asserts).
- **No Test Doubles**: Never use mocks, stubs, or fakes in tests unless there is a critical justification.
- **TDD Approach**: Always write tests before writing production code (Test-Driven Development).
- **Quality Over Quantity**: Qualitative tests are the priority.
- **Coverage**: `core-pure` must have 100% test coverage. Since this layer is synchronous, tests should be short and simple.
- **Integration Tests**: Write at least one happy path integration test for each use case. Use real dependencies (no test doubles) and mark them with `[Trait("Category", "Integration")]`.

## General Principles
- **No Interfaces**: Avoid C# interfaces; they are often unnecessary abstractions in this architecture.
- **Immutable DTOs**: Use C# `records` for DTOs. In almost all cases, DTOs must be immutable (`{ get; init; }`).
- **TTD**: Before any feature or bug let's write failing test. Better to start with use case level integration test (walking skeleton).
- **No comments**: never add comments in code

## Layer: core-pure
- **Purity**: Contains ONLY synchronous code (no `await`, `Task`, etc.).
- **Side-Effect Free**: No I/O operations or other out-of-process dependencies.
- **Business Logic**: This layer must contain as much business logic as possible.
- **Isolation**: `core-pure` cannot reference any other projects.
- **DDD Entities**: Domain entities follow Domain-Driven Design style.
- **Encapsulation**: Entities encapsulate data and behavior using private setters. Objects must always be in a valid state or throw an exception.
- **Logic Placement**: Entities and Value Objects encapsulate the core business rules.
- **Persistence**: Domain entities are reused in the Entity Framework DAL (`usecases/DAL`). Use Fluent API in the DAL to keep entities free of persistence-specific attributes.

## Layer: usecases
- **Orchestration**: This layer uses `core-pure` to load data and orchestrate asynchronous operations.
- **Structure**: Each use case must contain exactly one `Invoke` method.
- **Naming**: file has "UseCase.cs" in the end. e.g. CreateMessageUseCase.cs
- **Thin Logic**: Use cases should be as flat as possible, containing zero to minimal business rules.
  - *Exception*: Unavoidable rules like checking for unique email addresses (which requires a DB operation).
- **DAL Folder**: Contains everything related to data persistence and queries.
  - Only **Aggregate Roots** should have Repositories.
- **AI Folder**: Contains AI agents.
  - Agents typically return a `string` (or structured data if required) and contain only the prompt and the AI API call.

## Layer: webapi
- **Strict REST Style**: This layer must follow a strict resource-oriented REST style.
- **Uniform Interface**: Use standard HTTP methods correctly (GET, POST, PUT, DELETE, PATCH).
- **Resource Naming**: Use plural nouns for resources (e.g., `/users`, `/orders`).
- **Statelessness**: No session state should be stored on the server.
- **Thin Controllers**: Controllers should only handle HTTP concerns and delegate all logic to the `usecases` layer.
- **Readonly Queries**: For readonly queries, controllers may use `DbContext` directly with `AsNoTracking()` to avoid over-engineering with use cases. Use proper projections to fetch only required columns.