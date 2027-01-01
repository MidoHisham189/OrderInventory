# Order & Inventory Management API

An **event-driven** Order and Inventory **Web API** built as a **Modular Monolith** in C#/.NET using **Clean Architecture** and **Domain-Driven Design (DDD)**.

## What This Project Does

When a customer places an order, the system avoids slow, blocking synchronous calls between modules. Instead, it immediately accepts the request and saves the order in a `Pending` state alongside an `OrderPlacedEvent` in the same database transaction (Transactional Outbox pattern). A background worker then asynchronously processes the event to reserve stock in the `Inventory` module using optimistic concurrency (`RowVersion`) to prevent overselling, updating the order to `Confirmed` or `Cancelled` based on the outcome.

Clients receive an immediate `202 Accepted` response and can poll `GET /orders/{orderId}` to track the final status.

### Current Status
- [x] **Domain Layer** — Aggregates, Entities, Value Objects, strongly typed IDs, Domain Events, and bounded context isolation (`Orders` vs. `Inventory`).
- [ ] **Application Layer** — CQRS (Commands/Queries), Handlers, Repository interfaces, Unit of Work, Specification pattern, and `Result<T>` error handling.
- [ ] **Infrastructure Layer** — EF Core persistence, `OutboxMessages` table, `SpecificationEvaluator`, and `BackgroundService` outbox processor.
- [ ] **API Layer** — ASP.NET Core Minimal API endpoints (`POST /orders`, `GET /orders/{orderId}`).

## Key Design Decisions

### 1. Strict Bounded Context Isolation (`ProductId` per Module)
Even though `Orders` and `Inventory` live inside the same solution, they do **not** share business ID types in `Common/`. Each module defines its own strongly typed `ProductId`, and cross-module communication passes primitive `Guid` values inside integration events.

### 2. Modular Monolith (Not Microservices)
For an Order & Inventory domain, deploying two separate microservices would add network overhead, distributed tracing complexity, and message-broker infrastructure with little benefit at this stage.

### 3زPersistence Ignorance (No ORM in the Domain Layer)
The `OrderInventory.Domain` project contains zero references to EF Core or any other ORM—no `[Table]`, `[Key]`, or `[Timestamp]` data annotations, and no database-specific attributes. All domain entities are kept as clean **POCO (Plain Old CLR Object)** classes.

### 4. CQRS + Specification Pattern
Reads and writes are separated into dedicated **Commands** and **Queries**. Query criteria (filtering, eager loading with `Include`, and `AsNoTracking()`) are encapsulated in reusable **Specification** classes instead of leaking `IQueryable` or EF Core logic into handlers.

### 5. `Result<T>` Pattern for Expected Failures
Domain invariants and unexpected states still throw `DomainException`, but expected application outcomes (e.g., *Order not found*, *Insufficient stock*, validation errors) return an explicit `Result<T>` with a typed `Error`.
